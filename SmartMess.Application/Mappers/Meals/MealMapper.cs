namespace SmartMess.Application.Mappers.Meals;

public static class MealMapper
{
    public static MealEntry ToEntry(Meal m) => new(m.MemberId, m.MealTypeId, m.Quantity);
}
