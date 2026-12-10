CREATE TABLE dbo.EmailScanHistory
(
    EmailScanID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    SenderEmail NVARCHAR(320) NOT NULL,
    EmailSubject NVARCHAR(500) NOT NULL,
    RiskScore INT NOT NULL,
    SecurityStatus NVARCHAR(50) NOT NULL,
    DetectedIndicators NVARCHAR(MAX) NULL,
    ScanDate DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_EmailScanHistory_Users
        FOREIGN KEY (UserID)
        REFERENCES dbo.Users(UserID)
);