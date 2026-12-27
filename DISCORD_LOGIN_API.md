# HaS_MauiClient: Discord login API

What the server must provide for the app to log in. The app never sees the Discord client secret, Discord token or Discord user data beyond the username.

## Setup
- Discord Developer Portal → OAuth2 → Redirects: add `https://<server>/auth/callback` (must match exactly).
- Keep `DISCORD_CLIENT_ID` and `DISCORD_CLIENT_SECRET` in server config, never in git or the app.
- HTTPS only. Give the app team the base URL.

## Flow
1. App opens `/auth/login?challenge=…` in a browser.
2. Server redirects to Discord; user approves.
3. Discord calls `/auth/callback`.
4. Server redirects to `hasmauiclient://auth?code=…`.
5. App posts that code and its verifier to `/auth/exchange`.

## GET /auth/login?challenge={challenge}
`challenge` is base64url(SHA-256(verifier)), without padding.
- Reject if `challenge` is missing.
- Generate a random `state`; store `state → challenge` for up to 10 minutes.
- Also set `state` in a Secure, HttpOnly, SameSite=Lax cookie.
- 302 to:
  `https://discord.com/oauth2/authorize?response_type=code&client_id={ID}&scope=identify&state={state}&redirect_uri={URL-encoded callback}`

## GET /auth/callback?code={discordCode}&state={state}
- `state` must exist, match the cookie and be unused. Delete it after use.
- `POST https://discord.com/api/oauth2/token`, form-encoded: `client_id`, `client_secret`, `grant_type=authorization_code`, `code`, `redirect_uri`.
- `GET https://discord.com/api/users/@me` with `Authorization: Bearer {access_token}`.
- Create or update the user, keyed on Discord `id` (usernames can change).
- Create a random one-time code (32 bytes), valid for about 60 seconds, stored with the user ID and challenge.
- 302 to `hasmauiclient://auth?code={oneTimeCode}`.
- If the user declines or anything fails: 302 to `hasmauiclient://auth?error=login_failed`.

## POST /auth/exchange
Request (JSON):

    { "code": "…", "verifier": "…" }

- Code must exist, be unexpired and unused. Invalidate it on first attempt.
- base64url(SHA-256(verifier)) must equal the stored challenge.

Success `200`:

    { "token": "…", "username": "…" }

`token` is the server's own session token (for example a JWT) with an expiry, **not** the Discord token.
Failure: `401`.

## General
- Rate limit all three endpoints.
- Do not log codes, tokens, verifiers or the client secret.
- Responses should arrive within 10 seconds (the app times out).

## To agree next (the app does not do these yet)
- Token lifetime and what happens on expiry.
- Protected requests: `Authorization: Bearer {token}`, `401` when invalid.
- SignalR: hub URL, and auth with the same token through `AccessTokenProvider`.
- Server-side logout or token revocation.
