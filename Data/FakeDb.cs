using TournamentApi.Models;

namespace TournamentApi.Data;

public static class FakeDb
{
    public static List<User> Users = new();
    public static List<Tournament> Tournaments = new();
    public static List<Bracket> Brackets = new();
}
