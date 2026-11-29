using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventShowPlotPhoto : LevelEventBase
{
	public LevelEventShowPlotPhoto(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams is TakePlotPhoto)
		{
			PhotographController.Instance.CameraCaptureType = ECameraCaptureType.EntityCamera;
			if (!UiManager.Instance.IsViewOpen(EUiViewName.PhotographView) && PhotographController.Instance.TryOpenPhotograph(ECameraCaptureType.EntityCamera))
			{
				TsInteractionUtils.RegisterOpenViewName(EUiViewName.PhotographView);
			}
			FinishExecute(value: true);
		}
	}
}
