# C4 model

Architecture diagrams for the whole product, drawn with the [C4 model](https://c4model.com). The product spans three repos: this API, the [cookbook-mobile](https://github.com/bretthoes/cookbook-mobile) app, and the [sharedcookbook-site](https://github.com/bretthoes/sharedcookbook-site) static site.

Colors follow C4 convention:

| Color | Meaning |
|-------|---------|
| Dark blue | A person |
| Blue | Something we build and own |
| Gray | An external system someone else owns |

Diagrams show only what the product depends on at runtime. Build and release tooling (Expo EAS, GitHub Actions), hosting (Fly.io, GitHub Pages, AWS), app store distribution, and crash reporting (Sentry) are left out.

## Level 1: System context

SharedCookbook is one box here. Its containers (mobile app, API, database, image store, website) appear at level 2.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 320}}}%%
flowchart TB
    user("<b>App user</b><br/>[Person]<br/><br/>Creates and joins shared cookbooks, and adds, imports, and shares recipes.")

    sharedCookbook["<b>SharedCookbook</b><br/>[Software System]<br/><br/>Lets people keep cookbooks together: recipes, members, invites, and subscriptions."]

    spoonacular["<b>Spoonacular</b><br/>[Software System]<br/><br/>Recipe extraction API."]
    openAi["<b>OpenAI</b><br/>[Software System]<br/><br/>Language and vision models."]
    mailgun["<b>Mailgun</b><br/>[Software System]<br/><br/>Transactional email delivery."]
    socialSignIn["<b>Social sign-in providers</b><br/>[Software System]<br/><br/>Google, Apple, and Facebook account identity."]
    revenueCat["<b>RevenueCat</b><br/>[Software System]<br/><br/>Subscription management over App Store and Google Play billing."]

    user -- "Manages cookbooks and recipes using" --> sharedCookbook

    sharedCookbook -- "Imports recipes from web pages and short videos using" --> spoonacular
    sharedCookbook -- "Turns voice transcripts and photos into recipes, and edits recipes from a prompt, using" --> openAi
    sharedCookbook -- "Sends account emails using" --> mailgun
    mailgun -- "Sends confirmation and password reset emails to" --> user

    sharedCookbook -- "Signs users in with" --> socialSignIn

    sharedCookbook -- "Sells and checks subscriptions using" --> revenueCat
    revenueCat -- "Sends subscription changes to" --> sharedCookbook

    classDef person fill:#08427B,stroke:#073B6F,color:#fff
    classDef system fill:#1168BD,stroke:#0B4884,color:#fff
    classDef external fill:#999999,stroke:#6B6B6B,color:#fff

    class user person
    class sharedCookbook system
    class spoonacular,openAi,mailgun,socialSignIn,revenueCat external
