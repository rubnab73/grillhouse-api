# GrillHouse API

A RESTful wood-fired grillhouse & BBQ ordering backend built with **ASP.NET Core 10**, **EF Core 10**, **PostgreSQL**, **ASP.NET Identity**, and **JWT** authentication.

## Key Features
- **Public Menu API:** Category ordering (`DisplayOrder`), dish search (`ILIKE`), spice-level & max-price filters, multi-field sorting, and clamped pagination.
- **Identity & JWT Auth:** Custom `AppUser` (`FullName`), PBKDF2 password hashing, HMAC-SHA256 JWTs via strongly-typed `JwtOptions`, `/api/auth/me`, and fixed-window rate limiting on auth endpoints.
- **Persistent Basket:** Per-user basket keyed by `dishId`, item notes, and automatic free-delivery threshold calculation (`$35+`).
- **Transactional Checkout:** Atomic `Order` + `OrderItem` creation with dish name/price snapshots and customer cancellation (`Pending` only).
- **Admin Kitchen Surface:** Role-gated (`Admin`) dish CRUD, quick availability toggle, guarded order stage state machine (`Pending -> Grilling -> Packing -> OutForDelivery -> Completed`), and soft-archiving for ordered dishes.
- **Production Essentials:** Global `IExceptionHandler` returning RFC 9457 `ProblemDetails`, `ServiceResult<T>` error mapping, and `/health` endpoint.

## Quick Start
1. Create a PostgreSQL database named `grillhouse_db`.
2. Copy `ConnectionStrings:GrillHouseDb` into `GrillHouse.Api/appsettings.Development.json` with your local credentials.
3. Configure the JWT signing key using User Secrets:
   ```powershell
   cd GrillHouse.Api
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:Key" "<at-least-32-character-random-secret>"
   ```
4. Apply migrations and run:
   ```powershell
   dotnet ef database update
   dotnet run
   ```
5. Open `/swagger` in your browser (seeded admin in Development: `chef@grillhouse.local` / `GrillAdmin@123`).