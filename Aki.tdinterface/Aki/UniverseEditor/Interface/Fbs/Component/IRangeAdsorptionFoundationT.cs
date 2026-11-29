namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRangeAdsorptionFoundationT
{
	public EItemFoundation Type { get; set; }

	public ICategoryMatchingConditionT Condition { get; set; }

	public IAdsorptionMatchingAnimationT Animation { get; set; }

	public ICategoryMatchingAnimationT CategoryAnimation { get; set; }

	public ICategoryMatchingSucceedT Callback { get; set; }

	public IRangeAdsorptionFoundationT()
	{
		Type = EItemFoundation.CategoryMatching;
		Condition = null;
		Animation = null;
		CategoryAnimation = null;
		Callback = null;
	}
}
