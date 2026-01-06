namespace TournamentApi.Models;

public class Match
{
    public int Id { get; set; }
    public User Player1 { get; set; }
    public User Player2 { get; set; }
    public User? Winner { get; set; }
    public int Round { get; set; }
}
