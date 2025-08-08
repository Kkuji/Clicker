using Leopotam.EcsLite;

public class UIUpdateSystem : IEcsRunSystem
{
    private readonly UIController _ui;

    public UIUpdateSystem(UIController ui)
    {
        _ui = ui;
    }

    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var businessPool = world.GetPool<BusinessComponent>();
        var incomePool = world.GetPool<IncomeProgressComponent>();
        var upgradePool = world.GetPool<UpgradeComponent>();
        var viewPool = world.GetPool<BusinessViewComponent>();
        var balancePool = world.GetPool<BalanceComponent>();

        var balanceValue = 0f;
        foreach (var be in world.Filter<BalanceComponent>().End())
        {
            ref var bal = ref balancePool.Get(be);
            balanceValue = bal.Value;
            break;
        }

        var config = _ui.businessesDatabase.businesses;

        foreach (var entity in world.Filter<BusinessComponent>()
                     .Inc<BusinessViewComponent>()
                     .Inc<IncomeProgressComponent>()
                     .End())
        {
            ref var business = ref businessPool.Get(entity);
            
            if (!EcsUtils.IsValidBusinessId(business.BusinessId, _ui.businessesDatabase))
                continue;
            
            ref var progress = ref incomePool.Get(entity);
            ref var viewComp = ref viewPool.Get(entity);
            var view = viewComp.ViewGO.GetComponent<BusinessView>();
            var id = business.BusinessId;
            var cfg = config[id];

            view.levelText.text = $"LVL {business.Level}";

            var income = business.Level * cfg.baseIncome;
            if (upgradePool.Has(entity))
            {
                ref var upgrade = ref upgradePool.Get(entity);
                if (upgrade.Upgrade1Purchased)
                    income *= 1f + cfg.upgrade1Multiplier;
                if (upgrade.Upgrade2Purchased)
                    income *= 1f + cfg.upgrade2Multiplier;
            }

            view.incomeText.text = $"+{income:F0}";
            view.progressBar.value = progress.Progress;

            if (upgradePool.Has(entity))
            {
                ref var upgrade = ref upgradePool.Get(entity);

                view.upgrade1Text.text = upgrade.Upgrade1Purchased
                    ? "Purchased"
                    : $"Upgrade A\nIncome: {cfg.upgrade1Multiplier * 100f}%\nPrice: ${cfg.upgrade1Cost}";
                view.upgrade1Button.interactable = !upgrade.Upgrade1Purchased && balanceValue >= cfg.upgrade1Cost;

                view.upgrade2Text.text = upgrade.Upgrade2Purchased
                    ? "Purchased"
                    : $"Upgrade B\nIncome: {cfg.upgrade2Multiplier * 100f}%\nPrice: ${cfg.upgrade2Cost}";
                view.upgrade2Button.interactable = !upgrade.Upgrade2Purchased && balanceValue >= cfg.upgrade2Cost;
            }

            var nextCost = (business.Level + 1) * cfg.baseCost;
            view.levelUpPriceText.text = $"LVL UP\n${nextCost}";
            view.levelUpButton.interactable = balanceValue >= nextCost;
        }

        _ui.balanceText.text = $"Balance: ${balanceValue:F0}";
    }
}