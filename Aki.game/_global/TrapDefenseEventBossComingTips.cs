using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Ui;

public class TrapDefenseEventBossComingTips : UiViewBase
{
	protected ITrapDefenseBossComingTipsData? Data;

	public TrapDefenseEventBossComingTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		Data = OpenParam as ITrapDefenseBossComingTipsData;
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
