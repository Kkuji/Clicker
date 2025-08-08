using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BusinessView : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text levelText;
    public TMP_Text incomeText;
    public Slider progressBar;

    public Button levelUpButton;
    public TMP_Text levelUpPriceText;

    public Button upgrade1Button;
    public TMP_Text upgrade1Text;

    public Button upgrade2Button;
    public TMP_Text upgrade2Text;

    public int businessId;

    public Action<int> OnLevelUpClick;

    public Action<int, int> OnUpgradeClick;

    private void Awake()
    {
        levelUpButton.onClick.AddListener(() => { OnLevelUpClick?.Invoke(businessId); });

        upgrade1Button.onClick.AddListener(() => { OnUpgradeClick?.Invoke(businessId, 0); });

        upgrade2Button.onClick.AddListener(() => { OnUpgradeClick?.Invoke(businessId, 1); });
    }
}