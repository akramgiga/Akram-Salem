using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pos.Accounting.Contracts;
using Pos.Accounting.Domain;
using Pos.Api;
using Pos.Infrastructure.Common;
using Pos.Identity.Infrastructure;
using Pos.Inventory.Contracts;
using Pos.Inventory.Domain;
using Pos.Sales.Domain;
using Pos.SharedKernel;
var builder = WebApplication.CreateBuilder(args);
var authOptions = new AuthOptions(builder.Configuration["Jwt:Issuer"] ?? "NextGenPos", builder.Configuration["Jwt:Audience"] ?? "NextGenPos.Client", builder.Configuration["Jwt:SigningKey"] ?? "development-only-change-this-signing-key-please-32-chars", int.TryParse(builder.Configuration["Jwt:AccessMinutes"], out var minutes) ? minutes : 30, int.TryParse(builder.Configuration["Jwt:RefreshDays"], out var days) ? days : 14);
var sql = builder.Configuration.GetConnectionString("SqlServer") ?? "Server=localhost,1433;Database=NextGenPos;User Id=sa;Password=NextGen_Strong_Passw0rd!;TrustServerCertificate=True";
builder.Services.AddDbContext<PosDbContext>(options => options.UseSqlServer(sql));
builder.Services.AddSingleton(authOptions);
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => { options.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidIssuer = authOptions.Issuer, ValidateAudience = true, ValidAudience = authOptions.Audience, ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authOptions.SigningKey)), ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30) }; });
builder.Services.AddAuthorization(options => { options.AddPolicy("sales.invoice.create", policy => policy.RequireClaim("permission", "sales.invoice.create")); options.AddPolicy("inventory.receive", policy => policy.RequireClaim("permission", "inventory.receive")); options.AddPolicy("accounting.view", policy => policy.RequireClaim("permission", "accounting.view")); });
builder.Services.AddSingleton<IOutbox, InMemoryOutbox>();
builder.Services.AddSingleton<AccountingService>();
builder.Services.AddSingleton<IJournalWriter>(sp => sp.GetRequiredService<AccountingService>());
builder.Services.AddSingleton<IJournalReader>(sp => sp.GetRequiredService<AccountingService>());
builder.Services.AddSingleton<InventoryAccountingBridge>();
builder.Services.AddSingleton<IStockMovementPublisher>(sp => sp.GetRequiredService<InventoryAccountingBridge>());
builder.Services.AddSingleton<InventoryService>();
builder.Services.AddSingleton<IStockService>(sp => sp.GetRequiredService<InventoryService>());
builder.Services.AddSingleton<InventoryWorkflow>();
builder.Services.AddSingleton<SalesService>();
builder.Services.AddHealthChecks();
var app = builder.Build();
if (app.Configuration["APPLY_MIGRATIONS"]?.Equals("true", StringComparison.OrdinalIgnoreCase) == true) { using var scope = app.Services.CreateScope(); scope.ServiceProvider.GetRequiredService<PosDbContext>().Database.Migrate(); }
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/openapi/v1.json", () => Results.Json(OpenApiDocumentFactory.Create())).AllowAnonymous();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "nextgen-pos", timestamp = DateTimeOffset.UtcNow }));
app.MapGet("/api/v1/finance/money/{amount:decimal}", (decimal amount) => Results.Ok(new Money(amount).Round()));
app.MapPost("/api/v1/auth/register", async (RegisterRequest request, AuthService auth, CancellationToken ct) => { try { return Results.Ok(await auth.RegisterAsync(request.UserName, request.Password, request.Role, ct)); } catch (InvalidOperationException ex) { return Results.BadRequest(new { error = ex.Message }); } });
app.MapPost("/api/v1/auth/login", async (LoginRequest request, AuthService auth, CancellationToken ct) => { var result = await auth.LoginAsync(request.UserName, request.Password, ct); return result is null ? Results.Unauthorized() : Results.Ok(result); });
app.MapPost("/api/v1/auth/refresh", async (RefreshRequest request, AuthService auth, CancellationToken ct) => { var result = await auth.RefreshAsync(request.RefreshToken, ct); return result is null ? Results.Unauthorized() : Results.Ok(result); });
app.MapGet("/api/v1/auth/me", (HttpContext context) => Results.Ok(new { userId = context.User.FindFirst("sub")?.Value, userName = context.User.Identity?.Name, permissions = context.User.FindAll("permission").Select(x => x.Value).ToArray() })).RequireAuthorization();
app.MapPost("/api/v1/outbox", async (OutboxMessage message, IOutbox outbox, CancellationToken ct) => { await outbox.EnqueueAsync(message with { Id = Guid.CreateVersion7(), OccurredAt = DateTimeOffset.UtcNow }, ct); return Results.Accepted(value: message); });
app.MapGet("/api/v1/outbox", (IOutbox outbox) => Results.Ok(outbox.Pending));
app.MapPost("/api/v1/inventory/warehouses", (WarehouseRequest request, IStockService stock) => { var id = request.Id == Guid.Empty ? Guid.CreateVersion7() : request.Id; stock.AddWarehouse(id, request.Code, request.Name); return Results.Created($"/api/v1/inventory/warehouses/{id}", new { id }); }).RequireAuthorization("inventory.receive");
app.MapGet("/api/v1/inventory/warehouses", (IStockService stock) => Results.Ok(stock.Warehouses)).RequireAuthorization();
app.MapPost("/api/v1/inventory/products", (ProductRequest request, IStockService stock) => { var id = request.Id == Guid.Empty ? Guid.CreateVersion7() : request.Id; stock.AddProduct(id, request.Code, request.Name, request.TrackExpiry, request.BlockExpiredSale, request.PickingStrategy, request.MinStockLevel, request.MaxStockLevel, request.ReorderPoint); return Results.Created($"/api/v1/inventory/products/{id}", new { id }); }).RequireAuthorization("inventory.receive");
app.MapPost("/api/v1/inventory/receipts", (ReceiveRequest request, IStockService stock) => { stock.Receive(request.WarehouseId, request.ProductId, request.Quantity, request.UnitCost, request.ExpiryDate); return Results.Accepted(); }).RequireAuthorization("inventory.receive");
app.MapGet("/api/v1/inventory/{productId:guid}", (Guid productId, IStockService stock) => Results.Ok(new { productId, available = stock.Available(productId), weightedAverageCost = stock.WeightedAverageCost(productId), levels = stock.GetStockLevels().Where(x => x.ProductId == productId) })).RequireAuthorization();
app.MapGet("/api/v1/inventory/stock-levels", (Guid? warehouseId, IStockService stock) => Results.Ok(stock.GetStockLevels(warehouseId))).RequireAuthorization();
app.MapGet("/api/v1/inventory/shortages", (Guid? warehouseId, IStockService stock) => Results.Ok(stock.GetShortageAlerts(warehouseId))).RequireAuthorization();
app.MapPost("/api/v1/inventory/stocktakes", (OpenStocktakeRequest request, InventoryWorkflow workflow) => Results.Created("/api/v1/inventory/stocktakes", new { id = workflow.OpenStocktake(request.WarehouseId, request.ProductIds) })).RequireAuthorization("inventory.receive");
app.MapGet("/api/v1/inventory/stocktakes/{id:guid}", (Guid id, InventoryWorkflow workflow) => Results.Ok(workflow.GetStocktake(id))).RequireAuthorization();
app.MapPost("/api/v1/inventory/stocktakes/{id:guid}/lines/{productId:guid}", (Guid id, Guid productId, CountStocktakeRequest request, InventoryWorkflow workflow) => Results.Ok(workflow.Count(id, productId, request.CountedQty))).RequireAuthorization("inventory.receive");
app.MapGet("/api/v1/inventory/reports/stock", (Guid? warehouseId, InventoryWorkflow workflow) => Results.Ok(workflow.BuildReport(warehouseId))).RequireAuthorization();
app.MapPost("/api/v1/sales", (SaleRequest request, SalesService sales) => Results.Ok(sales.Post(request.Lines, request.Payments, request.SaleDate))).RequireAuthorization("sales.invoice.create");
app.MapGet("/api/v1/accounting/journals", (IJournalWriter journal) => Results.Ok(journal.Entries)).RequireAuthorization("accounting.view");
app.MapGet("/api/v1/accounting/reports/general-ledger", (string? account, DateTimeOffset? from, DateTimeOffset? to, IJournalReader journal) => Results.Ok(journal.GetGeneralLedger(account, from, to)))
   .WithName("GetGeneralLedger")
   .WithTags("Accounting Reports")
   .WithSummary("تقرير الأستاذ العام")
   .WithDescription("يعرض القيود مجمعة حسب الحساب مع إجمالي المدين والدائن والرصيد الجاري والختامي. يمكن التصفية بالحساب وفترة زمنية. الرصيد يحسب بصيغة المدين ناقص الدائن؛ لذلك تكون أرصدة حسابات الالتزامات الدائنة سالبة.")
   .Produces<GeneralLedgerReport>(StatusCodes.Status200OK, "application/json")
   .Produces(StatusCodes.Status401Unauthorized)
   .Produces(StatusCodes.Status403Forbidden)
   .RequireAuthorization("accounting.view");
app.MapHealthChecks("/health/ready");
app.Run();
public partial class Program { }
public sealed record RegisterRequest(string UserName, string Password, string Role = "cashier");
public sealed record LoginRequest(string UserName, string Password);
public sealed record RefreshRequest(string RefreshToken);
public sealed record WarehouseRequest(Guid Id, string Code, string Name);
public sealed record ProductRequest(Guid Id, string Code, string Name, bool TrackExpiry, bool BlockExpiredSale, PickingStrategy PickingStrategy, decimal MinStockLevel = 0, decimal MaxStockLevel = 0, decimal ReorderPoint = 0);
public sealed record ReceiveRequest(Guid ProductId, decimal Quantity, decimal UnitCost, DateOnly? ExpiryDate, Guid WarehouseId = default);
public sealed record OpenStocktakeRequest(Guid WarehouseId, IReadOnlyCollection<Guid> ProductIds);
public sealed record CountStocktakeRequest(decimal CountedQty);
public sealed record SaleRequest(IReadOnlyCollection<SaleLine> Lines, IReadOnlyCollection<Payment> Payments, DateOnly SaleDate);
