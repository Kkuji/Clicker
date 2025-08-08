public static class EcsUtils
{
    public static bool IsValidBusinessId(int id, BusinessesDatabaseSO database)
    {
        return database != null && id >= 0 && id < database.businesses.Length;
    }
}