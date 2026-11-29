using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Ui;

public class TrapDefenseEventTerrainChangeTips : UiViewBase
{
	protected ITrapDefenseTerrainChangeTipsData? Data;

	public TrapDefenseEventTerrainChangeTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		Data = OpenParam as ITrapDefenseTerrainChangeTipsData;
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
