using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;



using TournamentApi.Data;
using TournamentApi.Models;

namespace TournamentApi.GraphQL;

public class Mutation
{
    public User Register(
        string firstName,
        string lastName,
        string email,
        string password)
    {
        var user = new User
        {
            Id = FakeDb.Users.Count + 1,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Password = password
        };

        FakeDb.Users.Add(user);
        return user;
    }

    public Tournament CreateTournament(string name)
    {
        var tournament = new Tournament
        {
            Id = FakeDb.Tournaments.Count + 1,
            Name = name
        };

        FakeDb.Tournaments.Add(tournament);
        return tournament;
    }

    public Tournament AddParticipant(int tournamentId, int userId)
    {
        var tournament = FakeDb.Tournaments.First(t => t.Id == tournamentId);
        var user = FakeDb.Users.First(u => u.Id == userId);

        tournament.Participants.Add(user);
        return tournament;
    }

  
    public string Login(string email, string password, IConfiguration configuration)
    {
        var user = FakeDb.Users
            .FirstOrDefault(u => u.Email == email && u.Password == password);

        if (user == null)
            return "INVALID_CREDENTIALS";

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public Tournament StartTournament(int tournamentId)
    {
        var tournament = FakeDb.Tournaments.First(t => t.Id == tournamentId);
        tournament.Status = "STARTED";
        return tournament;
    }

    public Tournament FinishTournament(int tournamentId)
    {
        var tournament = FakeDb.Tournaments.First(t => t.Id == tournamentId);
        tournament.Status = "FINISHED";
        return tournament;
    }
    public Bracket GenerateBracket(int tournamentId)
    {
        var tournament = FakeDb.Tournaments.First(t => t.Id == tournamentId);

        var bracket = new Bracket
        {
            Id = FakeDb.Brackets.Count + 1
        };

        int round = 1;

      
        for (int i = 0; i < tournament.Participants.Count; i += 2)
        {
            if (i + 1 >= tournament.Participants.Count)
                break;

            bracket.Matches.Add(new Match
            {
                Id = bracket.Matches.Count + 1,
                Player1 = tournament.Participants[i],
                Player2 = tournament.Participants[i + 1],
                Round = round
            });
        }

        FakeDb.Brackets.Add(bracket);
        return bracket;
    }
    public List<Match> GetMatchesForRound(int bracketId, int round)
    {
        var bracket = FakeDb.Brackets.First(b => b.Id == bracketId);
        return bracket.Matches.Where(m => m.Round == round).ToList();
    }
    public List<Match> GetMyMatches(string email)
    {
        return FakeDb.Brackets
            .SelectMany(b => b.Matches)
            .Where(m =>
                (m.Player1 != null && m.Player1.Email == email) ||
                (m.Player2 != null && m.Player2.Email == email)
            )
            .ToList();
    }

}
