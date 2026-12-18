# NextGen Libyan POS & ERP

Arabic RTL-first modular monolith foundation for Libyan retail operations.

## Local verification

```bash
export PATH="$HOME/.dotnet:$HOME/flutter/bin:$PATH"
dotnet restore
dotnet build
dotnet test
device_check="flutter"; cd frontend/nextgen_pos_flutter; flutter pub get; flutter analyze; flutter test
```

The API exposes `/health`, `/health/ready`, `/api/v1/finance/money/{amount}`, and an in-memory outbox sample endpoint. SQL Server is defined in `docker-compose.yml`.

## Implemented POS domain slice

The current domain slice includes product master data, FIFO/FEFO batch selection, expired-batch blocking, weighted-average cost calculation, immutable stock movements, split LYD payments, sale stock reservation, and balanced double-entry journal posting. Module implementations are separated into Inventory, Sales, and Accounting contracts/domain projects; Sales references only the Inventory and Accounting contracts.
