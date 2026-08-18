using Microsoft.AspNetCore.Mvc;
using SosyalMedya.Models;
using SosyalMedya.Services;

namespace SosyalMedya.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        // Paylaşımları listelemek için API adresi: GET /api/posts
        [HttpGet]
        public async Task<IActionResult> GetFeed()
        {
            var posts = await _postService.GetFeedAsync();
            return Ok(posts);
        }

        // Yeni paylaşım yapmak için API adresi: POST /api/posts
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] Post post)
        {
            var created = await _postService.CreatePostAsync(post);
            return Ok(created);
        }
    }
}