```

### External systems

| System | Used for | Details |
|--------|----------|---------|
| Spoonacular | Recipe from a link (blogs, TikTok, Instagram, Pinterest, YouTube Shorts) | [recipe-from-url.md](../features/recipe-from-url.md) |
| OpenAI | Recipe from voice, recipe from photo, and editing a recipe from a typed prompt | [recipe-from-voice.md](../features/recipe-from-voice.md), [recipe-from-photo.md](../features/recipe-from-photo.md) |
| Mailgun | Email confirmation and password reset | [EmailSender.cs](../../src/Infrastructure/Email/EmailSender.cs) |
| Social sign-in providers (Google, Apple, Facebook) | Social sign-in. The app gets a token from the provider and the API verifies it with that provider. | [social-sign-in.md](../features/social-sign-in.md) |
| RevenueCat | Pro subscriptions. The app buys through RevenueCat, and RevenueCat sends subscription changes to the API by webhook. | [subscriptions.md](../features/subscriptions.md) |

## Level 2: Containers

The SharedCookbook box from level 1, opened up. Each blue box is something we deploy or run separately. The outside systems are the same as level 1, but each one now connects to the container that actually talks to it.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 320}}}%%
flowchart TB
    %% Without this invisible group, the Mailgun-to-user arrow pulls the user below the system.
    subgraph people [" "]
        user("<b>App user</b><br/>[Person]<br/><br/>Creates and joins shared cookbooks, and adds, imports, and shares recipes.")
    end

    subgraph boundary ["SharedCookbook [Software System]"]
        mobileApp["<b>Mobile App</b><br/>[Container: React Native, Expo]<br/><br/>iOS and Android app for cookbooks, recipes, imports, invites, and subscriptions."]
        website["<b>Website</b><br/>[Container: Static HTML]<br/><br/>sharedcookbook.com: landing, privacy, and data deletion pages, invite links, and app link verification files."]
        api["<b>API</b><br/>[Container: ASP.NET Core, .NET 11]<br/><br/>Accounts, cookbooks, recipes, members, invites, recipe imports, and subscriptions."]
        database[("<b>Database</b><br/>[Container: PostgreSQL 17]<br/><br/>Users, cookbooks, recipes, members, invites, and share links.")]
        imageStore[("<b>Image Store</b><br/>[Container: Amazon S3]<br/><br/>Recipe and cookbook images, publicly readable.")]
    end

    spoonacular["<b>Spoonacular</b><br/>[Software System]<br/><br/>Recipe extraction API."]
    openAi["<b>OpenAI</b><br/>[Software System]<br/><br/>Language and vision models."]
    mailgun["<b>Mailgun</b><br/>[Software System]<br/><br/>Transactional email delivery."]
    socialSignIn["<b>Social sign-in providers</b><br/>[Software System]<br/><br/>Google, Apple, and Facebook account identity."]
    revenueCat["<b>RevenueCat</b><br/>[Software System]<br/><br/>Subscription management over App Store and Google Play billing."]

    user -- "Manages cookbooks and recipes using" --> mobileApp
    user -- "Opens invite links and reads the privacy policy on<br/>[HTTPS]" --> website
    user -- "Confirms email address by opening the emailed link to<br/>[HTTPS]" --> api
    website -- "Hands invite links to<br/>[Deep link]" --> mobileApp

    mobileApp -- "Reads and writes cookbooks, recipes, and members using<br/>[HTTPS, JSON]" --> api
    mobileApp -- "Loads images from<br/>[HTTPS]" --> imageStore
    mobileApp -- "Gets sign-in tokens from<br/>[Native SDKs]" --> socialSignIn
    mobileApp -- "Buys and checks subscriptions using<br/>[RevenueCat SDK]" --> revenueCat
    revenueCat -- "Sends subscription changes to<br/>[HTTPS webhook]" --> api

    api -- "Reads from and writes to<br/>[EF Core]" --> database
    api -- "Uploads resized images to<br/>[AWS SDK]" --> imageStore
    api -- "Verifies sign-in tokens with<br/>[HTTPS]" --> socialSignIn
    api -- "Imports recipes from links using<br/>[HTTPS, JSON]" --> spoonacular
    api -- "Turns voice and photos into recipes, and edits recipes, using<br/>[HTTPS, JSON]" --> openAi
    api -- "Sends account emails using<br/>[HTTPS]" --> mailgun
    mailgun -- "Sends confirmation and password reset emails to<br/>[Email]" --> user

    classDef person fill:#08427B,stroke:#073B6F,color:#fff
    classDef container fill:#438DD5,stroke:#2E6295,color:#fff
    classDef external fill:#999999,stroke:#6B6B6B,color:#fff

    class user person
    class mobileApp,website,api,database,imageStore container
    class spoonacular,openAi,mailgun,socialSignIn,revenueCat external
    style boundary fill:none,stroke:#444,stroke-dasharray:5 5
    style people fill:none,stroke:none
```

### Relationships that are easy to miss

- **Not everything goes through the API.** The app talks to the sign-in providers and RevenueCat directly, and loads images straight from S3. Only the API talks to Spoonacular, OpenAI, Mailgun, and the database.
- **Sign-in touches the provider twice.** The app gets a token from Google, Apple, or Facebook, then the API checks that token with the same provider before issuing its own bearer token. See [social-sign-in.md](../features/social-sign-in.md).
- **Subscriptions reach the API only by webhook.** The app buys through RevenueCat, and RevenueCat tells the API about the change. The API never calls RevenueCat. See [subscriptions.md](../features/subscriptions.md).
- **The user hits the API directly once.** The email confirmation link opens `/api/Users/confirmEmail` in the browser. Password reset sends a code the user types into the app instead.
- **Invite links go to the website first.** If the app is installed, iOS and Android open it straight from the link, after checking the app link files the website hosts. If not, the `/invite` page forwards to the app's `cookbookmobile://` link.

