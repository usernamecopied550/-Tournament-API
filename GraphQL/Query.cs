using TournamentApi.Data;
using TournamentApi.Models;
using System.Linq;

namespace TournamentApi.GraphQL;

public class Query
{
    public List<Match> GetMatchesForRound(int bracketId, int round)
    {
        var bracket = FakeDb.Brackets.First(b => b.Id == bracketId);
        return bracket.Matches
            .Where(m => m.Round == round)
            .ToList();
    }
}
