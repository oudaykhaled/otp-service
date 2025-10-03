-- Create ApplicationRefs table
CREATE TABLE IF NOT EXISTS "ApplicationRefs" (
    "ID" UUID PRIMARY KEY,
    "ApplicationName" VARCHAR(255) NOT NULL
);

-- Create Phones table
CREATE TABLE IF NOT EXISTS "Phones" (
    "ID" BIGSERIAL PRIMARY KEY,
    "PhoneNumber" VARCHAR(50) NOT NULL,
    "OTPSentDate" TIMESTAMP NOT NULL,
    "OTP" VARCHAR(10) NOT NULL,
    "ApplicationId" UUID NOT NULL,
    FOREIGN KEY ("ApplicationId") REFERENCES "ApplicationRefs" ("ID")
);

-- Create EF Core migrations history table
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" VARCHAR(150) NOT NULL,
    "ProductVersion" VARCHAR(32) NOT NULL,
    PRIMARY KEY ("MigrationId")
);

-- Insert default application
INSERT INTO "ApplicationRefs" ("ID", "ApplicationName")
VALUES ('12345678-1234-1234-1234-123456789012', 'Default App')
ON CONFLICT ("ID") DO NOTHING; 