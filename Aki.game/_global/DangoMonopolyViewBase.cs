using CSharpScript.Game.Ui;

public class DangoMonopolyViewBase : UiTickViewBase
{
	protected ActivityDangoMonopolyData ActivityData;

	public DangoMonopolyViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeCreate()
	{
		UpdateActivityData();
	}

	protected bool UpdateActivityData()
	{
		ActivityData = ActivityDangoMonopolyController.Instance.GetData();
		return ActivityData != null;
	}
}
