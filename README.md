# OTP Service

A secure and scalable One-Time Password (OTP) service that provides SMS-based authentication.

## Features

- Generate and send OTPs via SMS using Twilio
- Validate OTPs with rate limiting and expiration
- Multi-application support through application IDs
- Secure storage of OTP data
- Docker support for easy deployment
- GitHub Actions for CI/CD

## API Endpoints

### Send OTP
```http
POST /api/otp/send
Content-Type: application/json

{
    "phoneNumber": "+1234567890",
    "applicationId": "your-application-id"
}
```

### Validate OTP
```http
POST /api/otp/validate
Content-Type: application/json

{
    "phoneNumber": "+1234567890",
    "otp": "123456",
    "applicationId": "your-application-id"
}
```

### Check Service Status
```http
GET /api/otp/check
```

## Response Format

All endpoints return responses in the following format:

```json
{
    "success": true,
    "message": "Operation completed successfully"
}
```

## Environment Variables

The following environment variables are required:

- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string
- `Twilio__AccountSid`: Twilio Account SID
- `Twilio__AuthToken`: Twilio Auth Token
- `Twilio__FromNumber`: Twilio phone number to send SMS from

## Development Setup

1. Clone the repository
2. Set up the required environment variables
3. Run database migrations:
   ```bash
   ./migrate-postgres.sh
   ```
4. Start the application:
   ```bash
   dotnet run
   ```

## Docker Deployment

1. Build the Docker image:
   ```bash
   docker build -t otp-service .
   ```

2. Run the container:
   ```bash
   docker run -p 5000:80 \
     -e ConnectionStrings__DefaultConnection="your-connection-string" \
     -e Twilio__AccountSid="your-account-sid" \
     -e Twilio__AuthToken="your-auth-token" \
     -e Twilio__FromNumber="your-twilio-number" \
     otp-service
   ```

## Security Features

- OTP expiration after 5 minutes
- Rate limiting (3 attempts per 5 minutes)
- Application ID validation
- Secure storage of OTPs
- Input validation for phone numbers and OTPs

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details. 