public class RegressGradeButtonItem : RegressGradeUiItem
{
	public ButtonItem NormalButtonItem;

	public ButtonItem HyperButtonItem;

	private TRegressGradeButtonClickCallBack? ClickCallBack;

	public RegressGradeButtonItem(ButtonItem normalButtonItem, ButtonItem hyperButtonItem)
	{
		NormalButtonItem = normalButtonItem;
		HyperButtonItem = hyperButtonItem;
		NormalButtonItem.SetFunction((int _) =>
		{
			OnNormalBtnClick();
		});
		HyperButtonItem.SetFunction((int _) =>
		{
			OnHyperBtnClick();
		});
	}

	public void Bind(TRegressGradeButtonClickCallBack cb)
	{
		ClickCallBack = cb;
	}

	public override void BindRedDot(ERedDotName dotName)
	{
		NormalButtonItem.BindRedDot(dotName);
		HyperButtonItem.BindRedDot(dotName);
	}

	public void UnBind()
	{
		ClickCallBack = null;
	}

	public void Clear()
	{
		NormalButtonItem.UnBindRedDot();
		HyperButtonItem.UnBindRedDot();
		UnBind();
	}

	private void OnNormalBtnClick()
	{
		ClickCallBack?.Invoke(ERegressGrade.Normal);
	}

	private void OnHyperBtnClick()
	{
		ClickCallBack?.Invoke(ERegressGrade.Hyper);
	}

	protected override void OnSetToNormal()
	{
		UpdateItemsVisibility();
	}

	protected override void OnSetToHyper()
	{
		UpdateItemsVisibility();
	}

	private void UpdateItemsVisibility()
	{
		NormalButtonItem.SetUiActive(Grade == ERegressGrade.Normal);
		HyperButtonItem.SetUiActive(Grade == ERegressGrade.Hyper);
	}
}
