public static class CriteriaDefine
{
	public static bool AlwaysTrueCriteria<T>(T target)
	{
		return true;
	}

	public static bool AlwaysFalseCriteria<T>(T target)
	{
		return false;
	}
}
