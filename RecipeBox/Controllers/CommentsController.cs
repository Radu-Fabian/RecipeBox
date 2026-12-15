using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

[Authorize]
public class CommentsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommentsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> New(Comment comment)
    {
        bool recipeExists = await db.Recipes.AnyAsync(r => r.Id == comment.RecipeId);
        if (!recipeExists)
            return NotFound();

        var trimmedContent = comment.Content?.Trim() ?? string.Empty;
        ModelState.Remove(nameof(Comment.UserId));

        if (string.IsNullOrWhiteSpace(trimmedContent) &&
            !(ModelState.TryGetValue(nameof(Comment.Content), out var contentEntry) && contentEntry.Errors.Count > 0))
        {
            ModelState.AddModelError(nameof(Comment.Content), "Comment content is required.");
        }

        if (ModelState.IsValid)
        {
            var newComment = new Comment
            {
                RecipeId = comment.RecipeId,
                UserId = _userManager.GetUserId(User)!,
                Content = trimmedContent,
                CreatedAt = DateTime.Now
            };

            db.Comments.Add(newComment);
            await db.SaveChangesAsync();
            TempData["message"] = "The comment has been added!";
        }
        else
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
            TempData["message"] = firstError ?? "Comment content is required.";
        }

        return RedirectToAction("Show", "Recipes", new { id = comment.RecipeId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var comment = await db.Comments.FindAsync(id);
        if(comment is null)
            return NotFound();

        if(comment.UserId != _userManager.GetUserId(User)) {
            TempData["message"] = "You do not have permission to edit this comment!";
            return RedirectToAction("Show", "Recipes", new { id = comment.RecipeId });
        }
        return View(comment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Comment requestComment)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment is null)
            return NotFound();
        
        if (comment.UserId != _userManager.GetUserId(User)) {
            TempData["message"] = "You do not have permission to edit this comment!";
            return RedirectToAction("Show", "Recipes", new { id = comment.RecipeId });
        }

        requestComment.Content = requestComment.Content?.Trim() ?? string.Empty;
        ModelState.Remove(nameof(Comment.UserId));

        if (string.IsNullOrWhiteSpace(requestComment.Content) &&
            !(ModelState.TryGetValue(nameof(Comment.Content), out var contentEntry) && contentEntry.Errors.Count > 0))
        {
            ModelState.AddModelError(nameof(Comment.Content), "Comment content is required.");
        }

        if (ModelState.IsValid) {
            comment.Content = requestComment.Content;
            await db.SaveChangesAsync();
            TempData["message"] = "The comment has been updated!";
            return RedirectToAction("Show", "Recipes", new { id = comment.RecipeId });
        }

        requestComment.Id = comment.Id;
        requestComment.RecipeId = comment.RecipeId;
        return View(requestComment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await db.Comments.FindAsync(id);

        if (comment is null) 
            return NotFound();
        
        var currentUserId = _userManager.GetUserId(User);
        if (comment.UserId != currentUserId && !User.IsInRole(Roles.Admin)) {
            TempData["message"] = "You do not have permission to delete this comment!";
            return RedirectToAction("Show", "Recipes", new { id = comment.RecipeId });
        }

        int recipeId = comment.RecipeId;
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        TempData["message"] = "The comment has been deleted!";

        return RedirectToAction("Show", "Recipes", new { id = recipeId });
    }
}