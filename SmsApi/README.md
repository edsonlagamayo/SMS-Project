# SMS API

A simple REST API for managing SMS messages.

## Endpoints

### Send SMS
```
POST /api/sms/send
Content-Type: application/json

{
  "phoneNumber": "1234567890",
  "message": "Hello from API"
}
```

### Get All Messages
```
GET /api/sms/messages
```

### Get Messages by Phone Number
```
GET /api/sms/messages?phoneNumber=1234567890
```

### Get Single Message
```
GET /api/sms/messages/{id}
```

### Delete Message
```
DELETE /api/sms/messages/{id}
```

### Get Statistics
```
GET /api/sms/stats
```

## Run the API

```bash
cd SmsApi
dotnet run
```

API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger
