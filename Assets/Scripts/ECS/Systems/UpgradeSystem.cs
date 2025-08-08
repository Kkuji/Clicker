using Leopotam.EcsLite;

public class UpgradeSystem : IEcsRunSystem
{
    private readonly BusinessesDatabaseSO _database;

    public UpgradeSystem(BusinessesDatabaseSO database)
    {
        _database = database;
    }

    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var eventPool = world.GetPool<UpgradeClickEvent>();
        var businessPool = world.GetPool<BusinessComponent>();
        var upgradePool = world.GetPool<UpgradeComponent>();
        var balancePool = world.GetPool<BalanceComponent>();

        var businessFilter = world.Filter<BusinessComponent>().Inc<UpgradeComponent>().End();
        var balanceFilter = world.Filter<BalanceComponent>().End();

        foreach (var eventEntity in world.Filter<UpgradeClickEvent>().End())
        {
            ref var evt = ref eventPool.Get(eventEntity);
            var id = evt.BusinessId;
            var index = evt.UpgradeIndex;

            if (!EcsUtils.IsValidBusinessId(id, _database))
            {
                world.DelEntity(eventEntity);
                continue;
            }

            foreach (var entity in businessFilter)
            {
                ref var business = ref businessPool.Get(entity);
                if (business.BusinessId != id)
                    continue;

                ref var upgrade = ref upgradePool.Get(entity);
                var config = _database.businesses[id];

                var alreadyPurchased = index == 0 ? upgrade.Upgrade1Purchased : upgrade.Upgrade2Purchased;
                if (alreadyPurchased)
                    break;

                var cost = index == 0 ? config.upgrade1Cost : config.upgrade2Cost;

                foreach (var balanceEntity in balanceFilter)
                {
                    ref var balance = ref balancePool.Get(balanceEntity);
                    if (balance.Value < cost)
                        break;

                    balance.Value -= cost;

                    if (index == 0)
                        upgrade.Upgrade1Purchased = true;
                    else
                        upgrade.Upgrade2Purchased = true;

                    break;
                }

                break;
            }

            world.DelEntity(eventEntity);
        }
    }
}