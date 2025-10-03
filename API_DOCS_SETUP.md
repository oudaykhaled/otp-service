# API Documentation Pipeline Setup

This document provides setup instructions for the automated API documentation pipeline that generates and publishes Swagger/OpenAPI documentation for the OTP service.

## Overview

The pipeline automatically:
1. **Generates Swagger/OpenAPI documentation** from the running OTP service
2. **Validates the generated JSON** for correctness and required fields
3. **Pushes documentation to olivium-api-docs repository** under `otp-service/` folder
4. **Copies service README** to the documentation repository
5. **Triggers automatically** on API code changes and supports manual dispatch

## Quick Start

### 1. Repository Setup

The workflow file has been created at `.github/workflows/update-api-docs.yml` and is ready to use.

### 2. Configure API_DOCS_TOKEN Secret

To enable automatic documentation publishing, you need to set up the `API_DOCS_TOKEN` secret:

#### Step 1: Create Personal Access Token
1. Go to [GitHub Personal Access Tokens](https://github.com/settings/tokens)
2. Click "Generate new token" → "Generate new token (classic)"
3. Set the following:
   - **Note**: `API Documentation Access`
   - **Expiration**: Choose appropriate duration (90 days recommended)
   - **Scopes**: Check `repo` (Full control of private repositories)
4. Click "Generate token"
5. **Copy the token immediately** (you won't be able to see it again)

#### Step 2: Add Secret to Repository
1. Go to your repository settings: `https://github.com/YOUR_USERNAME/YOUR_REPO/settings/secrets/actions`
2. Click "New repository secret"
3. Set:
   - **Name**: `API_DOCS_TOKEN`
   - **Secret**: Paste the token from Step 1
4. Click "Add secret"

### 3. Test the Pipeline

#### Manual Test
1. Go to the Actions tab in your repository
2. Select "Update API Documentation" workflow
3. Click "Run workflow" → "Run workflow"
4. Monitor the execution

#### Automatic Trigger
The pipeline will automatically run when you:
- Push changes to `master` or `main` branch
- Modify files in the `OTPApi/` directory

## Pipeline Features

### Swagger Generation
- Builds the .NET 8.0 project
- Starts the API service with mock configuration (no database required)
- Downloads swagger.json from `/swagger/v1/swagger.json`
- Validates JSON structure and OpenAPI compliance

### Documentation Publishing
- Creates `otp-service/` folder in `olivium-api-docs` repository
- Copies `swagger.json` and `README.md`
- Commits changes with descriptive message
- Provides workflow summary with links

### Error Handling
- Validates swagger.json file size and structure
- Provides clear error messages for failures
- Uploads artifacts when API_DOCS_TOKEN is not configured
- Shows setup instructions when token is missing

## Workflow Triggers

```yaml
on:
  workflow_dispatch:          # Manual trigger
  push:
    branches: [ master, main ] # Automatic on push
    paths:
      - 'OTPApi/**'           # Only when API code changes
```

## Mock Configuration

The pipeline uses mock configuration to avoid database dependencies:

```bash
Mock__IsMock=true
ConnectionStrings__DefaultConnection="Host=localhost;Database=mock;Username=mock;Password=mock"
Twilio_Config__AccountSid="mock"
Twilio_Config__AuthToken="mock"
Twilio_Config__FromNumber="+1234567890"
DefaultApplication__ApplicationId="mock-app"
DefaultApplication__ApplicationName="Mock Application"
```

## Output Structure

When successful, the pipeline creates:

```
olivium-api-docs/
└── otp-service/
    ├── swagger.json    # Generated OpenAPI specification
    └── README.md       # Copy of service README
```

## Troubleshooting

### Common Issues

#### 1. API_DOCS_TOKEN Not Working
- Verify the token has `repo` scope
- Check if the token has expired
- Ensure the token is added as `API_DOCS_TOKEN` (exact name)

#### 2. Swagger Generation Fails
- Check if the OTP service starts correctly
- Verify all mock environment variables are set
- Ensure the service exposes swagger at `/swagger/v1/swagger.json`

#### 3. Build Failures
- Verify .NET 8.0 compatibility
- Check for missing dependencies
- Review build logs in Actions tab

### Debugging Steps

1. **Check workflow logs**: Go to Actions tab → Select failed run → Review step logs
2. **Manual local test**: Run the swagger generation steps locally
3. **Validate swagger.json**: Use online OpenAPI validators
4. **Test API startup**: Verify the service starts with mock configuration

### Getting Help

If you encounter issues:
1. Check the workflow summary in the Actions tab
2. Review the detailed logs for each step
3. Verify the API_DOCS_TOKEN configuration
4. Test the service startup locally with mock configuration

## Maintenance

### Token Renewal
- Personal Access Tokens expire based on your settings
- Update the `API_DOCS_TOKEN` secret before expiration
- Monitor workflow failures for token expiration messages

### Workflow Updates
- The workflow file is at `.github/workflows/update-api-docs.yml`
- Modify trigger conditions, paths, or configuration as needed
- Test changes with manual workflow dispatch

## Security Notes

- The `API_DOCS_TOKEN` provides access to the `olivium-api-docs` repository
- Keep the token secure and rotate it regularly
- The pipeline uses mock configuration to avoid exposing real credentials
- No sensitive data should be included in the generated swagger.json
