# Leonida Scout

A web service for GTA VI players to share what they find in the game. Players post discoveries (collectibles, secrets, rare cars, hidden places) with a photo or video as proof, rate other people's posts, and keep track of their progress in each region of the map.

SD4 Service Oriented Architecture, CA2 (DkIT 2026/27).

Fan project, not connected to Rockstar Games or Take-Two Interactive.

**Live on Azure**

- Client: https://leonidascout-iker.azurewebsites.net
- API docs: https://leonidascout-api-iker.azurewebsites.net/scalar

They run on the free plan, so the first load after a while can take a minute while the app wakes up.

## Screenshots

| Map | Community feed |
| --- | --- |
| ![Map with the discoveries of each region](docs/screenshots/map.jpg) | ![Community feed](docs/screenshots/feed.jpg) |

| Discovery | Player profile |
| --- | --- |
| ![Discovery page with the photo and a small map](docs/screenshots/discovery.jpg) | ![Player profile with the wanted level and badge](docs/screenshots/profile.jpg) |

| Progress | API docs on Azure |
| --- | --- |
| ![Progress in each region](docs/screenshots/progress.jpg) | ![Scalar docs of the API](docs/screenshots/api-docs.jpg) |

## Main features

- Map data for the 6 regions of Leonida (over 800 named places), protected with an API key
- Discoveries with full CRUD, a photo and a video link
- 1 to 5 star ratings, so good posts go trending
- Progress bar per region, based on what the community has found
- Reputation and badges for each player
- Login with email and password (JWT)
- Blazor client with the map, the community feed, discovery pages with the photo, video and a small map, progress per region and player profiles

## Tech

ASP.NET Core Web API (.NET 10), Entity Framework Core with SQLite, JWT authentication, Scalar for the API docs, xUnit and Postman for testing, Blazor Web App client (interactive server) with Bootstrap and Leaflet for the map, hosted on Azure App Service with the photos in Azure Blob Storage.

## Projects

- `LeonidaScoutAPI` the web service
- `LeonidaScoutAPI.Tests` unit tests and API tests with xUnit
- `LeonidaScoutClient` the Blazor client, it only talks to the API through `Services/LeonidaApi.cs`
- `Postman` the Postman collection

## Patterns

- **Repository**: each controller uses a repository interface for the database, so the controllers have no EF code in them
- **Strategy**: the feed sorts (newest, oldest, title, top rated, trending) are classes with the same interface, picked from the `sort` value in `DiscoverySorts`
- **Adapter for the photo storage**: `IPhotoStorage` has a local version that saves to `wwwroot/uploads` and a Blob Storage version for Azure. Program.cs picks one depending on whether there is a storage connection string
- **DTOs** so the database models are never sent straight out, and one error format (`ErrorDto`) for every error

## Auth

- Players log in with email and password and get a JWT. Posting, rating, marking as done and the progress endpoints need it
- The map data (regions and places) needs a JWT or an API key in the `X-Api-Key` header. A logged in player can create keys at `POST /api/v1/api-keys`, only the hash is saved
- The client has its own API key so the map works before you log in. It is kept in user secrets on my laptop and in an app setting on Azure, never in the code
- Max 100 requests a minute for each key, or each IP if there is no key, after that it returns 429

## Use cases and acceptance criteria

These were written before starting the code.

**UC1 Register and log in**
- Registering with valid details returns 201 and a token
- Registering with an email that already exists returns 409
- Wrong password returns 401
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
- One photo (jpg, png or webp, max 5MB) and one YouTube/Streamable link

**UC5 Edit or delete my discovery**
- Only the author can edit (204), anyone else gets 403
- The author or an admin can delete it. Its photo, ratings and completions go with it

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

**UC9 Player profile**
- Anyone can see a player's username, number of posts, stars received, wanted level (0-5) and badge
- Email is never shown on the public profile

**UC10 Admin**
- An admin can delete any discovery. A normal player can't (403)

## Map data

