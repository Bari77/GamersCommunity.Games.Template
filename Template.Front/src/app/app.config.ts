import { ApplicationConfig, provideZoneChangeDetection } from "@angular/core";
import { provideRouter } from "@angular/router";
import { provideHttpClient } from "@angular/common/http";
import { GC_ENVIRONMENT } from "@gamerscommunity-dev/gc-sdk";
import { environment } from "../environments/environment";
import { routes } from "./app.routes";
import { providePlaygroundUi } from "./playground/provide-playground-ui";

// When a PlayersService (resolve + load) exists, register provideGameRemoteKernel from
// @gamerscommunity-dev/gc-sdk on app.config AND on the exported federation routes parent providers —
// see DevKit docs/ARCHITECTURE.md « Game remote kernel ». The shell never runs remote app.config.

export const appConfig: ApplicationConfig = {
    providers: [
        {
            provide: GC_ENVIRONMENT,
            useValue: {
                apiUrl: environment.apiUrl,
                assetsBaseUrl: environment.assetsBaseUrl ?? "",
            },
        },
        provideZoneChangeDetection({ eventCoalescing: true }),
        provideRouter(routes),
        provideHttpClient(),
        providePlaygroundUi("cosmic"),
    ],
};
