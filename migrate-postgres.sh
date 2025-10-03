#!/bin/bash
set -e

# Install required packages
echo "Installing PostgreSQL packages..."
dotnet add OTPApi/OTPApi.csproj package Npgsql.EntityFrameworkCore.PostgreSQL --version 5.0.10
dotnet remove OTPApi/OTPApi.csproj package Microsoft.EntityFrameworkCore.SqlServer || true

# Update the Startup.cs file
echo "Updating Startup.cs to use PostgreSQL..."
sed -i '' 's/options.UseSqlServer/options.UseNpgsql/g' OTPApi/Startup.cs

# Update connection string in appsettings.json
echo "Updating connection string in appsettings.json..."
cat > OTPApi/appsettings.json << EOF
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=OTPDB;Username=postgres;Password=postgres"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "AllowedHosts": "*",
  "Twilio_Config": {
    "TWILIO_ACCOUNT_SID": "ACXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
    "TWILIO_AUTH_TOKEN": "0c41f71c9682eaf3d0277319bf35be1e"
  },
  "Mock": {
    "IsMock": false
  }
}
EOF

# Remove docker-compose.yml
echo "Removing docker-compose.yml..."
rm -f docker-compose.yml || true

# Restore packages
echo "Restoring packages..."
dotnet restore OTPApi/OTPApi.csproj

echo "Migration complete. You will need to run the following commands to create the database:"
echo "dotnet ef migrations add InitialPostgresMigration -p OTPApi"
echo "dotnet ef database update -p OTPApi" 