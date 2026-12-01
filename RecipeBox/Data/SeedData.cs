using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Models;

namespace RecipeBox.Data;

public static class SeedData
{
    private static readonly string[] DefaultRoles =
    [
        Roles.Admin,
        Roles.User
    ];

    private static readonly UserSeed[] DefaultUsers =
    [
        new(
            Email: "admin@recipebox.com",
            Password: "Admin1!",
            FirstName: "Admin",
            LastName: "RecipeBox",
            Role: Roles.Admin,
            About: "RecipeBox platform administrator curating categories and keeping the community tidy.",
            ProfileImageUrl: "https://images.unsplash.com/photo-1560250097-0b93528c311a?auto=format&fit=crop&w=300&q=80"),
        new(
            Email: "user@recipebox.com",
            Password: "User1!",
            FirstName: "Default",
            LastName: "User",
            Role: Roles.User,
            About: "Everyday home cook collecting fresh, quick meal ideas for busy weekdays.",
            ProfileImageUrl: "https://images.unsplash.com/photo-1535713875002-d1d0cf377fde?auto=format&fit=crop&w=300&q=80"),
        new(
            Email: "elena.popescu@recipebox.com",
            Password: "Recipe1!",
            FirstName: "Elena",
            LastName: "Popescu",
            Role: Roles.User,
            About: "Home baker and weekend brunch enthusiast sharing cozy Mediterranean and comfort recipes.",
            ProfileImageUrl: "https://images.unsplash.com/photo-1494790108377-be9c29b29330?auto=format&fit=crop&w=300&q=80"),
        new(
            Email: "marco.rossi@recipebox.com",
            Password: "Recipe1!",
            FirstName: "Marco",
            LastName: "Rossi",
            Role: Roles.User,
            About: "Passionate about slow-simmered soups, fresh herbs, and simple seasonal cooking.",
            ProfileImageUrl: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=300&q=80"),
        new(
            Email: "hana.tanaka@recipebox.com",
            Password: "Recipe1!",
            FirstName: "Hana",
            LastName: "Tanaka",
            Role: Roles.User,
            About: "Weeknight cook focused on bold broths, balanced bowls, and quick protein-rich dinners.",
            ProfileImageUrl: "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?auto=format&fit=crop&w=300&q=80")
    ];

    private static readonly string[] DefaultCategories =
    [
        "Breakfast",
        "Soups",
        "Main Courses",
        "Salads",
        "Desserts"
    ];

    private static readonly RecipeSeed[] DefaultRecipes =
    [
        new(
            Title: "Classic Shakshuka with Feta",
            Description: "Saute diced onion and red bell pepper in olive oil until tender, then stir in garlic, cumin, and smoked paprika. Pour in crushed tomatoes and simmer for 10 minutes until thickened. Make small wells in the sauce, crack in the eggs, cover, and cook until the whites are set. Finish with crumbled feta and fresh parsley.",
            Ingredients:
            [
                "2 tbsp extra-virgin olive oil",
                "1 medium yellow onion, diced",
                "1 red bell pepper, diced",
                "3 cloves garlic, minced",
                "1 tsp ground cumin",
                "1 tsp smoked paprika",
                "400 g crushed tomatoes",
                "4 large eggs",
                "60 g feta cheese, crumbled",
                "2 tbsp fresh flat-leaf parsley, chopped"
            ],
            PrepTimeMinutes: 25,
            Servings: 3,
            ImageUrl: "https://images.unsplash.com/photo-1590412200988-a436970781fa?auto=format&fit=crop&w=800&q=80",
            CreatedAt: new DateTime(2026, 11, 20, 8, 30, 0, DateTimeKind.Utc),
            AuthorEmail: "elena.popescu@recipebox.com",
            CategoryName: "Breakfast",
            Tags: ["Vegetarian", "One Pot", "Mediterranean", "Quick"]),
        new(
            Title: "Creamy Roasted Tomato Basil Soup",
            Description: "Roast halved plum tomatoes, garlic cloves, and onion wedges with olive oil and salt at 200 C for 25 minutes until caramelized. Transfer to a pot with vegetable broth and simmer for 10 minutes. Blend until silky smooth, stir in fresh basil and heavy cream, and season to taste with cracked black pepper.",
            Ingredients:
            [
                "1 kg ripe plum tomatoes, halved",
                "1 large yellow onion, quartered",
                "5 cloves garlic, peeled",
                "3 tbsp olive oil",
                "750 ml vegetable broth",
                "100 ml heavy cream",
                "1 handful fresh basil leaves",
                "1 tsp sea salt",
                "1/2 tsp freshly cracked black pepper"
            ],
            PrepTimeMinutes: 35,
            Servings: 4,
            ImageUrl: "https://images.unsplash.com/photo-1547592166-23ac45744acd?auto=format&fit=crop&w=800&q=80",
            CreatedAt: new DateTime(2026, 11, 22, 12, 15, 0, DateTimeKind.Utc),
            AuthorEmail: "marco.rossi@recipebox.com",
            CategoryName: "Soups",
            Tags: ["Vegetarian", "Comfort Food", "One Pot", "Healthy"]),
        new(
            Title: "Lemon Herb Pan-Seared Salmon",
            Description: "Pat salmon fillets dry and season generously with salt, black pepper, and dried oregano. Sear skin-side down in hot olive oil for 4 minutes until crisp, then flip and add butter, minced garlic, and lemon juice. Baste the fillets for 2 minutes until flaky and garnish with chopped fresh dill and lemon slices.",
            Ingredients:
            [
                "2 salmon fillets (180 g each), skin on",
                "1 tbsp olive oil",
                "2 tbsp unsalted butter",
                "2 cloves garlic, minced",
                "1 lemon (juiced and half sliced)",
                "1/2 tsp dried oregano",
                "2 tbsp fresh dill, chopped",
                "Salt and black pepper to taste"
            ],
            PrepTimeMinutes: 20,
            Servings: 2,
            ImageUrl: "https://images.unsplash.com/photo-1467003909585-2f8a72700288?auto=format&fit=crop&w=800&q=80",
            CreatedAt: new DateTime(2026, 11, 24, 18, 0, 0, DateTimeKind.Utc),
            AuthorEmail: "hana.tanaka@recipebox.com",
            CategoryName: "Main Courses",
            Tags: ["High Protein", "Quick", "Healthy", "Mediterranean"]),
        new(
            Title: "Spicy Chicken Ramen Bowl",
            Description: "Sear sliced chicken breast in sesame oil with ginger, garlic, and chili paste until golden. Pour in chicken broth and soy sauce, then simmer gently for 12 minutes. Cook ramen noodles separately, divide into bowls, ladle the rich spicy broth and chicken over top, and finish with soft-boiled eggs and green onions.",
            Ingredients:
            [
                "250 g boneless chicken breast, thinly sliced",
                "1 tbsp toasted sesame oil",
                "1 tbsp fresh ginger, grated",
                "3 cloves garlic, minced",
                "1 tbsp chili garlic paste",
                "900 ml chicken broth",
                "2 tbsp low-sodium soy sauce",
                "200 g ramen noodles",
                "2 soft-boiled eggs, halved",
                "3 green onions, thinly sliced"
            ],
            PrepTimeMinutes: 30,
            Servings: 2,
            ImageUrl: "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?auto=format&fit=crop&w=800&q=80",
            CreatedAt: new DateTime(2026, 11, 26, 19, 30, 0, DateTimeKind.Utc),
            AuthorEmail: "hana.tanaka@recipebox.com",
            CategoryName: "Soups",
            Tags: ["High Protein", "Comfort Food", "Spicy"]),
        new(
            Title: "Mediterranean Chickpea Quinoa Salad",
            Description: "Combine cooked cooled quinoa, rinsed chickpeas, diced cucumber, halved cherry tomatoes, thinly sliced red onion, and kalamata olives in a large bowl. Whisk together olive oil, fresh lemon juice, oregano, and a pinch of salt. Toss the salad with the dressing and top with crumbled feta and chopped parsley.",
            Ingredients:
            [
                "250 g cooked quinoa, cooled",
                "400 g canned chickpeas, drained and rinsed",
                "1 crisp cucumber, diced",
                "200 g cherry tomatoes, halved",
                "1/2 small red onion, thinly sliced",
                "60 g pitted kalamata olives, sliced",
                "80 g feta cheese, crumbled",
                "3 tbsp extra-virgin olive oil",
                "2 tbsp fresh lemon juice",
                "1 tsp dried oregano"
            ],
            PrepTimeMinutes: 15,
            Servings: 4,
            ImageUrl: "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?auto=format&fit=crop&w=800&q=80",
            CreatedAt: new DateTime(2026, 11, 27, 13, 0, 0, DateTimeKind.Utc),
            AuthorEmail: "user@recipebox.com",
            CategoryName: "Salads",
            Tags: ["Vegetarian", "Quick", "Healthy", "Mediterranean"]),
        new(
            Title: "Warm Cinnamon Apple Crumble",
            Description: "Toss peeled sliced apples with brown sugar, ground cinnamon, nutmeg, and lemon juice, then spread evenly in a baking dish. Rub cold cubed butter into rolled oats, flour, and sugar until crumbly and scatter over the apples. Bake at 180 C for 35 minutes until golden brown and bubbling around the edges.",
            Ingredients:
            [
                "6 medium apples, peeled and thinly sliced",
                "80 g light brown sugar, divided",
                "2 tsp ground cinnamon",
                "1/4 tsp ground nutmeg",
                "1 tbsp fresh lemon juice",
                "120 g all-purpose flour",
                "90 g rolled oats",
                "100 g cold unsalted butter, cubed",
                "1 pinch fine sea salt"
            ],
            PrepTimeMinutes: 45,
            Servings: 6,
            ImageUrl: "https://images.unsplash.com/photo-1568571780765-9276ac8b75a2?auto=format&fit=crop&w=800&q=80",
            CreatedAt: new DateTime(2026, 11, 29, 16, 45, 0, DateTimeKind.Utc),
            AuthorEmail: "elena.popescu@recipebox.com",
            CategoryName: "Desserts",
            Tags: ["Vegetarian", "Comfort Food", "Sweet", "Family Friendly"])
    ];

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await EnsureRolesAsync(roleManager);
        var usersByEmail = await EnsureUsersAsync(userManager);
        var categoriesByName = await EnsureCategoriesAsync(db);
        var tagsByName = await EnsureTagsAsync(db, DefaultRecipes);
        var resolvedRecipes = await EnsureRecipesAsync(db, usersByEmail, categoriesByName, DefaultRecipes);
        await EnsureRecipeTagsAsync(db, resolvedRecipes, tagsByName);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in DefaultRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var createResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to seed role '{role}': {errors}");
                }
            }
        }
    }

    private static async Task<Dictionary<string, ApplicationUser>> EnsureUsersAsync(
        UserManager<ApplicationUser> userManager)
    {
        var usersByEmail = new Dictionary<string, ApplicationUser>(StringComparer.OrdinalIgnoreCase);

        foreach (var seed in DefaultUsers)
        {
            var user = await EnsureUserAsync(userManager, seed);
            usersByEmail[seed.Email] = user;
        }

        return usersByEmail;
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        UserSeed seed)
    {
        var user = await userManager.FindByEmailAsync(seed.Email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = seed.Email,
                Email = seed.Email,
                EmailConfirmed = true,
                FirstName = seed.FirstName,
                LastName = seed.LastName,
                About = seed.About,
                ProfileImageUrl = seed.ProfileImageUrl
            };

            var createResult = await userManager.CreateAsync(user, seed.Password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to seed user '{seed.Email}': {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, seed.Role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, seed.Role);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to add role '{seed.Role}' to user '{seed.Email}': {errors}");
            }
        }

        return user;
    }

    private static async Task<Dictionary<string, Category>> EnsureCategoriesAsync(ApplicationDbContext db)
    {
        var existingCategories = await db.Categories.ToListAsync();
        var categoriesByName = new Dictionary<string, Category>(StringComparer.OrdinalIgnoreCase);

        foreach (var category in existingCategories)
        {
            categoriesByName.TryAdd(category.Name.Trim(), category);
        }

        var added = false;
        foreach (var categoryName in DefaultCategories)
        {
            var trimmedName = categoryName.Trim();
            if (categoriesByName.ContainsKey(trimmedName))
            {
                continue;
            }

            var category = new Category { Name = trimmedName };
            db.Categories.Add(category);
            categoriesByName[trimmedName] = category;
            added = true;
        }

        if (added)
        {
            await db.SaveChangesAsync();
        }

        return categoriesByName;
    }

    private static async Task<Dictionary<string, Tag>> EnsureTagsAsync(
        ApplicationDbContext db,
        IEnumerable<RecipeSeed> recipeSeeds)
    {
        var existingTags = await db.Tags.ToListAsync();
        var tagsByName = new Dictionary<string, Tag>(StringComparer.OrdinalIgnoreCase);

        foreach (var tag in existingTags)
        {
            tagsByName.TryAdd(tag.Name.Trim(), tag);
        }

        var desiredTagNames = recipeSeeds
            .SelectMany(r => r.Tags)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        var added = false;
        foreach (var tagName in desiredTagNames)
        {
            if (tagsByName.ContainsKey(tagName))
            {
                continue;
            }

            var tag = new Tag { Name = tagName };
            db.Tags.Add(tag);
            tagsByName[tagName] = tag;
            added = true;
        }

        if (added)
        {
            await db.SaveChangesAsync();
        }

        return tagsByName;
    }

    private static async Task<List<(Recipe Recipe, RecipeSeed Seed)>> EnsureRecipesAsync(
        ApplicationDbContext db,
        Dictionary<string, ApplicationUser> usersByEmail,
        Dictionary<string, Category> categoriesByName,
        IEnumerable<RecipeSeed> recipeSeeds)
    {
        var seededUserIds = usersByEmail.Values
            .Select(u => u.Id)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var existingRecipes = await db.Recipes
            .Where(r => seededUserIds.Contains(r.UserId))
            .ToListAsync();

        var recipesByKey = new Dictionary<RecipeLookupKey, Recipe>();
        foreach (var recipe in existingRecipes)
        {
            recipesByKey.TryAdd(CreateRecipeLookupKey(recipe.UserId, recipe.Title), recipe);
        }

        var resolvedRecipes = new List<(Recipe Recipe, RecipeSeed Seed)>();
        var added = false;

        foreach (var seed in recipeSeeds)
        {
            var author = usersByEmail[seed.AuthorEmail];
            var category = categoriesByName[seed.CategoryName.Trim()];
            var lookupKey = CreateRecipeLookupKey(author.Id, seed.Title);

            if (!recipesByKey.TryGetValue(lookupKey, out var recipe))
            {
                recipe = new Recipe
                {
                    UserId = author.Id,
                    CategoryId = category.Id,
                    Title = seed.Title.Trim(),
                    Description = seed.Description.Trim(),
                    Ingredients = [.. seed.Ingredients],
                    PrepTimeMinutes = seed.PrepTimeMinutes,
                    Servings = seed.Servings,
                    ImageUrl = seed.ImageUrl,
                    CreatedAt = seed.CreatedAt
                };

                db.Recipes.Add(recipe);
                recipesByKey[lookupKey] = recipe;
                added = true;
            }

            resolvedRecipes.Add((recipe, seed));
        }

        if (added)
        {
            await db.SaveChangesAsync();
        }

        return resolvedRecipes;
    }

    private static async Task EnsureRecipeTagsAsync(
        ApplicationDbContext db,
        List<(Recipe Recipe, RecipeSeed Seed)> resolvedRecipes,
        Dictionary<string, Tag> tagsByName)
    {
        if (resolvedRecipes.Count == 0)
        {
            return;
        }

        var recipeIds = resolvedRecipes
            .Select(r => r.Recipe.Id)
            .Distinct()
            .ToList();

        var existingLinks = (await db.RecipeTags
                .Where(rt => recipeIds.Contains(rt.RecipeId))
                .Select(rt => new { rt.RecipeId, rt.TagId })
                .ToListAsync())
            .Select(x => (x.RecipeId, x.TagId))
            .ToHashSet();

        var added = false;
        foreach (var (recipe, seed) in resolvedRecipes)
        {
            foreach (var rawTagName in seed.Tags)
            {
                var tagName = rawTagName.Trim();
                if (!tagsByName.TryGetValue(tagName, out var tag))
                {
                    continue;
                }

                if (existingLinks.Add((recipe.Id, tag.Id)))
                {
                    db.RecipeTags.Add(new RecipeTag
                    {
                        RecipeId = recipe.Id,
                        TagId = tag.Id
                    });
                    added = true;
                }
            }
        }

        if (added)
        {
            await db.SaveChangesAsync();
        }
    }

    private static RecipeLookupKey CreateRecipeLookupKey(string userId, string title) =>
        new(userId, title.Trim().ToUpperInvariant());

    private sealed record UserSeed(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string Role,
        string About,
        string ProfileImageUrl);

    private sealed record RecipeSeed(
        string Title,
        string Description,
        string[] Ingredients,
        int PrepTimeMinutes,
        int Servings,
        string ImageUrl,
        DateTime CreatedAt,
        string AuthorEmail,
        string CategoryName,
        string[] Tags);

    private readonly record struct RecipeLookupKey(string UserId, string NormalizedTitle);
}
