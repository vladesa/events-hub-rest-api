using Domain.Categories;

namespace Tests.Data;

public static class CategoriesData
{
    public static Category MainCategory => Category.New(CategoryId.New(), "Concert");
    public static Category SecondaryCategory => Category.New(CategoryId.New(), "Stand-up");
    public static Category ExtraCategory => Category.New(CategoryId.New(), "Festival");
}