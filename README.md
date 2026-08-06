# Postcode Manager

A C#/.NET 8 solution that parses UK postcode records from a `.txt` file containing SQL `INSERT` statements and uploads the extracted data to an ASP.NET Core REST API.

The API provides full CRUD functionality using temporary in-memory storage. The solution also includes batch importing, validation, automated tests, Swagger/OpenAPI documentation, and Docker support.

## Project requirements

The solution implements the following requirements from the exercise:

- Parse a text file containing SQL `INSERT` statements.
- Extract postcode, latitude, and longitude values.
- Upload parsed records to a REST API.
- Provide CRUD endpoints for postcode records.
- Use temporary in-memory storage.
- Handle malformed file lines and invalid API requests gracefully.
- Demonstrate the complete file-to-API flow.
- Include unit and integration tests.
- Include Docker support.

## Solution structure

```text
PostcodeManager/
├── Postcode.Api/
│   ├── Contracts/
│   │   ├── Requests/
│   │   └── Responses/
│   ├── Controllers/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   │   ├── Results/
│   ├── Validation/
│   ├── Dockerfile
│   └── Program.cs
│   └── Startup.cs
│
├── Postcode.Importer/
│   ├── Api/
│   ├── Data/
│   │   └── Postcodes.txt
│   ├── Models/
│   ├── Parsing/
│   ├── Dockerfile
│   └── Program.cs
│
├── Postcode.Api.Tests/
│   ├── Integration/
│   ├── Repositories/
│   └── Validation/
│
├── Postcode.Importer.Tests/
│   └── Parsing/
│
├── .dockerignore
├── docker-compose.yml
├── PostcodeManager.sln
└── README.md
```

## Technologies

- C#
- .NET 8
- ASP.NET Core Web API
- xUnit
- `HttpClient`
- `ConcurrentDictionary`
- Swagger/OpenAPI
- Docker
- Docker Compose

## Input file format

The importer expects a `Postcodes.txt` file containing SQL statements in this format:

```sql
INSERT INTO [postcodelatlng] ([postcode],[latitude],[longitude]) VALUES ('AB10 1XG','57.144165','-2.114848');
```

Each valid line must contain:

- A UK postcode
- A latitude between `-90` and `90`
- A longitude between `-180` and `180`

The importer reads the file line by line rather than loading the whole file into memory.

Malformed lines are skipped and reported without terminating the complete import.

## API base route

```text
/api/v1/postcodes
```

## API endpoints

| Method   | Endpoint                       | Description                      |
| -------- | ------------------------------ | -------------------------------- |
| `GET`    | `/api/v1/postcodes`            | Return all postcode records      |
| `GET`    | `/api/v1/postcodes/{postcode}` | Return one postcode record       |
| `POST`   | `/api/v1/postcodes`            | Create one postcode record       |
| `POST`   | `/api/v1/postcodes/bulk`       | Create multiple postcode records |
| `PUT`    | `/api/v1/postcodes/{postcode}` | Update a postcode's coordinates  |
| `DELETE` | `/api/v1/postcodes/{postcode}` | Delete a postcode record         |
| `GET`    | `/health`                      | Check whether the API is running |

## Prerequisites

### Running with Visual Studio

- Visual Studio 2022
- .NET 8 SDK
- ASP.NET and web development workload

### Running with Docker

- Docker Desktop
- Docker Compose

## Running the solution in Visual Studio

### 1. Open the solution

Open:

```text
PostcodeManager.sln
```

### 2. Start the API

Set `Postcode.Api` as the startup project and run it.

Swagger should open automatically. The address will look similar to:

```text
https://localhost:7089/swagger
```

The exact port may differ. Check `Postcode.Api/Properties/launchSettings.json` for the current API URL.

Confirm the following endpoint appears in Swagger:

```text
POST /api/v1/postcodes/bulk
```

### 3. Configure the importer

Open the `Postcode.Importer` project properties and go to:

```text
Debug → Open debug launch profiles UI
```

