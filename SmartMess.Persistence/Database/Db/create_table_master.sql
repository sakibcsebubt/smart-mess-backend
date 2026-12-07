-- Creates every table with its indexes. A table that already exists is left as it is.

IF OBJECT_ID(N'dbo.ActivityLogs', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ActivityLogs] (
        [Id] bigint NOT NULL IDENTITY,
        [At] datetimeoffset NOT NULL,
        [UserId] int NULL,
        [UserName] nvarchar(300) NOT NULL,
        [Module] nvarchar(40) NOT NULL,
        [Action] nvarchar(20) NOT NULL,
        [EntityId] nvarchar(300) NULL,
        [Summary] nvarchar(300) NOT NULL,
        [OldValues] nvarchar(max) NULL,
        [NewValues] nvarchar(max) NULL,
        [Reason] nvarchar(300) NULL,
        CONSTRAINT [PK_ActivityLogs] PRIMARY KEY ([Id])
    );
    CREATE INDEX [IX_ActivityLogs_At] ON [dbo].[ActivityLogs] ([At]);
    CREATE INDEX [IX_ActivityLogs_Module_At] ON [dbo].[ActivityLogs] ([Module], [At]);
END;

IF OBJECT_ID(N'dbo.ExpenseCategories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExpenseCategories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(60) NOT NULL,
        [Group] nvarchar(20) NOT NULL,
        [IncludeInMealRate] bit NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_ExpenseCategories] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [IX_ExpenseCategories_Group_Name] ON [dbo].[ExpenseCategories] ([Group], [Name]);
END;

IF OBJECT_ID(N'dbo.MealTypes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MealTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_MealTypes] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [IX_MealTypes_Name] ON [dbo].[MealTypes] ([Name]);
END;

IF OBJECT_ID(N'dbo.MonthlySettlements', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MonthlySettlements] (
        [Id] int NOT NULL IDENTITY,
        [Period] int NOT NULL,
        [ClosedAt] datetimeoffset NOT NULL,
        [ClosedById] int NOT NULL,
        [SnapshotJson] nvarchar(max) NOT NULL,
        [ReopenedAt] datetimeoffset NULL,
        [ReopenReason] nvarchar(300) NULL,
        CONSTRAINT [PK_MonthlySettlements] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [IX_MonthlySettlements_Period] ON [dbo].[MonthlySettlements] ([Period]) WHERE [ReopenedAt] IS NULL;
END;

IF OBJECT_ID(N'dbo.StoredFiles', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StoredFiles] (
        [Id] uniqueidentifier NOT NULL,
        [FileName] nvarchar(300) NOT NULL,
        [ContentType] nvarchar(300) NOT NULL,
        [Size] bigint NOT NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [CreatedById] int NOT NULL,
        CONSTRAINT [PK_StoredFiles] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'dbo.SystemSettings', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SystemSettings] (
        [Id] int NOT NULL,
        [MessName] nvarchar(300) NOT NULL,
        [MessAddress] nvarchar(300) NULL,
        [Currency] nvarchar(300) NOT NULL,
        [TimeZone] nvarchar(300) NOT NULL,
        [MonthStartDay] int NOT NULL,
        [RentShareRule] nvarchar(20) NOT NULL,
        [KhalaShareRule] nvarchar(20) NOT NULL,
        [UtilityShareRule] nvarchar(20) NOT NULL,
        [KhalaInMealRate] bit NOT NULL,
        [PaymentMethods] nvarchar(2000) NOT NULL,
        CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'dbo.Bills', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Bills] (
        [Id] int NOT NULL IDENTITY,
        [Kind] nvarchar(20) NOT NULL,
        [Period] int NOT NULL,
        [Date] date NOT NULL,
        [DueDate] date NULL,
        [CategoryId] int NULL,
        [Payee] nvarchar(100) NOT NULL,
        [BaseAmount] decimal(18,2) NOT NULL,
        [AdditionalAmount] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [ShareRule] nvarchar(20) NOT NULL,
        [Notes] nvarchar(300) NULL,
        [ReceiptId] uniqueidentifier NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [CreatedById] int NOT NULL,
        [DeletedAt] datetimeoffset NULL,
        CONSTRAINT [PK_Bills] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Bills_ExpenseCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ExpenseCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bills_StoredFiles_ReceiptId] FOREIGN KEY ([ReceiptId]) REFERENCES [dbo].[StoredFiles] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Bills_CategoryId] ON [dbo].[Bills] ([CategoryId]);
    CREATE INDEX [IX_Bills_Period_Kind] ON [dbo].[Bills] ([Period], [Kind]);
    CREATE INDEX [IX_Bills_ReceiptId] ON [dbo].[Bills] ([ReceiptId]);
    CREATE UNIQUE INDEX [UX_Bills_OneRentPerMonth] ON [dbo].[Bills] ([Period]) WHERE [Kind] = 'Rent' AND [DeletedAt] IS NULL;
    CREATE UNIQUE INDEX [UX_Bills_OneSalaryPerKhala] ON [dbo].[Bills] ([Period], [Payee]) WHERE [Kind] = 'Khala' AND [DeletedAt] IS NULL;
END;

IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Members] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(300) NOT NULL,
        [Phone] nvarchar(300) NOT NULL,
        [Email] nvarchar(300) NULL,
        [Address] nvarchar(300) NULL,
        [PhotoId] uniqueidentifier NULL,
        [JoiningDate] date NOT NULL,
        [LeavingDate] date NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        CONSTRAINT [PK_Members] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Members_StoredFiles_PhotoId] FOREIGN KEY ([PhotoId]) REFERENCES [dbo].[StoredFiles] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Members_PhotoId] ON [dbo].[Members] ([PhotoId]);
