# Login endpoints the app expects

| Endpoint | What it does |
|---|---|
| `GET /auth/login?challenge=…` | Stores the challenge with a random `state`, redirects to Discord (`identify` scope) |
| `GET /auth/callback` | Checks `state`, swaps Discord's code for a token, fetches the user, redirects to `hasmauiclient://auth?code=…` |
| `POST /auth/exchange` `{ code, verifier }` | Checks base64url(SHA-256(verifier)) matches the challenge, returns `{ token, username }` |

- The one-time `code` expires quickly and works once.
- The Discord client secret and Discord token stay on the server.
- Register the `https://…/auth/callback` URL in the Discord Developer Portal.
