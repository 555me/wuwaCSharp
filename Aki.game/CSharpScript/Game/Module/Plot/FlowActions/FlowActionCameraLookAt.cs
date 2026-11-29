using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionCameraLookAt : FlowActionLevelAsyncAction
{
	protected override void OnBackgroundExecute()
	{
		FinishExecute(isSuccess: true);
	}

	protected override void OnInterruptExecute()
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] FlowActionCameraLookAt", default(ReadOnlySpan<(string, object)>));
		CharacterInputComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterInputComponent>();
		ActionParams val = ActionInfo.Params;
		CameraLookAt val2 = (CameraLookAt)(object)((val is CameraLookAt) ? val : null);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitCameraGuide();
		if (val2 != null && val2.BanInput == true)
		{
			InputController.Instance.AddInputHandler(component);
			CameraController.Instance.SetInputEnable(Global.BaseCharacter, bVisible: true);
		}
		base.OnInterruptExecute();
	}
}
