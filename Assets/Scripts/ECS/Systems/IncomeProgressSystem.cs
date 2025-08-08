using Leopotam.EcsLite;
using UnityEngine;

public class IncomeProgressSystem : IEcsRunSystem
{
    private readonly BusinessesDatabaseSO _database;

    public IncomeProgressSystem(BusinessesDatabaseSO database)
    {
        _database = database;
    }

    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var businessPool = world.GetPool<BusinessComponent>();
        var progressPool = world.GetPool<IncomeProgressComponent>();
        var balancePool = world.GetPool<BalanceComponent>();
        var upgradePool = world.GetPool<UpgradeComponent>();

        var businessFilter = world.Filter<BusinessComponent>().Inc<IncomeProgressComponent>().End();
        var balanceFilter = world.Filter<BalanceComponent>().End();

        foreach (var entity in businessFilter)
        {
            ref var business = ref businessPool.Get(entity);

            if (!EcsUtils.IsValidBusinessId(business.BusinessId, _database))
                continue;

            if (!business.IsPurchased)
                continue;

            ref var progress = ref progressPool.Get(entity);
            var config = _database.businesses[business.BusinessId];
            progress.Timer += Time.deltaTime;
            progress.Progress = Mathf.Clamp01(progress.Timer / config.incomeDelay);

            if (progress.Progress < 1f)
                continue;

            var income = business.Level * config.baseIncome;

            if (upgradePool.Has(entity))
            {
                ref var upgrade = ref upgradePool.Get(entity);
                if (upgrade.Upgrade1Purchased)
                    income *= 1f + config.upgrade1Multiplier;
                if (upgrade.Upgrade2Purchased)
                    income *= 1f + config.upgrade2Multiplier;
            }

            foreach (var balanceEntity in balanceFilter)
            {
                ref var balance = ref balancePool.Get(balanceEntity);
                balance.Value += income;
            }

            progress.Timer = 0f;
            progress.Progress = 0f;
        }
    }
}