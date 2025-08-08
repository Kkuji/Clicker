using Leopotam.EcsLite;

public class LevelUpSystem : IEcsRunSystem
{
    private readonly BusinessesDatabaseSO _database;

    public LevelUpSystem(BusinessesDatabaseSO database)
    {
        _database = database;
    }

    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();

        var eventPool = world.GetPool<LevelUpClickEvent>();
        var businessPool = world.GetPool<BusinessComponent>();
        var balancePool = world.GetPool<BalanceComponent>();

        var businessFilter = world.Filter<BusinessComponent>().End();
        var balanceFilter = world.Filter<BalanceComponent>().End();

        foreach (var eventEntity in world.Filter<LevelUpClickEvent>().End())
        {
            ref var evt = ref eventPool.Get(eventEntity);
            var id = evt.BusinessId;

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

                var config = _database.businesses[id];
                var cost = (business.Level + 1) * config.baseCost;

                foreach (var balanceEntity in balanceFilter)
                {
                    ref var balance = ref balancePool.Get(balanceEntity);
                    if (balance.Value < cost)
                        break;

                    balance.Value -= cost;
                    business.Level++;

                    if (!business.IsPurchased && business.Level > 0)
                        business.IsPurchased = true;

                    break;
                }

                break;
            }

            world.DelEntity(eventEntity);
        }
    }
}