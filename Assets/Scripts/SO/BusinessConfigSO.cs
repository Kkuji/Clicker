using UnityEngine;

[CreateAssetMenu(menuName = "Configs/Business Config")]
public class BusinessConfigSO : ScriptableObject
{
    public int businessId;
    public string businessName;

    public float baseIncome;
    public float baseCost;
    public float incomeDelay;

    public string upgrade1Name;
    public float upgrade1Cost;
    public float upgrade1Multiplier;

    public string upgrade2Name;
    public float upgrade2Cost;
    public float upgrade2Multiplier;
}