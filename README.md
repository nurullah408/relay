# Relay

### What We Are Building:

A `webhook` endpoint represents a destination where Relay will eventually deliver events.

For example a developer registers `https://example.com/webhooks/orders` to receive order-related notifications.

#### API endpoints:

| Method | Route               | Purpose               |
| ------ | ------------------- | --------------------- |
| GET    | /api/endpoints      | List all endpoints    |
| GET    | /api/endpoints/{id} | Retrieve an endpoint  |
| POST   | /api/endpoints      | Register and endpoint |
| PUT    | /api/endpoints/{id} | Update an endpoint    |
| DELETE | /api/endpoints/{id} | Delete an endpoint    |
