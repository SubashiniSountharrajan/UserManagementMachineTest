namespace UserManagement.Models
{
    public class PostView
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public string UserId { get; set; } 
    public DateTime ViewedAt { get; set; }
    public Post Post { get; set; }
}
}