# Payments Portal

Small full-stack payments portal built with Angular, ASP.NET Core Web API, and SQLite.

## Features

- List payments with reference, amount, currency, created date, and actions
- Create payments from Angular with `clientRequestId` generated on the client
- Edit and delete payments
- Prevent duplicate transactions by `clientRequestId`
- Generate sequential daily references in the format `PAY-YYYYMMDD-####`
- Swagger enabled for API exploration

## Tech Stack

- Frontend: Angular 17 (standalone components)
- Backend: ASP.NET Core (.NET 10) Web API
- Database: SQLite via Entity Framework Core

## Project Structure

- `backend/PaymentsPortal.API` - ASP.NET Core API
- `frontend` - Angular application

## Assumptions

- `CreatedAt` is stored in UTC.
- SQLite is acceptable as the relational database for the assessment.
- An additional `GET /api/payments/{id}` endpoint is included to support the edit page cleanly.

## Backend Run Steps

1. Install the .NET 10 SDK.
2. Open `payments-portal/backend/PaymentsPortal.API`.
3. Run `dotnet restore`.
4. Run `dotnet run`.
5. Open Swagger at `http://localhost:5000/swagger`.

## Frontend Run Steps

1. Install Node.js 20+.
2. Open `payments-portal/frontend`.
3. Run `npm install`.
4. Run `npm start`.
5. Open `http://localhost:4200`.

## API Summary

- `POST /api/payments`
- `GET /api/payments`
- `GET /api/payments/{id}`
- `PUT /api/payments/{id}`
- `DELETE /api/payments/{id}`

## Sample Reference Flow

- First payment on a date: `PAY-20250910-0001`
- Duplicate request with same `clientRequestId`: returns existing payment
- Second payment on the same date: `PAY-20250910-0002`

## Database Schema

### Payments

- `Id` (GUID, PK)
- `ClientRequestId` (GUID, unique)
- `Reference` (string, unique)
- `Amount` (decimal)
- `Currency` (string, 3 chars)
- `CreatedAt` (UTC datetime)

### PaymentSequences

- `Id` (GUID, PK)
- `SequenceDate` (string `yyyyMMdd`, unique)
- `LastNumber` (int)

## Screenshots To Add Before Submission

- Payments list page
- Create/Edit payment page
- Swagger UI
- Database schema / DB browser screenshot

## Submission Notes

- Use a public repository
- Avoid using `CSG` in namespace, repo, or folder names
- Include assumptions in this README or submission email