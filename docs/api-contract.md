# API contract

This document defines the Journey and reference-data API contract. The success payloads and HTTP status rules apply today. The problem types and normalized field keys below define the target for the error migration.

## Successful responses

| Request | Status | JSON body | Headers |
| --- | --- | --- | --- |
| `GET /api/journeys` | `200` | Object with `items`, `page`, `pageSize`, `totalCount`, and `totalPages` | |
| `GET /api/journeys/count` | `200` | Object with `totalCount` across all journeys | |
| `GET /api/journeys/{id}` | `200` | Journey details DTO | `ETag` |
| `POST /api/journeys` | `201` | Created journey details DTO | `Location` and `ETag` |
| `PUT /api/journeys/{id}` | `200` | Updated journey details DTO | New `ETag` |
| `GET /api/countries`, `GET /api/countries/{id}/places`, `GET /api/currencies` | `200` | Array of reference-data items | |

JSON property names use camel case. Arrays can be empty. On Journey List, `totalCount` counts matching rows before pagination. A valid page beyond the last result returns an empty `items` array with the same count and page metadata.

For Update, send the ETag of the representation the client is editing in `If-Match`, including its quotation marks. Keep HTTP semantics for responses without content, including `204`, `304`, and HEAD responses.

## Error responses

Return [Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html) as `application/problem+json` for errors the application can format. `type` is the stable problem identifier. `status` matches the HTTP status. `title` summarizes the problem and `detail` can add safe context. Clients use `traceId` when reporting an error and can use `type` to select behavior. HTTP status codes still apply independently of the JSON body.

| Situation | HTTP status | Problem type suffix |
| --- | --- | --- |
| Query or JSON cannot be bound, a required field is missing, or list criteria are invalid | `400` | `invalid-request` |
| Journey update uses a malformed `If-Match` header or submits a wildcard | `400` | `invalid-if-match` |
| Requested Journey does not exist | `404` | `journey-not-found` |
| Requested Country does not exist | `404` | `country-not-found` |
| No route matches | `404` | `about:blank` |
| The route does not support the HTTP method | `405` | `about:blank`. Keep the `Allow` header. |
| No strong ETag matches the current Journey version | `412` | `journey-version-mismatch` |
| The request content type is unsupported | `415` | `about:blank` |
| Create or Update violates a Journey business rule | `422` | `journey-validation-failed` |
| Journey update omits `If-Match` | `428` | `if-match-required` |
| An unexpected error prevents completion | `500` | `about:blank`. Return a safe message and log the exception with the trace ID. |

For a project-specific problem type, append the suffix to `urn:personaltravelplan:problem:`. `about:blank` is used as written for generic HTTP problems. A client can rely on the HTTP status where the problem type is generic. Language selection changes the displayed message and retains the same problem type.

For example, a failed Journey update can return this body with HTTP `422`:

```json
{
  "type": "urn:personaltravelplan:problem:journey-validation-failed",
  "title": "One or more validation errors occurred.",
  "status": 422,
  "traceId": "example-trace-id",
  "errors": {
    "placeIds": ["All selected places must belong to the selected country."]
  }
}
```

Include `errors` when the client can fix one or more inputs. Each key is a public field name such as `placeIds` or `startDateFrom` and maps to an array of messages. Preserve an index when the failing element is known, such as `placeIds[0]`. Use `$` for an error on the entire body when a field cannot be identified. Keep the existing language negotiation. Expanding English and French translation coverage is separate work.

Keep the original HTTP error status and use the same Problem Details JSON if the request asks for an unsupported response format. The contract applies when the application controls the response and has yet to send the body.

## Run the contract tests

Run the tests against a local or dedicated SQL Server instance. The configured login needs permission to create and drop a database. The fixture generates a database name, applies the existing migrations and reference-data seed, and deletes that temporary database during teardown. It does not use the database named in the connection setting or the API's local appsettings.

```powershell
$env:PTP_TEST_SQL_SERVER = 'Server=localhost;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet test PersonalTravelPlan.slnx
```

The SQL Server tests report as skipped if `PTP_TEST_SQL_SERVER` is unset. Manual examples are available in [PersonalTravelPlan.Api.http](../PersonalTravelPlan.Api/PersonalTravelPlan.Api.http).
