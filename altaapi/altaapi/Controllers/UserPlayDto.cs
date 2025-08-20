namespace altaapi.Controllers
{
    public class UserPlayDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string GameName { get; set; } = string.Empty;
        public int Score { get; set; }
        public DateTime PlayDate { get; set; }
    }

}
