namespace ChessApi.Models
{
    public class Tournaments
    {
        public int? Id { get; set; }
        public string? Title { get; set; }
        public string? Date { get; set; }
        public string? Time { get; set; }
        public string? Place { get; set; }
        public double? CountParticipants { get; set; }
    }
}
