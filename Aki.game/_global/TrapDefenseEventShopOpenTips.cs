using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Ui;

public class TrapDefenseEventShopOpenTips : UiViewBase
{
	protected ITrapDefenseShopTipsData? Data;

	public TrapDefenseEventShopOpenTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		Data = OpenParam as ITrapDefenseShopTipsData;
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		(Data?.Callback)?.Invoke();
	}
}
