import { Component, computed, inject, resource } from "@angular/core";
import { NbCardModule } from "@nebular/theme";
import { SkeletonComponent } from "@gamerscommunity-dev/gc-ui";
import { firstValueFrom } from "rxjs";
import { Item } from "../../features/items/item.model";
import { ItemsService } from "../../features/items/items.service";
import { ResourceUtils } from "../../shared/utils/resource.utils";

@Component({
    selector: "tpl-home-container",
    standalone: true,
    imports: [NbCardModule, SkeletonComponent],
    templateUrl: "./home-container.component.html",
    styleUrl: "./home-container.component.scss",
})
export class HomeContainerComponent {
    public readonly rowPlaceholders = [0, 1, 2, 3, 4];

    public readonly list = resource({
        loader: () => firstValueFrom(this.itemsService.list()),
        defaultValue: [] as Item[],
    });

    public readonly loading = computed(() => ResourceUtils.isPending(this.list));

    private readonly itemsService = inject(ItemsService);
}
