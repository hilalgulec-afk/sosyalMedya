namespace SosyalMedya.Models
{
    public class UserFollow
    {
        public int FollowerId { get; set; } // Takip eden
        public SosyalMedya.Models.User? Follower { get; set; }

        public int FolloweeId { get; set; } // Takip edilen
        public SosyalMedya.Models.User? Followee { get; set; }

        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    }
}