END;

IF OBJECT_ID(N'dbo.BillPayouts', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BillPayouts] (
        [Id] int NOT NULL IDENTITY,
        [BillId] int NOT NULL,
        [Date] date NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentMethod] nvarchar(300) NOT NULL,
        [Notes] nvarchar(300) NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [CreatedById] int NOT NULL,
        [DeletedAt] datetimeoffset NULL,
        CONSTRAINT [PK_BillPayouts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BillPayouts_Bills_BillId] FOREIGN KEY ([BillId]) REFERENCES [dbo].[Bills] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_BillPayouts_BillId] ON [dbo].[BillPayouts] ([BillId]);
END;

IF OBJECT_ID(N'dbo.BazarDeposits', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BazarDeposits] (
        [Id] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [Kind] nvarchar(20) NOT NULL,
        [Date] date NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentMethod] nvarchar(300) NOT NULL,
        [Description] nvarchar(300) NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [CreatedById] int NOT NULL,
        [DeletedAt] datetimeoffset NULL,
        CONSTRAINT [PK_BazarDeposits] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BazarDeposits_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_BazarDeposits_Date] ON [dbo].[BazarDeposits] ([Date]);
    CREATE INDEX [IX_BazarDeposits_MemberId_Date] ON [dbo].[BazarDeposits] ([MemberId], [Date]);
END;

IF OBJECT_ID(N'dbo.BazarTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BazarTransactions] (
        [Id] int NOT NULL IDENTITY,
        [Date] date NOT NULL,
        [PurchasedById] int NULL,
        [PaidById] int NULL,
        [PaymentMethod] nvarchar(300) NOT NULL,
        [Notes] nvarchar(300) NULL,
        [ReceiptId] uniqueidentifier NULL,
        [Total] decimal(18,2) NOT NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [CreatedById] int NOT NULL,
        [DeletedAt] datetimeoffset NULL,
        CONSTRAINT [PK_BazarTransactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BazarTransactions_Members_PaidById] FOREIGN KEY ([PaidById]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BazarTransactions_Members_PurchasedById] FOREIGN KEY ([PurchasedById]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BazarTransactions_StoredFiles_ReceiptId] FOREIGN KEY ([ReceiptId]) REFERENCES [dbo].[StoredFiles] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_BazarTransactions_Date] ON [dbo].[BazarTransactions] ([Date]);
    CREATE INDEX [IX_BazarTransactions_PaidById] ON [dbo].[BazarTransactions] ([PaidById]);
    CREATE INDEX [IX_BazarTransactions_PurchasedById] ON [dbo].[BazarTransactions] ([PurchasedById]);
    CREATE INDEX [IX_BazarTransactions_ReceiptId] ON [dbo].[BazarTransactions] ([ReceiptId]);
