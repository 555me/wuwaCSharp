using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnterSequenceCamera : LevelEventBase
{
	public LevelEventEnterSequenceCamera(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams != null)
		{
			if ((inParams as ActionEnterSequenceCamera).ShouldEnter)
			{
				PlotModel.Instance.SwitchCameraMode(EPlotCameraMode.PlotMain);
			}
			else
			{
				PlotModel.Instance.SwitchCameraMode(EPlotCameraMode.Main);
			}
		}
	}
}
