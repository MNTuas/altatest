namespace altaapi.Controllers
{
    public class UserPlaySummaryDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int TotalScore { get; set; }
    }
}
