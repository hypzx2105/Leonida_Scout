# Leonida Scout

A web service for GTA VI players to share what they find in the game. Players post discoveries (collectibles, secrets, rare cars, hidden places) with a photo or video as proof, rate other people's posts, and keep track of their progress in each region of the map.

SD4 Service Oriented Architecture, CA2 (DkIT 2026/27).

Fan project, not connected to Rockstar Games or Take-Two Interactive.

## Main features

- Map data for the 6 regions of Leonida (over 800 named places), protected with an API key
- Discoveries with full CRUD, photos and a video link
- 1 to 5 star ratings, so good posts go trending
- Progress bar per region, based on what the community has found
- Reputation and badges for each player
- Alerts when someone posts in a region you follow
- Login with email/password or Google

## Tech

ASP.NET Core Web API (.NET 10), Entity Framework Core with SQLite, JWT authentication, Scalar for the API docs, xUnit and Postman for testing, Blazor WebAssembly client, hosted on Azure.

## Use cases and acceptance criteria

These were written before starting the code.

**UC1 Register and log in**
- Registering with valid details returns 201 and a token
- Registering with an email that already exists returns 409
- Wrong password returns 401
- Google login creates the account the first time and reuses it after that
- Passwords are stored hashed, never in plain text

**UC2 API keys**
- A logged in player can create an API key. The full key is only shown once
- The list of keys only shows the name and the first few characters
- A revoked key stops working (401)

**UC3 Get the map data**
- With a valid API key or token, GET regions returns the 6 regions
- Without a key or token it returns 401
- Places can be filtered by category and use limit/offset paging
- More than 100 requests a minute returns 429

**UC4 Post a discovery**
- A logged in player can post a discovery with a title, description, type and map position (201)
- The region is worked out from the position
- Missing title or a position outside the map returns 400 with the fields that failed
- Up to 5 photos (jpg, png, webp, max 5MB each) and one YouTube/Streamable link

**UC5 Edit or delete my discovery**
- Only the author can edit (204), anyone else gets 403
- The author or an admin can delete it. Its photos, ratings and completions go with it

**UC6 Rate a discovery**
- A player can give 1 to 5 stars. Sending it again replaces the old rating, it doesn't add a new one
- You can't rate your own post
- A post shows as verified with 3 or more ratings and an average of 4 or more

**UC7 Progress**
- A player can mark a discovery as done, and undo it
- Progress per region = discoveries done / all discoveries in that region
- When someone posts a new discovery in a region, everyone's total for that region goes up
- A player can see the list of discoveries they haven't done yet in a region

**UC8 Community feed**
- Anyone can see the feed, filtered by region, type or author
- Sort by newest, top rated or trending
- Paged with limit (max 50) and offset

**UC9 Follow a region**
- A player can follow or unfollow a region
- They get a notification when someone else posts in a region they follow, and only those regions
- Notifications can be marked as read

**UC10 Player profile**
- Anyone can see a player's username, number of posts, stars received, wanted level (0-5) and badge
- Email is never shown on the public profile

**UC11 Admin**
- An admin can delete any discovery. A normal player can't (403)

## Map data

The places on the map come from the [GTADB](https://map.gtadb.org) community map (https://github.com/rolux/gtadb.org), made by gtadb.org and contributors and licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). `LeonidaScoutAPI/SeedData/landmarks.json` is their landmarks file, unchanged.

When the API starts for the first time, `SeedData.cs` adds the 6 regions and loads the places that have a name and a position. Each place goes into the region with the closest centre point. Positions are community estimates, not official data.

## Running it

To do.

## References

- SD4 lecture notes and labs: Week 7 (Comments API, Designing an API), Week 8 (Movie API, Software Patterns), Week 9 (REST Alternatives)
- ASP.NET Core Web API docs: https://learn.microsoft.com/aspnet/core/web-api/
- EF Core docs: https://learn.microsoft.com/ef/core/
- Seeding the database (Microsoft Learn, MVC tutorial part 5): https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/working-with-sql
- GTADB community map: https://github.com/rolux/gtadb.org