Add command-line arguments similar to:

```text
--api "https://localhost:7089" --file "C:\Path\To\Postcodes.txt" --batch-size 20
```

Replace the API port and file path with the correct values for your machine.

When `--file` is omitted, the importer uses:

```text
Data/Postcodes.txt
```

When `--batch-size` is omitted, the default batch size is `500`.

The maximum supported batch size is `1000`.

### 4. Run the importer

Leave the API running, then start `Postcode.Importer`.

The importer:

1. Reads the `.txt` file line by line.
2. Parses each SQL statement.
3. Validates the coordinates.
4. Groups valid records into batches.
5. Uploads each batch to the API.
6. Prints an import summary.

Example output:

```text
Postcode text-file importer
---------------------------
File:       C:\PostcodeData\Postcodes.txt
API:        https://localhost:7089/
Batch size: 20

[BATCH COMPLETED] Up to line 20: created=20, duplicates=0, rejected=0

Import summary
--------------
Lines read:        20
Parsed lines:      20
Invalid lines:     0
Blank lines:       0
Uploaded records:  20
Duplicate records: 0
Rejected records:  0
Failed batches:    0
```

### 5. Verify the imported records

Open Swagger and run:

```http
GET /api/v1/postcodes
```

The imported postcode records should be returned.

## Running from the command line

From the solution directory:

### Start the API

```powershell
dotnet run --project .\Postcode.Api\Postcode.Api.csproj
```

Leave the API running.

### Run the importer

Open another terminal:

```powershell
dotnet run --project .\Postcode.Importer\Postcode.Importer.csproj -- `
  --api "https://localhost:7089" `
  --file "C:\Path\To\Postcodes.txt" `
  --batch-size 20