The places on the map come from the [GTADB](https://map.gtadb.org) community map (https://github.com/rolux/gtadb.org), made by gtadb.org and contributors and licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). `LeonidaScoutAPI/SeedData/landmarks.json` is their landmarks file, unchanged.

When the API starts for the first time, `SeedData.cs` adds the 6 regions and loads the places that have a name and a position. Each place goes into the region with the closest centre point. Positions are community estimates, not official data.

## Running it

You need the .NET 10 SDK.

1. Start the API: `dotnet run --project LeonidaScoutAPI`. It creates `LeonidaScout.db`, runs the migrations and adds the regions, the places and an admin account from `appsettings.Development.json`. The docs open at http://localhost:5246/scalar
2. Log in in Scalar with the admin account, copy the token, and create an API key with `POST /api/v1/api-keys`
3. Give the key to the client:
   ```
   cd LeonidaScoutClient
   dotnet user-secrets set "Api:Key" "your key"
   ```
4. Start the client: `dotnet run --project LeonidaScoutClient` and open http://localhost:5280

## Tests

`dotnet test` runs 20 tests. The unit tests cover the reputation rules, the region finder, the video link check and the sorts. The API tests start the whole API with `WebApplicationFactory` and a new SQLite file for each run.

The Postman collection in `Postman/` has every endpoint in order, from register to clean up. Set `baseUrl` to the local or the Azure address.

## Azure

- Resource group `leonida-scout` in Sweden Central, both apps on one F1 Linux plan. North and West Europe had no free quota for my subscription
- API: `leonidascout-api-iker`, client: `leonidascout-iker` (websockets on for Blazor)
- Storage account `leonidascoutphotos` with a public `photos` container
- The JWT key, admin password, storage connection string and the client API key are app settings, not in the code
- Deploy: `dotnet publish -c Release`, zip the output and `az webapp deploy --type zip`

## Client design

Flat colours, thick borders and hard shadows. Each region has its own colour, it comes from the API so the map and the cards always match. The handwriting font on the postcards is [Yellowtail](https://fonts.google.com/specimen/Yellowtail) from Google Fonts.

The map background is the Yanis v16 community map from [GTADB](https://gtadb.org), CC BY 4.0, recoloured to fit the site.

## Demo data on the live site

The players and posts on the Azure site were added through the API to show how it looks with a community. The photos are real places in Florida that the regions are based on, from Wikimedia Commons:

- Lifeguard tower in Miami Beach, Elbert Hampton, CC0
- Boulevard Hotel neon sign, Radomianin, public domain
- Miami skyline across Biscayne Bay, Wilfredor, CC0
- Stiltsville Dawn, joiseyshowaa, CC BY-SA 2.0
- Seven Mile Bridge aerial, US Department of Transportation, public domain
- Pickle Barrel Wreck, Jstuby, CC0
- Southernmost point Key West, John Margolies, public domain
- Everglades airboat, Cacophony, CC BY 2.5
- Alligators at the Everglades Alligator Farm, Daderot, CC0
- Airboat near Everglades City, qwesy qwesy, CC BY 3.0
- Anhinga Trail Boardwalk, Everglades NPS, public domain
- Miss Key West at Key West Bight, Julian Lupyan, CC0
- Fort Pickens, Jsweida, CC BY-SA 3.0
- Pensacola Beach gulf pier, Jackmendolla, CC BY-SA 4.0
- Port St Joe, Maggie Parke, CC BY-SA 4.0
- Canal Point sugarcane from the air, Andrew Migneault, public domain
- Lake Okeechobee Scenic Trail at Pahokee, RicoRico, CC BY 4.0
- Ginnie Springs, Mistoffeles, CC BY-SA 4.0
- Falling Waters State Park, Balon Greyjoy, CC0
- Central Fire Tower in Ocala National Forest, DanTD, CC BY-SA 4.0

The video links are the official GTA VI trailers on the Rockstar Games YouTube channel, they are only linked, not copied.

## References

- SD4 lecture notes and labs: Week 7 (Comments API, Designing an API), Week 8 (Movie API, Software Patterns), Week 9 (REST Alternatives)
- ASP.NET Core Web API docs: https://learn.microsoft.com/aspnet/core/web-api/
- EF Core docs: https://learn.microsoft.com/ef/core/
- Seeding the database (Microsoft Learn, MVC tutorial part 5): https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/working-with-sql
- GTADB community map: https://github.com/rolux/gtadb.org
- Blazor docs, calling .NET from JavaScript: https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-dotnet-from-javascript
- Leaflet docs: https://leafletjs.com/reference.html
- Azure App Service zip deploy: https://learn.microsoft.com/azure/app-service/deploy-zip
- Azure Blob Storage with .NET: https://learn.microsoft.com/azure/storage/blobs/storage-quickstart-blobs-dotnet
- JWT bearer authentication: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication
- Custom authentication handler for the API keys: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
- Rate limiting: https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit
- Integration tests with WebApplicationFactory: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests
- Blazor, calling JavaScript from .NET: https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet
- Blazor file uploads: https://learn.microsoft.com/en-us/aspnet/core/blazor/file-uploads
- Blazor protected browser storage: https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/protected-browser-storage
- Leaflet tutorial for maps that aren't of the real world: https://leafletjs.com/examples/crs-simple/crs-simple.html
- YouTube embedded player: https://developers.google.com/youtube/player_parameters
