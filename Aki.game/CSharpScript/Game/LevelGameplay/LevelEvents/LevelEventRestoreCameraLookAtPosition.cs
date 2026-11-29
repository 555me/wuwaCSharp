using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRestoreCameraLookAtPosition(int id) : LevelEventBase(id)
{
	private readonly bool EnableDebugLog = true;

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (EnableDebugLog)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] LevelEventRestoreCameraLookAtPosition Start", default(ReadOnlySpan<(string, object)>));
		}
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.ExitCameraGuide();
		FinishExecute(value: true);
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}
}
