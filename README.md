# BankingCreditSystem

Clean Architecture + CQRS mimarisiyle, **nArchitecture 2.0 (`.NET 10`)** çekirdek NuGet paketleri ve **PostgreSQL 19** üzerine inşa edilmiş Bankacılık Kredi Yönetim Sistemi.

## Mimari & Teknoloji Yığını

- **.NET 10** (`net10.0`) + Merkezi Paket Yönetimi (`Directory.Packages.props`)
- **CQRS & Pipelines:** `NArchitecture.Core.Mediator` + `AddNArchitecturePipelines()` (`Authorization`, `Caching`, `CacheRemoving`, `Logging`, `RequestValidation`, `TransactionScope`)
- **Object Mapping:** `Riok.Mapperly` (compile-time source generator)
- **Validation:** `FluentValidation 12`
- **Persistence:** `EF Core 10` + `Npgsql.EntityFrameworkCore.PostgreSQL` (TPT müşteri kalıtımı, soft-delete global query filter, otomatik migration applier)
- **Güvenlik:** JWT Bearer + Refresh Token Rotation + RBAC (`OperationClaim` / `UserOperationClaim`)
- **Lokalizasyon & Loglama:** YAML (`tr` / `en`) + Serilog File Logger
- **Veritabanı & Cache (Docker):** PostgreSQL 19 (`postgres:19-alpine`), Redis 8.8 (`redis:8.8-alpine`)
- **Test:** xUnit v3 + Microsoft Testing Platform + Moq

## Hızlı Başlangıç

1. **Docker üzerinden tüm sistemi (`banking-credit-webui` + `banking-credit-api` + `PostgreSQL 19` + `Redis 8.8`) başlatın:**
   ```bash
   docker compose up -d --build
   ```
   - **WebUI (Sneat MVC Admin Paneli):** `http://localhost:5250`
   - **WebAPI & Swagger:** `http://localhost:5200/swagger` (Health: `http://localhost:5200/health`)
   - **PostgreSQL 19:** `localhost:5435` (`BankingCreditSystemDb` / `postgres` / `postgres` — lokal PostgreSQL'in `5432` portuyla çakışmaması için `5435` portuna bağlanmıştır; bilgisayarınızdaki pgAdmin 4 ile doğrudan bağlanabilirsiniz)
   - **Redis 8.8:** `localhost:6379`

2. **Alternatif olarak API'yi lokalde çalıştırmak isterseniz:**
   ```bash
   dotnet run --project src/WebAPI
   ```

3. **Swagger üzerinden test edin:**
   - Varsayılan Admin hesabı (`appsettings.json` → `AdminSeed`): `admin@bankingcredit.com` / `Admin123!ChangeMe`
   - `POST /api/Auth/Login` ile JWT token alıp Swagger **Authorize** penceresinden yapıştırın.

4. **Birim testlerini çalıştırın:**
   ```bash
   dotnet test
   ```
