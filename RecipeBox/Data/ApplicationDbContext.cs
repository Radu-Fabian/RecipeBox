using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Models;

namespace RecipeBox.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{       
    public DbSet<Collection> Collections { get; set; } 
    public DbSet<Category> Categories { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<CollectionRecipe>  CollectionRecipes { get; set; }
    public DbSet<RecipeTag> RecipeTags { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Vote> Votes { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Vote>().HasKey(v => new{v.UserId, v.RecipeId });
        builder.Entity<CollectionRecipe>().HasKey(v => new{v.CollectionId,v.RecipeId});
        builder.Entity<RecipeTag>().HasKey(v => new { v.RecipeId, v.TagId });
        
        // Triunghiul Votes:
        // - Cand stergem o reteta -> voturile ei se sterg automat (Cascade, implicit).
        // - Cand stergem un user -> stergerea automata a voturilor lui este blocata (Restrict).
        builder.Entity<Vote>()
            .HasOne(v => v.User)
            .WithMany(u => u.Votes)
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Triunghiul Comments:
        // - Cand stergem o reteta -> comentariile ei se sterg automat (Cascade, implicit).
        // - Cand stergem un user -> stergerea automata a comentariilor lui este blocata (Restrict).
        builder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Rombul CollectionRecipes:
        // - Cand stergem o reteta -> dispare automat din toate colectiile utilizatorilor (Cascade, implicit).
        // - Cand stergem o colectie -> trebuie sa stergem intai inregistrarile din CollectionRecipes in controller (Restrict).
        builder.Entity<CollectionRecipe>()
            .HasOne(cr => cr.Collection)
            .WithMany(c => c.CollectionRecipes)
            .HasForeignKey(cr => cr.CollectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