END;

IF OBJECT_ID(N'dbo.BillShares', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BillShares] (
        [Id] int NOT NULL IDENTITY,
        [BillId] int NOT NULL,
        [MemberId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_BillShares] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BillShares_Bills_BillId] FOREIGN KEY ([BillId]) REFERENCES [dbo].[Bills] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_BillShares_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_BillShares_BillId_MemberId] ON [dbo].[BillShares] ([BillId], [MemberId]);
    CREATE INDEX [IX_BillShares_MemberId] ON [dbo].[BillShares] ([MemberId]);
END;

IF OBJECT_ID(N'dbo.Meals', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Meals] (
        [Id] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [Date] date NOT NULL,
        [MealTypeId] int NOT NULL,
        [Quantity] decimal(4,1) NOT NULL,
        [UpdatedAt] datetimeoffset NOT NULL,
        CONSTRAINT [PK_Meals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Meals_MealTypes_MealTypeId] FOREIGN KEY ([MealTypeId]) REFERENCES [dbo].[MealTypes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Meals_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Meals_Date] ON [dbo].[Meals] ([Date]);
    CREATE INDEX [IX_Meals_MealTypeId] ON [dbo].[Meals] ([MealTypeId]);
    CREATE UNIQUE INDEX [IX_Meals_MemberId_Date_MealTypeId] ON [dbo].[Meals] ([MemberId], [Date], [MealTypeId]);
END;

IF OBJECT_ID(N'dbo.MemberPayments', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MemberPayments] (
        [Id] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [Date] date NOT NULL,
        [Type] nvarchar(30) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentMethod] nvarchar(300) NOT NULL,
        [Description] nvarchar(300) NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [CreatedById] int NOT NULL,
        [DeletedAt] datetimeoffset NULL,
        CONSTRAINT [PK_MemberPayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberPayments_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_MemberPayments_Date] ON [dbo].[MemberPayments] ([Date]);
    CREATE INDEX [IX_MemberPayments_MemberId_Date] ON [dbo].[MemberPayments] ([MemberId], [Date]);
END;

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [FullName] nvarchar(300) NOT NULL,
        [PasswordHash] nvarchar(300) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [IsActive] bit NOT NULL,
        [SecurityStamp] uniqueidentifier NOT NULL,
        [FailedLogins] int NOT NULL,
        [LockedUntil] datetimeoffset NULL,
        [LastLoginAt] datetimeoffset NULL,
        [MemberId] int NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Members] ([Id]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_Users_MemberId] ON [dbo].[Users] ([MemberId]) WHERE [MemberId] IS NOT NULL;
    CREATE UNIQUE INDEX [IX_Users_Username] ON [dbo].[Users] ([Username]);
END;

IF OBJECT_ID(N'dbo.BazarItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BazarItems] (
        [Id] int NOT NULL IDENTITY,
        [BazarTransactionId] int NOT NULL,
        [CategoryId] int NOT NULL,
        [Name] nvarchar(300) NOT NULL,
        [Quantity] decimal(10,3) NOT NULL,
        [Unit] nvarchar(20) NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_BazarItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BazarItems_BazarTransactions_BazarTransactionId] FOREIGN KEY ([BazarTransactionId]) REFERENCES [dbo].[BazarTransactions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_BazarItems_ExpenseCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ExpenseCategories] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_BazarItems_BazarTransactionId] ON [dbo].[BazarItems] ([BazarTransactionId]);
    CREATE INDEX [IX_BazarItems_CategoryId] ON [dbo].[BazarItems] ([CategoryId]);
END;

IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Notifications] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Type] nvarchar(20) NOT NULL,
        [Title] nvarchar(300) NOT NULL,
        [Body] nvarchar(300) NOT NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [ReadAt] datetimeoffset NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Notifications_UserId_ReadAt] ON [dbo].[Notifications] ([UserId], [ReadAt]);
END;
