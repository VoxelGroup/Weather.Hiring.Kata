# Hiring.Kata – Technical Test .NET 8 Web API

This repository contains the base project used for backend developer technical interviews at Voxel. It includes a **.NET 8 Web API** project and a **suite of E2E tests**, which candidates must extend.

---
## 🎯 Purpose of the Test 
Expand the existing API by adding new capabilities related to **favorite cities** and **combined weather forecasts**, following best practices in API design, code quality, testing, and ASP.NET Core usage.

---

## 📦 Starting Point
- `Api` project (.NET 8)
- Example endpoints (WeatherForecast)
- Basic E2E tests
- Swagger minimal setup
---
## 📝 Requirements to Implement
### 1. Favorite Cities Management
**Endpoints:**
- `POST /clients/{clientId}/favorites`
```json
{ "city": "Barcelona" }
```
- `DELETE /clients/{clientId}/favorites/{city}`
- `GET /clients/{clientId}/favorites`  
  **Validations:** city required, alphabetic, max 60 chars; clientId required.
### 2. Combined Forecast
`GET /clients/{clientId}/forecast?days=3`
- Returns forecast per favorite city
- `days` ∈ [1..7] (default 3)
- Uses simulated provider (`IWeatherProvider`)
- In-memory cache 30s by `(clientId, days)`
- Cache invalidated when favorites change

### Example Response
```json
{
  "clientId": "acme-123",
  "days": 3,
  "generatedAt": "2026-02-03T18:30:00Z",
  "cities": [
    {
      "city": "Barcelona",
      "items": [
        { "date": "2026-02-04", "summary": "Mild", "temperatureC": 18 }
      ]
    }
  ]
}
```
---
## 🧪 Expected Tests
### Unit Tests
- City validation
- Provider deterministic logic
### Integration Tests
- Favorites lifecycle
- Forecast with/without cache

### E2E Tests
- Add favorites → retrieve forecast
---
## 🔧 Technical Recommendations
- Controllers (consistent)
- DI everywhere
- Suggested folders: `/Application`, `/Infrastructure`, `/Controllers`, `/Domain`
- IMemoryCache for caching
- AAA pattern in tests
---
## ▶️ Run the API
```bash
dotnet run --project src/Api
```
## ▶️ Run Tests
```bash
dotnet test
```
---
## 📚 Evaluation Criteria
- API design
- Code quality
- ASP.NET Core / .NET 8 knowledge
- Tests & reasoning
- Communication of decisions
---
## 🙌 Final Note
Goal: show **how you think, design, and write quality code**, not to finish everything.
