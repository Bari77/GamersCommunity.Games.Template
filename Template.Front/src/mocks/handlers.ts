import { createGatewayListHandler } from "@gamerscommunity-dev/gc-msw";
import { environment } from "../environments/environment";
import { mockItems } from "./catalog/items";

export const handlers = [
    createGatewayListHandler({
        apiUrl: environment.apiUrl,
        microservice: "template",
        resource: "Items",
        data: mockItems,
    }),
];
