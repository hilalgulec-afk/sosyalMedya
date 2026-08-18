namespace SosyalMedya.Models
{
    public class UserFollow
    {
        public int FollowerId { get; set; } // Takip eden
        public User? Follower { get; set; }

        public int FolloweeId { get; set; } // Takip edilen
        public User? Followee { get; set; }

        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    }
}