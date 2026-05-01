# Webhook Transaction API

## Explanation

A minimal ASP.NET Core 8 Web API that ingests transaction webhooks from an external provider, persists them to PostgreSQL via EF Core, and returns a structured response including two derived fields.

**Idempotency** is enforced at the application layer: before inserting, the service queries for an existing row by `TransactionId`. If found, it returns the stored record immediately with HTTP 200, skipping the insert. If not found, it computes the derived fields, inserts, and returns HTTP 201. The database also carries a unique index on `TransactionId` as a safety net against concurrent races.

**Derived fields** are computed at write time and stored alongside the transaction (not recalculated on reads):

- `Fee` — a flat 2.5% of `Amount`, rounded to 4 decimal places.
- `RiskLevel` — `"Low"` for amounts below £1,000, `"Medium"` up to £10,000, `"High"` above that.

Migrations run automatically on startup via `db.Database.Migrate()`, so the schema is always up to date when the container starts.

## Assumptions

1. `TransactionId` is the provider's stable, unique identifier and fits within 100 characters.
2. Amounts are always positive; currency codes are ISO 4217 3-letter codes.
3. The risk thresholds (1k / 10k) are fixed business rules, not configurable.

## Design Decisions

**Storing derived fields in the DB rather than computing on read** — fees and risk levels may change over time (rule changes, bug fixes). Storing the values that were in effect at ingestion time gives an immutable audit record of what the system decided.

**Application-level idempotency check before the DB insert** — this keeps the happy path simple and avoids catching `DbUpdateException` and inspecting PostgreSQL error codes (23505) to distinguish duplicates from other failures. The unique index still guarantees correctness under concurrency.

## Rejected Alternative

**Using a `Upsert` / `ON CONFLICT DO NOTHING`** — Npgsql supports `ExecuteInsertOrIgnoreAsync`, but it requires raw SQL or a third-party extension library. Keeping the check-then-insert pattern in application code is more readable and easier to test without a real database.

## Failure Scenario

**Race condition on first insert** — two identical webhook deliveries arrive simultaneously. Both pass the `FirstOrDefaultAsync` check before either commits, so both attempt to insert. The second insert will throw a `DbUpdateException` wrapping a PostgreSQL unique-violation (code 23505). This surfaces as an unhandled 500. Mitigation: catch `DbUpdateException`, re-query for the existing row, and return it — or rely on the provider's retry-with-same-ID guarantee and accept the rare 500 as acceptable.

---

## Running with Docker

```bash
docker compose up --build
```

Then POST a transaction:

```bash
curl -X POST http://localhost:8080/webhooks/transactions \
  -H "Content-Type: application/json" \
  -d '{
    "transactionId": "txn_abc123",
    "amount": 4500.00,
    "currency": "USD",
    "status": "completed"
  }'
```

## Running locally

1. Start PostgreSQL and update `appsettings.json` with your connection string.
2. `dotnet run --project WebhookApi`

## Running tests

```bash
dotnet test
```
