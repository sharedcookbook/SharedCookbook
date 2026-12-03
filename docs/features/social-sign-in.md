# Social sign-in

Users sign in with **Google**, **Apple**, or **Facebook** from the mobile app. Each provider returns a token to the client; the API validates that token, finds or creates a local user, and issues an **ASP.NET Core Identity bearer** session (same scheme as password login).

There is no separate “OAuth redirect” flow in this API. The app obtains a provider token natively and posts it to one login endpoint, naming the provider in the body.

## Flow

1. Mobile SDK completes provider sign-in and yields an ID token (Google/Apple) or access token (Facebook).
2. Client calls `POST /api/users/login-external` with `{ "provider": "Google" | "Apple" | "Facebook", "token": "..." }`. The provider is `ExternalLoginProvider`. A value outside that enum, or a blank token, is a validation error.
3. Command handler ([ExternalLogin](../../src/Application/Users/Commands/ExternalLogin/ExternalLogin.cs)) calls the [IExternalLoginProvider](../../src/Application/Users/Commands/ExternalLogin/IExternalLoginProvider.cs) for that provider.
4. Service validates the token with the provider, then [ExternalAccountLinker](../../src/Infrastructure/Identity/ExternalAccountLinker.cs) **finds or creates** the user:
   - Existing external login -> return user id
   - Existing email, new provider -> link login only if the provider verified the email (Google `email_verified`, Apple `email_verified`, or a Facebook email returned by Graph). If the existing account was never confirmed, its password is removed and the email is marked confirmed, because whoever set that password never proved they own the address.
   - New user -> create a confirmed account with no password only when the provider verified the email. An unverified provider does not create an account. A password can be added later through forgot password.
5. [SignInPrincipalFactory](../../src/Infrastructure/Identity/SignInPrincipalFactory.cs) builds claims; endpoint returns `Results.SignIn` with `IdentityConstants.BearerScheme`.

Endpoints are in [Users.cs](../../src/Web/Endpoints/Users.cs). Standard Identity registration/password routes also exist via `MapIdentityApi<ApplicationUser>()`.

## Account resolution

The chart starts once the provider class ([GoogleExternalLogin](../../src/Infrastructure/Identity/GoogleExternalLogin.cs), [AppleExternalLogin](../../src/Infrastructure/Identity/AppleExternalLogin.cs), or [FacebookExternalLogin](../../src/Infrastructure/Identity/FacebookExternalLogin.cs)) has accepted the token. Google’s ID token passed `GoogleJsonWebSignature.ValidateAsync` with this server’s ClientId. Apple’s identity token passed signature, issuer, and bundle-id checks against Apple’s OIDC keys. Facebook’s access token passed `debug_token` (`is_valid` and this app’s id). A missing token, a bad signature, or the wrong app stops before the chart. Google, Facebook, and Apple-with-email then call [FindOrCreateUserAsync](../../src/Infrastructure/Identity/ExternalAccountLinker.cs). Apple with no email returns the user already stored for that `sub`, or it fails. Google and Apple pass `email_verified` from the token. Facebook’s Graph response has no such claim; a returned email is treated as verified (`isEmailVerified: true`). An unverified provider cannot create an account.

