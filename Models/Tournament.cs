namespace TournamentApi.Models;

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime StartDate { get; set; } = DateTime.Now;
    public string Status { get; set; } = "CREATED";
    public List<User> Participants { get; set; } = new();
}
