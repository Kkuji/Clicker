using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using UnityEngine;

public class EcsStartup : MonoBehaviour
{
    private const string SaveKey = "game_save_v1";
    [SerializeField] private BusinessesDatabaseSO businessesDatabase;
    public UIController uiController;

    private EcsSystems _systems;
    private EcsWorld _world;

    private void Start()
    {
        _world = new EcsWorld();

        AddBusinessEntities(_world);
        LoadGame();

        uiController.Init(_world);

        _systems = new EcsSystems(_world);
        _systems
            .Add(new IncomeProgressSystem(businessesDatabase))
            .Add(new UIUpdateSystem(uiController))
            .Add(new LevelUpSystem(businessesDatabase))
            .Add(new UpgradeSystem(businessesDatabase));
        _systems.Init();
    }

    private void Update()
    {
        _systems?.Run();
    }

    private void OnDestroy()
    {
        _systems?.Destroy();
        _systems = null;
        _world?.Destroy();
        _world = null;
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) SaveGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private bool IsValidBusinessId(int id)
    {
        return id >= 0 && id < businessesDatabase.businesses.Length;
    }

    private void AddBusinessEntities(EcsWorld world)
    {
        foreach (var config in businessesDatabase.businesses)
        {
            var entity = world.NewEntity();

            var businessPool = world.GetPool<BusinessComponent>();
            ref var business = ref businessPool.Add(entity);
            business.BusinessId = config.businessId;
            business.Level = config.businessId == 0 ? 1 : 0;
            business.IsPurchased = config.businessId == 0;

            var upgradePool = world.GetPool<UpgradeComponent>();
            ref var upgrade = ref upgradePool.Add(entity);
            upgrade.Upgrade1Purchased = false;
            upgrade.Upgrade2Purchased = false;

            var incomePool = world.GetPool<IncomeProgressComponent>();
            ref var income = ref incomePool.Add(entity);
            income.Progress = 0f;
            income.Timer = 0f;
        }

        var balanceEntity = world.NewEntity();
        var balancePool = world.GetPool<BalanceComponent>();
        ref var balance = ref balancePool.Add(balanceEntity);
        balance.Value = 150f;
    }

    private void SaveGame()
    {
        if (_world == null) return;

        var data = new GameSaveData();
        data.saveTicks = DateTime.UtcNow.Ticks;

        var balancePool = _world.GetPool<BalanceComponent>();
        foreach (var be in _world.Filter<BalanceComponent>().End())
        {
            ref var b = ref balancePool.Get(be);
            data.balance = b.Value;
            break;
        }

        var businessPool = _world.GetPool<BusinessComponent>();
        var upgradePool = _world.GetPool<UpgradeComponent>();
        var incomePool = _world.GetPool<IncomeProgressComponent>();

        var list = new List<BusinessSaveData>();
        foreach (var e in _world.Filter<BusinessComponent>().End())
        {
            ref var bus = ref businessPool.Get(e);
            var saveItem = new BusinessSaveData();
            saveItem.businessId = bus.BusinessId;
            saveItem.level = bus.Level;
            saveItem.isPurchased = bus.IsPurchased;

            if (upgradePool.Has(e))
            {
                ref var up = ref upgradePool.Get(e);
                saveItem.upgrade1Purchased = up.Upgrade1Purchased;
                saveItem.upgrade2Purchased = up.Upgrade2Purchased;
            }

            if (incomePool.Has(e))
            {
                ref var inc = ref incomePool.Get(e);
                saveItem.timer = inc.Timer;
            }

            list.Add(saveItem);
        }

        data.businesses = list.ToArray();

        var json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    private void LoadGame()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;

        var json = PlayerPrefs.GetString(SaveKey);
        if (string.IsNullOrEmpty(json)) return;

        var data = JsonUtility.FromJson<GameSaveData>(json);
        if (data == null) return;

        var businessPool = _world.GetPool<BusinessComponent>();
        var upgradePool = _world.GetPool<UpgradeComponent>();
        var incomePool = _world.GetPool<IncomeProgressComponent>();
        var balancePool = _world.GetPool<BalanceComponent>();

        foreach (var be in _world.Filter<BalanceComponent>().End())
        {
            ref var b = ref balancePool.Get(be);
            b.Value = data.balance;
            break;
        }

        var businessEntities = new int[businessesDatabase.businesses.Length];
        for (var i = 0; i < businessEntities.Length; i++)
            businessEntities[i] = -1;

        foreach (var e in _world.Filter<BusinessComponent>().End())
        {
            ref var b = ref businessPool.Get(e);
            if (IsValidBusinessId(b.BusinessId))
                businessEntities[b.BusinessId] = e;
        }

        foreach (var bs in data.businesses)
        {
            if (!IsValidBusinessId(bs.businessId)) continue;

            var entity = businessEntities[bs.businessId];
            if (entity == -1) continue;

            ref var bus = ref businessPool.Get(entity);
            bus.Level = bs.level;
            bus.IsPurchased = bs.isPurchased;

            if (upgradePool.Has(entity))
            {
                ref var up = ref upgradePool.Get(entity);
                up.Upgrade1Purchased = bs.upgrade1Purchased;
                up.Upgrade2Purchased = bs.upgrade2Purchased;
            }

            if (incomePool.Has(entity))
            {
                ref var inc = ref incomePool.Get(entity);
                inc.Timer = bs.timer;
                var cfg = businessesDatabase.businesses[bs.businessId];
                inc.Progress = Mathf.Clamp01(inc.Timer / cfg.incomeDelay);
            }
        }
    }
}