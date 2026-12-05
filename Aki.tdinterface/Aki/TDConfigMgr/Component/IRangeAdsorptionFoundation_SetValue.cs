namespace Aki.TDConfigMgr.Component;

public class IRangeAdsorptionFoundation_SetValue
{
	public EItemFoundation Type;

	public ICategoryMatchingCondition Condition;

	public IAdsorptionMatchingAnimation Animation;

	public ICategoryMatchingAnimation? CategoryAnimation;

	public ICategoryMatchingSucceed? Callback;
}