```mermaid
flowchart TD
    start([Provider accepted the token]) --> provider{Provider}

    provider -->|Google| googleEmail{Email claim in the ID token?}
    googleEmail -->|no| failNoEmail([Fail, no email])
    googleEmail -->|yes| byLogin

    provider -->|Facebook| facebookEmail{Email from Graph /me?}
    facebookEmail -->|no| failNoEmail
    facebookEmail -->|yes| facebookId{User id from Graph /me?}
    facebookId -->|no| failNoId([Fail, no user id])
    facebookId -->|yes| byLogin

    provider -->|Apple| appleSub{sub claim in the identity token?}
    appleSub -->|no| failNoSub([Fail, no subject])
    appleSub -->|yes| appleEmail{Email claim in the identity token?}
    appleEmail -->|no| appleLogin{"FindByLogin Apple, sub"}
    appleLogin -->|found| userId([Return user id])
    appleLogin -->|missing| failNoEmail
    appleEmail -->|yes| byLogin

    subgraph linker [FindOrCreateUserAsync]
        byLogin{"FindByLogin provider, subject"}
        byLogin -->|found| userId
        byLogin -->|missing| byEmail{FindByEmail}
        byEmail -->|missing| verifiedNew{Provider verified the email?}
        verifiedNew -->|no| failUnverified([Fail, email not verified])
        verifiedNew -->|yes| create["Create user, email confirmed, no password"]
        create --> created{Create succeeded?}
        created -->|no| fail([Fail])
        created -->|yes| addNew[AddLogin]
        addNew --> newLinked{AddLogin succeeded?}
        newLinked -->|yes| userId
        newLinked -->|no| rollback[Delete the new user]
        rollback --> fail

        byEmail -->|found| verified{Provider verified the email?}
        verified -->|no| failUnverified([Fail, email not verified])
        verified -->|yes| confirmed{EmailConfirmed?}
        confirmed -->|yes| addExisting[AddLogin]
        confirmed -->|no| claim["Remove password if set, mark email confirmed"]
        claim --> claimed{Claim succeeded?}
        claimed -->|no| fail
        claimed -->|yes| addExisting
        addExisting --> existingLinked{AddLogin succeeded?}
        existingLinked -->|yes| userId
        existingLinked -->|no| fail
    end
```

Google is the Gmail / Google sign-in path. It joins the shared lookup once the ID token contains an email. An existing login for that provider and subject returns immediately, so a later sign-in still resolves when the token omits the email. Linking onto an address that already has an account requires a verified email, including a Facebook address returned by Graph. When the local account is still unconfirmed, the verified provider login removes its password and marks the email confirmed before `AddLogin`. A new address becomes a confirmed account with no password only when that verification flag is set. If `AddLogin` fails after that create, the new user is deleted.

## Provider validation (where complexity lives)

Each provider validates its own token:

| Provider | Validation approach |
|----------|---------------------|
| Google | `GoogleJsonWebSignature.ValidateAsync` - audience must match configured ClientId |
| Apple | JWT validated against Apple’s OIDC metadata (`appleid.apple.com`); audience is app bundle id |
| Facebook | `debug_token` to verify app + token, then Graph API `/me` for id and email |

Google and Facebook require an email. Apple includes email only on the first authorization; later sign-ins are matched by the Apple subject (`sub`) on the existing external login. A brand-new Apple user with no email in the token cannot be created.

## Configuration

Per-provider options under `Authentication` in config (see [appsettings.Development.json](../../src/Web/appsettings.Development.json) for shape):

- `Authentication:Google:ClientId`
- `Authentication:Apple:BundleId`
- `Authentication:Facebook:AppId` / `AppSecret`

Production values are Fly secrets (`Authentication__Google__ClientId`, etc.) - [fly.md](../deploy/fly.md#secrets).

**The ClientId / bundle id on the server must match what the mobile app uses** when requesting tokens. Mismatch is the most common “invalid token” failure in dev.

## Where to look in code

| Area | Path |
|------|------|
| Endpoints | [src/Web/Endpoints/Users.cs](../../src/Web/Endpoints/Users.cs) |
| Commands | [ExternalLogin.cs](../../src/Application/Users/Commands/ExternalLogin/ExternalLogin.cs) |
| Token validation | [GoogleExternalLogin.cs](../../src/Infrastructure/Identity/GoogleExternalLogin.cs), [AppleExternalLogin.cs](../../src/Infrastructure/Identity/AppleExternalLogin.cs), [FacebookExternalLogin.cs](../../src/Infrastructure/Identity/FacebookExternalLogin.cs) |
| User provisioning | [ExternalAccountLinker.cs](../../src/Infrastructure/Identity/ExternalAccountLinker.cs) |
| Options types | [GoogleAuthOptions](../../src/Infrastructure/Identity/GoogleAuthOptions.cs), [AppleAuthOptions](../../src/Infrastructure/Identity/AppleAuthOptions.cs), [FacebookAuthOptions](../../src/Infrastructure/Identity/FacebookAuthOptions.cs) |
