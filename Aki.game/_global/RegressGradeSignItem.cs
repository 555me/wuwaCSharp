using UnrealEngine;

public class RegressGradeSignItem : RegressGradeUiItem
{
	private ERedDotName? BindRedDotName;

	public IRegressGradeSignContext NormalContext;

	public IRegressGradeSignContext HyperContext;

	public RegressGradeSignItem(IRegressGradeSignContext normalContext, IRegressGradeSignContext hyperContext)
	{
		NormalContext = normalContext;
		HyperContext = hyperContext;
	}

	public override void BindRedDot(ERedDotName dotName)
	{
		RedDotController.Instance.BindRedDot(dotName, NormalContext.RedDotItem);
		RedDotController.Instance.BindRedDot(dotName, HyperContext.RedDotItem);
		BindRedDotName = dotName;
	}

	public void UnBindRedDot()
	{
		if (BindRedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(BindRedDotName.Value, NormalContext.RedDotItem);
			RedDotController.Instance.UnBindGivenUi(BindRedDotName.Value, HyperContext.RedDotItem);
			BindRedDotName = null;
		}
	}

	public void Clear()
	{
		UnBindRedDot();
	}

	protected override void OnSetToNormal()
	{
		UpdateContextVisibleByGrade();
	}

	protected override void OnSetToHyper()
	{
		UpdateContextVisibleByGrade();
	}

	private void UpdateContextVisibleByGrade()
	{
		UpdateContextVisibility(NormalContext, ERegressGrade.Normal);
		UpdateContextVisibility(HyperContext, ERegressGrade.Hyper);
	}

	private void UpdateContextVisibility(IRegressGradeSignContext context, ERegressGrade targetGrade)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)context.Btn).RootUIComp.Get().SetUIActive(targetGrade == Grade);
		((UUIItem)context.CurrencyTexNode).SetUIActive(targetGrade == Grade);
		context.BubbleNode.SetUIActive(targetGrade == Grade);
	}

	public IRegressGradeSignContext GetActivateContext()
	{
		if (Grade == ERegressGrade.Normal)
		{
			return NormalContext;
		}
		return HyperContext;
	}

	public void SetClaimRewardBubbleActive(bool active)
	{
		GetActivateContext().BubbleNode.SetUIActive(active);
	}
}
