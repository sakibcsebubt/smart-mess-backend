-- Starting values for an empty mess. Tables that already have rows are left as they are.

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemSettings])
BEGIN
    INSERT INTO [dbo].[SystemSettings] ([Id], [MessName], [Currency], [TimeZone], [MonthStartDay], [RentShareRule], [KhalaShareRule], [UtilityShareRule], [KhalaInMealRate], [PaymentMethods])
    VALUES (1, N'My Mess', N'BDT', N'Asia/Dhaka', 1, N'ByDays', N'ByDays', N'ByDays', 0, N'["Cash","bKash","Nagad","Bank"]');
END;

IF NOT EXISTS (SELECT 1 FROM [dbo].[MealTypes])
BEGIN
    INSERT INTO [dbo].[MealTypes] ([Name], [SortOrder], [IsActive])
    VALUES
        (N'Breakfast', 1, 1),
        (N'Lunch', 2, 1),
        (N'Dinner', 3, 1);
END;

IF NOT EXISTS (SELECT 1 FROM [dbo].[ExpenseCategories])
BEGIN
    INSERT INTO [dbo].[ExpenseCategories] ([Name], [Group], [IncludeInMealRate], [IsActive])
    VALUES
        (N'Rice & Grains', N'Bazar', 1, 1),
        (N'Fish & Meat', N'Bazar', 1, 1),
        (N'Vegetables', N'Bazar', 1, 1),
        (N'Oil & Spices', N'Bazar', 1, 1),
        (N'Eggs & Dairy', N'Bazar', 1, 1),
        (N'Cooking Gas', N'Bazar', 1, 1),
        (N'Other Food', N'Bazar', 1, 1),
        (N'Non-food Items', N'Bazar', 0, 1),
        (N'Electricity', N'Utility', 0, 1),
        (N'Gas', N'Utility', 0, 1),
        (N'Water', N'Utility', 0, 1),
        (N'Internet', N'Utility', 0, 1),
        (N'Cleaning Supplies', N'Household', 0, 1),
        (N'House Maintenance', N'Household', 0, 1),
        (N'Household Items', N'Household', 0, 1),
        (N'Repair Costs', N'Household', 0, 1),
        (N'Other Expenses', N'Household', 0, 1);
END;
