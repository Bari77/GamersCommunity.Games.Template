# GamersCommunity.Games.Template

Canonical **generic game scaffold** for GamersCommunity (Items demo only — no Blizzard / game-specific APIs).

Cloned and renamed by `@gamerscommunity-dev/gc-create-game` (`npx @gamerscommunity-dev/gc-create-game YourGame`). Do not use this repo as a live game; treat it as the upstream template.

Identity baked into this tree: Pascal `Template`, id/kebab/camel `template`, queue `template_queue`, compose `gc-template-dev`, ports front `4202` / gateway `8082`, CSS prefix `tpl`.

## Layout

- `Template.Front` — Angular micro-frontend (MSW mocks + Module Federation)
- `Template.Consumer` — .NET RabbitMQ consumer
- `Template.Database` — EF / SQL
- `Template.Tests` — tests
- `compose.yml` — game-full stack (Rabbit + SQL + consumer + DevGateway)
- `contracts/` — federation + OpenAPI

## Platform identity (mandatory in every game)

Platform broadcasts user identity changes on the shared fanout exchange `platform_events`. Each game
binds **its own** queue to it — `platform_events_<microserviceId>` — and mirrors the payload into its
local `PlatformUserSnapshot` table. Queries then join that table instead of calling Platform.

Two rules:

- A queue delivers each message to a single consumer, so games must never share one — hence the
  per-game queue name. The publisher stays unaware of them, adding a game requires no Platform change.
- Replicate display data only (nickname, discriminator, avatar). Roles, bans and mutes stay at their
  source of truth and must never be read from the snapshot.

When renaming the template, set `MicroserviceId` in `Template.Consumer/Integration/PlatformEventsSubscriber.cs`
to the game id declared in the gateway routing.

## GitHub Packages auth (once)

```powershell
dotnet nuget update source github -u YOUR_USER -p ghp_xxx --store-password-in-clear-text
$env:NODE_AUTH_TOKEN = "ghp_xxx"
echo ghp_xxx | docker login ghcr.io -u YOUR_USER --password-stdin
```

## Front (UI-only / mocks)

```bash
cd Template.Front
npm install
npm start
```

## Customisable widget layout

`@gamerscommunity-dev/gc-widgets` ships the page rail, the gridster grid, the catalog picker and the settings
form. The demo lives at `/template/sheet` and covers the three ways to plug a widget in: one
rendered by a `gcWidget` template that reads the game API (`items`), one whose whole content comes
from the generated settings form (`notes`), and one the package draws by itself (`gc-links`).

Registry files live under `Template.Front/src/app/features/players/workspace/`; the default layout
is `Template.Front/config/player/workspace.default.json`. A game swaps them for its own scopes
(`guild`, `team`, …) and persists the workspace — WoW keeps it as JSON in `Player.LayoutJson`
and reloads it with `parseWorkspace`. The demo only holds it in memory, so a refresh resets the layout.

Validate or edit defaults with `@gamerscommunity-dev/gc-workspace-editor` (`npm run workspace:validate`, `workspace:edit`).

Widgets ship raw `.ts`, so the package must stay in the `skip` list of `federation.config.mjs` and in
the `include` of `tsconfig.app.json` to go through the Angular compiler.

## Game-full

```powershell
$env:GITHUB_TOKEN = "ghp_xxx"
.\scripts\up.ps1
cd Template.Front
npm run start:api
```

- DevGateway: http://localhost:8082
- Front: http://localhost:4202
- SQL: `127.0.0.1,14333` / sa / Your_password123 (Trust server certificate)

### Gateway stance

A game registers itself: at startup its consumer announces `Template.Consumer/game.json` (title, genre, front, menu, public and private actions) and the platform does the rest. Neither Platform nor Gateway has to change. Set the public URL of the front with `GameRegistration:FrontUrl` (`GameRegistration__FrontUrl` as an environment variable).

The Template itself must never appear on the platform: its settings carry `"Enabled": false`, which `gc-create-game` turns on for a real game. Local game-full uses the compose **DevGateway** image.

## Shell integration

See `Template.Consumer/game.json` and `contracts/openapi.yaml`.

### Events that must not be lost

`AddOutbox` keeps the game's notifications, Whispers channel requests and integration events in the game's database until
RabbitMQ confirms them. To send an event of your own, inject `IOutbox` and add it before the `SaveChangesAsync` of the
change it describes. See Core's `docs/INTEGRATION_EVENTS.md`.

### Notifications

The game sends notifications through the platform notification center (the shell's bell), never its own. Declare each
kind in the `notifications` of `game.json` (`key`, `label` with `en`, optional `description`, `enabledByDefault`):
players turn each kind, or the whole game, on or off in the bell's settings. Then inject `IGameNotifier`
(registered by `AddGameRegistration`) and call `NotifyAsync` after the change is saved, with the Platform user ids of
the recipients and a path inside the game. See `GameNotificationTypeManifest` and `GameNotification` in Core
(`docs/GAME_NOTIFICATIONS.md`); WorldOfWarcraft's `GuildNotifications` is a full example.

## Deploy

A tag deploys the game's two images, `template-consumer` and `template-front` (`.github/workflows/cd.yml`):

- `staging/x.y.z` → `:x.y.z-staging` and `:staging`, built with `Template.Front/src/environments/environment.staging.ts`
- `release/x.y.z` → `:x.y.z` and `:latest`, built with `environment.prod.ts`

On the server, `deploy/compose.yml` adds both containers to an environment of the platform: the front answers under
`https://<FRONT_HOST>/games/template`, which is the `FrontUrl` the consumer announces. See
`GamersCommunity.Local/deploy/README.md` and `GamersCommunity.DevKit/docs/DEPLOYMENT.md`.