```

## Importer command-line options

| Option         | Required                              | Description                        |
| -------------- | ------------------------------------- | ---------------------------------- |
| `--api`        | Yes, unless `POSTCODE_API_URL` is set | API base URL                       |
| `--file`       | No                                    | Path to the postcode `.txt` file   |
| `--batch-size` | No                                    | Number of records per bulk request |

Example:

```text
--api "https://localhost:7089" --file "C:\FileDirectory\Postcodes.txt" --batch-size 500
```

## Example API requests and responses

### Create one postcode

Request:

```http
POST /api/v1/postcodes
Content-Type: application/json
```

```json
{
  "postcode": "AB10 1XG",
  "latitude": 57.144165,
  "longitude": -2.114848
}
```

Successful response:

```http
201 Created
```

```json
{
  "id": "6f74b88e-0cc5-44bb-8f90-d1684ee2ed24",
  "postcode": "AB10 1XG",
  "latitude": 57.144165,
  "longitude": -2.114848,
  "createdAtUtc": "2026-08-02T14:30:00+00:00",
  "updatedAtUtc": "2026-08-02T14:30:00+00:00"
}
```

Duplicate response:

```http
409 Conflict
```

```json
{
  "title": "Postcode already exists",
  "status": 409,
  "detail": "A record for postcode 'AB10 1XG' already exists."
}
```

### Create multiple postcodes

Request:

```http
POST /api/v1/postcodes/bulk
Content-Type: application/json
```

```json
{
  "records": [
    {
      "postcode": "AB10 1XG",
      "latitude": 57.144165,
      "longitude": -2.114848
    },
    {
      "postcode": "AB10 1XP",
      "latitude": 57.144272,
      "longitude": -2.114143
    }
  ]
}
```

Response:

```http
200 OK
```

```json
{
  "totalReceived": 2,
  "createdCount": 2,
  "duplicateCount": 0,
  "rejectedCount": 0,
  "results": [
    {
      "postcode": "AB10 1XG",
      "status": "Created",
      "message": null,
      "record": {
        "id": "generated-guid",
        "postcode": "AB10 1XG",
        "latitude": 57.144165,
        "longitude": -2.114848,
        "createdAtUtc": "generated-date",
        "updatedAtUtc": "generated-date"
      }
    },
    {
      "postcode": "AB10 1XP",
      "status": "Created",
      "message": null,
      "record": {
        "id": "generated-guid",
        "postcode": "AB10 1XP",
        "latitude": 57.144272,
        "longitude": -2.114143,
        "createdAtUtc": "generated-date",
        "updatedAtUtc": "generated-date"
      }
    }
  ]
}
```

### Get all postcodes

Request:

```http
GET /api/v1/postcodes
```

Response:

```http
200 OK
```

```json
[
  {
    "id": "generated-guid",
    "postcode": "AB10 1XG",
    "latitude": 57.144165,
    "longitude": -2.114848,
    "createdAtUtc": "generated-date",
    "updatedAtUtc": "generated-date"
  }
]
```

When no records exist, the response is:

```json
[]
```

### Get one postcode

Spaces in the postcode must be URL encoded as `%20`.

Request:

```http
GET /api/v1/postcodes/AB10%201XG
```

Successful response:

```http
200 OK
```

Missing postcode response:

```http
404 Not Found
```

```json
{
  "title": "Postcode not found",
  "status": 404,
  "detail": "No record was found for postcode 'AB10 1XG'."
}
```

### Update a postcode

Request:

```http
PUT /api/v1/postcodes/AB10%201XG
Content-Type: application/json
```

```json
{
  "latitude": 57.15,
  "longitude": -2.12
}
```

Response:

```http
200 OK
```

```json
{
  "id": "7fa82c3b-1cca-48d6-b846-f5390b2fb775",
  "postcode": "AB10 1XG",
  "latitude": 57.15,
  "longitude": -2.12,
  "createdAtUtc": "2026-08-03T06:50:52.3838163+00:00",
  "updatedAtUtc": "2026-08-03T06:50:52.3838163+00:00"
}
```

### Delete a postcode

Request:

```http
DELETE /api/v1/postcodes/AB10%201XG
```

Successful response:

```http
204 No Content
```

### Health check

Request:

```http
GET /health
```

Response:

```http
200 OK
```

```json
{
  "status": "Healthy",
  "timestampUtc": "2026-08-02T14:30:00+00:00"
}
```

## Validation and error handling

The solution handles:

- Empty lines in the text file
- Malformed SQL statements
- Non-numeric coordinates
- Latitude values outside `-90` to `90`
- Longitude values outside `-180` to `180`
- Invalid UK postcode formats
- Duplicate postcodes
- Missing postcode lookups

Invalid file lines are skipped and included in the final import summary.

Invalid API request bodies return `400 Bad Request`.

Duplicate postcode creation returns `409 Conflict`.

Missing postcode records return `404 Not Found`.

## Postcode normalisation

Postcodes are normalised before storage and lookup.

These inputs are treated as the same postcode:

```text
AB10 1XG
ab10 1xg
AB101XG
 ab10   1xg
```

They are normalised to:

```text
AB10 1XG
```

This prevents duplicate records caused by spacing or letter casing.

## Running the tests

The solution includes:

- Parser unit tests
- Postcode normalisation tests
- Repository CRUD tests
- Duplicate-handling tests
- Bulk-create tests
- API integration tests

In Visual Studio:

```text
Test → Test Explorer → Run All
```

From the command line:

```powershell
dotnet test
```

## Running with Docker Compose

### 1. Build the images

From the solution root:

```powershell
docker compose build
```

### 2. Start the API only

```powershell
docker compose up postcode-api
```

Verify:

```text
http://localhost:8080/health
```

### 3. Run the complete flow

```powershell
docker compose up --build
```

Docker Compose will:

1. Start the API.
2. Wait until the API health check succeeds.
3. Start the importer.
4. Mount the local `Postcode.Importer/Data` folder.
5. Import `Postcodes.txt`.
6. Leave the API running after the importer finishes.

The importer container is expected to exit after completing the import.

### Stop the containers

```powershell
docker compose down
```
