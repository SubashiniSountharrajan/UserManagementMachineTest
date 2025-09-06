using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models;


namespace UserManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PostsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _db.Posts
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return Ok(posts);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] Post post)
        {
            post.CreatedAt = DateTime.UtcNow;
            post.CreatedBy = User.Identity?.Name ?? "anonymous";
            _db.Posts.Add(post);
            await _db.SaveChangesAsync();
            return Ok(post);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, [FromBody] Post updatedPost)
        {
            var post = await _db.Posts.FindAsync(id);
            if (post == null) return NotFound();

            post.Title = updatedPost.Title;
            post.Description = updatedPost.Description;

            await _db.SaveChangesAsync();
            return Ok(post);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _db.Posts.FindAsync(id);
            if (post == null) return NotFound();

            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        [HttpPost("{id}/like")]
        public async Task<IActionResult> ToggleLikePost(int id)
        {
            var userName = User.Identity?.Name;
            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User not logged in");

            var post = await _db.Posts.Include(p => p.PostLikes)
                                      .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
                return NotFound();

            var existingLike = post.PostLikes.FirstOrDefault(l => l.UserId == userName);

            if (existingLike != null)
            {
                post.PostLikes.Remove(existingLike);
                post.Likes = post.PostLikes.Count;
                await _db.SaveChangesAsync();
                return Ok(new { likes = post.Likes, liked = false });
            }
            else
            {
                post.PostLikes.Add(new PostLike
                {
                    PostId = post.Id,
                    UserId = userName
                });
                post.Likes = post.PostLikes.Count;
                await _db.SaveChangesAsync();
                return Ok(new { likes = post.Likes, liked = true });
            }
        }

        [HttpPut("{id}/view")]
        public async Task<IActionResult> AddView(int id)
        {
            var post = await _db.Posts.FindAsync(id);
            if (post == null) return NotFound();

            post.Views += 1;
            await _db.SaveChangesAsync();
            return Ok(post);
        }

        [HttpPost("{id}/view")]
        public async Task<IActionResult> IncrementView(int id)
        {
            var userName = User.Identity?.Name;
            if (string.IsNullOrEmpty(userName))
                return Unauthorized("User not logged in");

            var alreadyViewed = await _db.PostViews
                .AnyAsync(pv => pv.PostId == id && pv.UserId == userName);

            if (!alreadyViewed)
            {
                _db.PostViews.Add(new PostView
                {
                    PostId = id,
                    UserId = userName,
                    ViewedAt = DateTime.UtcNow
                });

                var post = await _db.Posts.FindAsync(id);
                if (post != null)
                    post.Views += 1;

                await _db.SaveChangesAsync();
            }

            return Ok();
        }

    }
}
