public class SkipConditionContext
{
	public bool Check(ESkipConditionType conditionType, int[] @params)
	{
		if (SkipConditionDefine.SkipConditionCheckerMap.TryGetValue(conditionType, out ISkipConditionChecker value))
		{
			return value.Check(@params);
		}
		return false;
	}
}
