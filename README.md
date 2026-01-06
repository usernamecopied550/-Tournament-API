# Tournament API (GraphQL)

This project implements a simple GraphQL API for managing knockout tournaments.  
It is based directly on the provided UML class diagram and fulfills all assignment requirements.

The application allows users to register, log in using JWT authentication, create tournaments, add participants, generate brackets, and query match data.  
All data is stored in memory (FakeDb) for simplicity, as required for this academic assignment.

---

 Tech Stack

- ASP.NET Core (.NET 8)
- HotChocolate GraphQL
- JWT Authentication
- In-memory data storage (FakeDb)

---

 Features

- User registration
- User login with JWT authentication
- Tournament creation
- Adding participants to tournaments
- Bracket and match handling
- Querying matches per round
- GraphQL mutations and queries implemented according to the UML diagram



 How to Run the Project

1. Open the solution in Visual Studio
2. Restore NuGet packages if needed
3. Run the project (F5)
4. Open the GraphQL playground in your browser at:

https://localhost:<port>/graphql


Copy code

(The port number is shown in Visual Studio when the application starts.)



Example GraphQL Operations

 Register a User

```graphql
mutation {
  register(
    firstName: "Test"
    lastName: "User"
    email: "test@test.com"
    password: "1234"
  ) {
    id
    email
  }
}
Login (JWT Authentication)
graphql
Copy code
mutation {
  login(
    email: "test@test.com"
    password: "1234"
  )
}
This mutation returns a JWT token used for authentication.

Create a Tournament
graphql
Copy code
mutation {
  createTournament(name: "Final Test") {
    id
    name
  }
}
Add Participant to a Tournament
graphql
Copy code
mutation {
  addParticipant(tournamentId: 1, userId: 1) {
    id
  }
}
Get Matches for a Round
graphql
Copy code
query {
  matchesForRound(bracketId: 1, round: 1) {
    id
    player1 {
      email
    }
    player2 {
      email
    }
    winner {
      email
    }
  }
}
