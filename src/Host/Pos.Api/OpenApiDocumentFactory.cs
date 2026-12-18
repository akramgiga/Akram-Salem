using System.Text.Json;

namespace Pos.Api;

internal static class OpenApiDocumentFactory
{
    public static Dictionary<string, object?> Create() => JsonSerializer.Deserialize<Dictionary<string, object?>>(Document)!;

    private const string Document = """
{
  "openapi": "3.0.3",
  "info": {
    "title": "NextGen Libyan POS & ERP API",
    "version": "v1",
    "description": "توثيق واجهة تقرير الأستاذ العام والقيود الناتجة عن المبيعات والمخزون والمرتجعات والتسويات."
  },
  "servers": [{ "url": "/", "description": "الخادم الحالي" }],
  "security": [{ "bearerAuth": [] }],
  "paths": {
    "/api/v1/accounting/reports/general-ledger": {
      "get": {
        "tags": ["Accounting Reports"],
        "summary": "تقرير الأستاذ العام",
        "description": "يعرض القيود مجمعة حسب الحساب مع إجمالي المدين والدائن والرصيد الجاري والختامي. الرصيد يحسب بصيغة المدين ناقص الدائن، لذلك تظهر أرصدة الالتزامات الدائنة بإشارة سالبة.",
        "operationId": "GetGeneralLedger",
        "security": [{ "bearerAuth": [] }],
        "parameters": [
          { "name": "account", "in": "query", "required": false, "description": "اسم الحساب للتصفية، مثل Inventory أو AccountsPayable.", "schema": { "type": "string" } },
          { "name": "from", "in": "query", "required": false, "description": "بداية الفترة شاملة بصيغة ISO 8601.", "schema": { "type": "string", "format": "date-time" } },
          { "name": "to", "in": "query", "required": false, "description": "نهاية الفترة شاملة بصيغة ISO 8601.", "schema": { "type": "string", "format": "date-time" } }
        ],
        "responses": {
          "200": { "description": "تم إنشاء التقرير بنجاح.", "content": { "application/json": { "schema": { "$ref": "#/components/schemas/GeneralLedgerReport" } } } },
          "401": { "description": "رمز JWT مفقود أو غير صالح." },
          "403": { "description": "المستخدم لا يملك الصلاحية accounting.view." }
        }
      }
    }
  },
  "components": {
    "securitySchemes": { "bearerAuth": { "type": "http", "scheme": "bearer", "bearerFormat": "JWT" } },
    "schemas": {
      "GeneralLedgerReport": { "type": "object", "required": ["accounts"], "properties": { "accounts": { "type": "array", "items": { "$ref": "#/components/schemas/GeneralLedgerAccount" } } } },
      "GeneralLedgerAccount": { "type": "object", "required": ["account", "lines", "totalDebit", "totalCredit", "closingBalance"], "properties": { "account": { "type": "string" }, "lines": { "type": "array", "items": { "$ref": "#/components/schemas/GeneralLedgerLine" } }, "totalDebit": { "type": "number", "format": "double" }, "totalCredit": { "type": "number", "format": "double" }, "closingBalance": { "type": "number", "format": "double" } } },
      "GeneralLedgerLine": { "type": "object", "required": ["journalEntryId", "postedAt", "source", "account", "debit", "credit", "balance"], "properties": { "journalEntryId": { "type": "string", "format": "uuid" }, "postedAt": { "type": "string", "format": "date-time" }, "source": { "type": "string" }, "account": { "type": "string" }, "debit": { "type": "number", "format": "double" }, "credit": { "type": "number", "format": "double" }, "balance": { "type": "number", "format": "double" } } }
    }
  }
}
""";
}
