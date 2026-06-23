# Barrel/Monkey API

A small RESTful CRUD service for two related entities, **Barrel** and **Monkey**
(one Barrel has many Monkeys), with local JSON-file persistence and request logging.
Built with ASP.NET Core (.NET 10) Minimal APIs, runs as a self-hosted console app.

## How to build and run

```bash
cd BarrelMonkeyApi
dotnet run
```

You should see log output ending with:

```
Barrel/Monkey API starting on http://localhost:5080 (health check at /health)
```

## Port

The app listens on **http://localhost:5080** (a high-numbered port, no admin/elevated
privileges required).

## Persistence

Data is stored as JSON in a `data/` folder created automatically next to the app
(`data/barrels.json`, `data/monkeys.json`). No external database is needed.

## Logging

Every request is logged (method, path, status code, duration), and notable events
(create/update/delete) are logged from the repositories. Logs go to the console.

## Endpoints

**Barrels**
- `GET /barrels` – list all barrels
- `GET /barrels/{id}` – get one barrel
- `GET /barrels/{id}/monkeys` – list monkeys in a barrel
- `POST /barrels` – create a barrel `{ "name": "string", "capacity": 10 }`
- `PUT /barrels/{id}` – update a barrel
- `DELETE /barrels/{id}` – delete a barrel (cascades to its monkeys, see assumptions)

**Monkeys**
- `GET /monkeys` – list all monkeys
- `GET /monkeys/{id}` – get one monkey
- `POST /monkeys` – create a monkey `{ "name": "string", "barrelId": "<barrel guid>" }`
- `PUT /monkeys/{id}` – update a monkey
- `DELETE /monkeys/{id}` – delete a monkey

**Health**
- `GET /health` – returns `Healthy` if the service is up

## Assumptions

- Deleting a barrel also deletes the monkeys that belong to it (cascade delete),
  since a monkey without a barrel wouldn't make sense.
- Creating/updating a monkey validates that the referenced `barrelId` exists.
- No external database is used, per the requirements; the on-disk JSON files act
  as simple persistent storage and are recreated automatically if missing.
- Minimal authentication and Swagger/OpenAPI were treated as optional bonus items
  and were left out to keep the submission focused on the core requirements.

## Quick test (curl)

```bash
# Create a barrel
curl -X POST http://localhost:5080/barrels -H "Content-Type: application/json" -d "{\"name\":\"Barrel A\",\"capacity\":5}"

# Create a monkey in that barrel (replace BARREL_ID)
curl -X POST http://localhost:5080/monkeys -H "Content-Type: application/json" -d "{\"name\":\"George\",\"barrelId\":\"BARREL_ID\"}"

# List everything
curl http://localhost:5080/barrels
curl http://localhost:5080/monkeys
```
