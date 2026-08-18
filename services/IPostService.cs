using SosyalMedya.Models;

namespace SosyalMedya.Services
{
    public interface IPostService
    {
        Task<List<Post>> GetFeedAsync();
        Task<Post> CreatePostAsync(Post post);
    }
}