using System.Collections.Generic;
using Leopotam.EcsLite;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public TMP_Text balanceText;
    public Transform businessListRoot;
    public GameObject businessViewPrefab;
    public BusinessesDatabaseSO businessesDatabase;

    public List<BusinessView> views = new();

    public void Init(EcsWorld world)
    {
        var businessPool = world.GetPool<BusinessComponent>();

        foreach (var entity in world.Filter<BusinessComponent>()
                     .Inc<UpgradeComponent>()
                     .Inc<IncomeProgressComponent>()
                     .End())
        {
            ref var business = ref businessPool.Get(entity);
            var config = businessesDatabase.businesses[business.BusinessId];

            var viewGO = Instantiate(businessViewPrefab, businessListRoot);
            var view = viewGO.GetComponent<BusinessView>();

            view.businessId = business.BusinessId;
            view.nameText.text = config.businessName;

            view.OnLevelUpClick = id =>
            {
                var eventEntity = world.NewEntity();
                var eventPool = world.GetPool<LevelUpClickEvent>();
                ref var evt = ref eventPool.Add(eventEntity);
                evt.BusinessId = id;
            };

            view.OnUpgradeClick = (id, upgradeIndex) =>
            {
                var eventEntity = world.NewEntity();
                var eventPool = world.GetPool<UpgradeClickEvent>();
                ref var evt = ref eventPool.Add(eventEntity);
                evt.BusinessId = id;
                evt.UpgradeIndex = upgradeIndex;
            };

            views.Add(view);

            var viewPool = world.GetPool<BusinessViewComponent>();
            ref var viewComp = ref viewPool.Add(entity);
            viewComp.ViewGO = viewGO;
        }
    }
}