## Level 3: API components

The API container from level 2, opened up. Components are grouped by what they do, not by project: entry points and the mediator live in `Web` and `Application/Common`, use cases in `Application/<Feature>`, and the adapters that reach outside the process in `Infrastructure`.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 320}}}%%
flowchart TB
    %% Without this invisible group, arrows that point back up pull the callers below the API.
    subgraph callers [" "]
        user("<b>App user</b><br/>[Person]<br/><br/>Creates and joins shared cookbooks, and adds, imports, and shares recipes.")
        mobileApp["<b>Mobile App</b><br/>[Container: React Native, Expo]<br/><br/>iOS and Android app."]
        revenueCat["<b>RevenueCat</b><br/>[Software System]<br/><br/>Subscription management."]
    end

    subgraph api ["API [Container: ASP.NET Core, .NET 11]"]
        rateLimiter["<b>Rate Limiter</b><br/>[Component: ASP.NET Core middleware]<br/><br/>Global request limit, plus daily limits on recipe imports (free and Pro), image uploads, and account emails."]
        endpoints["<b>Endpoints</b><br/>[Component: ASP.NET Core minimal APIs]<br/><br/>Cookbooks, recipes, images, members, invites, share links, notifications, users, subscriptions, and the RevenueCat webhook."]
        identityEndpoints["<b>Identity Endpoints</b><br/>[Component: ASP.NET Core Identity]<br/><br/>Register, log in, refresh tokens, confirm email, and reset password."]
        mediator["<b>Mediator</b><br/>[Component: In-house mediator]<br/><br/>Runs each command and query through authorization, validation, logging, performance, and exception handling, and publishes domain events to their handlers."]

        subgraph useCases ["Use cases"]
            cookbooksRecipes["<b>Cookbooks and Recipes</b><br/>[Component: Application layer]<br/><br/>Cookbook and recipe reads and writes, and image uploads."]
            membersInvites["<b>Members and Invites</b><br/>[Component: Application layer]<br/><br/>Memberships, email invites, and share links with hashed tokens."]
            recipeDrafting["<b>Recipe Drafting</b><br/>[Component: Application layer]<br/><br/>Drafts recipes from a link, photo, or voice transcript, and edits them from a prompt."]
            notifications["<b>Notifications</b><br/>[Component: Application layer]<br/><br/>Activity feed: writes entries for cookbook members, and reads and marks the feed."]
            usersSubscriptions["<b>Users and Subscriptions</b><br/>[Component: Application layer]<br/><br/>Display name, account deletion, social sign-in, and subscription tier changes."]
        end

        accounts["<b>Accounts and Sign-in</b><br/>[Component: ASP.NET Core Identity]<br/><br/>Users and roles, Google, Apple, and Facebook token checks, account linking, and the subscription tier claim."]
        importClients["<b>Recipe Import Clients</b><br/>[Component: HttpClient, OpenAI SDK]<br/><br/>Spoonacular extract client, and OpenAI parsers for voice, photo, and prompt edits."]
        imageUploader["<b>Image Uploader</b><br/>[Component: ImageSharp, AWS SDK]<br/><br/>Resizes images and uploads them to S3."]
        emailSender["<b>Email Sender</b><br/>[Component: HttpClient]<br/><br/>Sends email through the Mailgun API."]
        dataAccess["<b>Data Access</b><br/>[Component: EF Core, Npgsql]<br/><br/>ApplicationDbContext, audit and domain event interceptors, and stored login-token keys."]
    end

    database[("<b>Database</b><br/>[Container: PostgreSQL 17]")]
    imageStore[("<b>Image Store</b><br/>[Container: Amazon S3]")]
    socialSignIn["<b>Social sign-in providers</b><br/>[Software System]"]
    spoonacular["<b>Spoonacular</b><br/>[Software System]"]
    openAi["<b>OpenAI</b><br/>[Software System]"]
    mailgun["<b>Mailgun</b><br/>[Software System]"]

    user -- "Confirms email address with<br/>[HTTPS]" --> rateLimiter
    mobileApp -- "Makes API calls to<br/>[HTTPS, JSON]" --> rateLimiter
    revenueCat -- "Sends subscription changes to<br/>[Webhook]" --> rateLimiter

    rateLimiter -- "Passes allowed requests to" --> endpoints
    rateLimiter -- "Passes allowed requests to" --> identityEndpoints

    endpoints -- "Sends commands and queries to" --> mediator
    identityEndpoints -- "Manages accounts and tokens with" --> accounts
    identityEndpoints -- "Sends confirmation and reset emails with" --> emailSender

    mediator -- "Dispatches commands, queries, and domain events to" --> useCases
    mediator -- "Checks roles with" --> accounts

    cookbooksRecipes -- "Uploads images with" --> imageUploader
    cookbooksRecipes -- "Records activity with" --> notifications
    membersInvites -- "Records activity with" --> notifications
    recipeDrafting -- "Parses and edits recipes with" --> importClients
    cookbooksRecipes -- "Reads and writes through" --> dataAccess
    membersInvites -- "Reads and writes through" --> dataAccess
    notifications -- "Reads and writes through" --> dataAccess
    usersSubscriptions -- "Reads and writes through" --> dataAccess
    cookbooksRecipes -- "Looks up users with" --> accounts
    membersInvites -- "Looks up users with" --> accounts
    notifications -- "Looks up users with" --> accounts
    usersSubscriptions -- "Signs users in and changes tiers with" --> accounts

    importClients -- "Re-hosts imported images with" --> imageUploader
    accounts -- "Stores users through" --> dataAccess
    dataAccess -- "Publishes domain events through" --> mediator

    dataAccess -- "Reads from and writes to<br/>[Npgsql]" --> database
    imageUploader -- "Uploads images to<br/>[AWS SDK]" --> imageStore
    accounts -- "Verifies sign-in tokens with<br/>[HTTPS]" --> socialSignIn
    importClients -- "Extracts recipes using<br/>[HTTPS, JSON]" --> spoonacular
    importClients -- "Parses and edits recipes using<br/>[HTTPS, JSON]" --> openAi
    emailSender -- "Sends email using<br/>[HTTPS]" --> mailgun

    classDef person fill:#08427B,stroke:#073B6F,color:#fff
    classDef container fill:#438DD5,stroke:#2E6295,color:#fff
    classDef component fill:#85BBF0,stroke:#5D82A8,color:#000
    classDef external fill:#999999,stroke:#6B6B6B,color:#fff

    class user person
    class mobileApp,database,imageStore container
    class rateLimiter,endpoints,identityEndpoints,mediator,cookbooksRecipes,membersInvites,recipeDrafting,notifications,usersSubscriptions,accounts,importClients,imageUploader,emailSender,dataAccess component
    class revenueCat,socialSignIn,spoonacular,openAi,mailgun external
    style callers fill:none,stroke:none
    style api fill:none,stroke:#444,stroke-dasharray:5 5
    style useCases fill:none,stroke:#888,stroke-dasharray:2 2
