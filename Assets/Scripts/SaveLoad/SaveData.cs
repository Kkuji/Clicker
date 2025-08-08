using System;

[Serializable]
public class BusinessSaveData
{
    public int businessId;
    public int level;
    public bool isPurchased;
    public bool upgrade1Purchased;
    public bool upgrade2Purchased;
    public float timer;
}

[Serializable]
public class GameSaveData
{
    public float balance;
    public BusinessSaveData[] businesses;
    public long saveTicks;
}