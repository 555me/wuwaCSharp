using System;

public class IActivityLevelFunc
{
	public Func<int, bool> CheckIsActivityLevel;

	public Func<int, int, int> GetLevelRecommendLevel;
}