```

### Relationships that are easy to miss

- **Every request passes the rate limiter first.** It is middleware in front of all endpoints. The daily recipe import limit depends on the `subscription_tier` claim in the login token, which Accounts and Sign-in sets from the tier the RevenueCat webhook stored. See [rate-limiting.md](../infrastructure/rate-limiting.md) and [subscriptions.md](../features/subscriptions.md).
- **Identity endpoints skip the mediator.** ASP.NET Core Identity's built-in endpoints (`MapIdentityApi`) go straight to Identity and the email sender. Social sign-in (`/login-external`) is an ordinary endpoint and does go through the mediator.
- **Saving can trigger more work.** Data access publishes domain events through the mediator while saving. Handlers in Cookbooks and Recipes and in Members and Invites then write activity feed entries through Notifications, and accepting a share link adds the membership in the same save. See [mediator-and-pipeline.md](./mediator-and-pipeline.md).
- **Only adapters touch outside systems.** Use cases depend on interfaces (`IApplicationDbContext`, `IIdentityService`, `IImageUploader`, `IRecipeUrlParser`, and the `IAi*` parsers), and the adapters in `Infrastructure` implement them.
- **Recipe Drafting is stateless.** It returns an unsaved draft and never touches the database or accounts. The recipe is saved later, through Cookbooks and Recipes, when the user confirms it.
- **The image uploader has two callers.** Direct uploads come from Cookbooks and Recipes, and the Spoonacular client re-hosts the image from an imported recipe.
