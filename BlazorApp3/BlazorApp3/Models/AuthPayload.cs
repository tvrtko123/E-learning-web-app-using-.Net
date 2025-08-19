namespace BlazorApp3.Models
{
    public class AuthPayload
    {
        public string UserId { get; set; } = "";
        public bool IsAdmin { get; set; }
        public bool IsTeacher { get; set; }
    }

}
