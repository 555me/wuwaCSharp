using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExitOrbitalCamera : LevelEventBase
{
	public LevelEventExitOrbitalCamera(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			FinishExecute(value: false);
		}
		else
		{
			ExitActiveOrbitalCamera();
		}
	}

	public static void ExitActiveOrbitalCamera()
	{
		if (PlotModel.Instance.PlotProgressSequence.IsPlaying)
		{
			PlotModel.Instance.PlotProgressSequence.Stop();
			return;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && fightCameraLogicComponent.IsInDynamicCamera())
		{
			fightCameraLogicComponent.ExitDynamicCamera(0.5f);
		}
		else
		{
			CameraController.Instance.MainModel.OrbitalCamera.PlayerComponent.StopCameraOrbital();
		}
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.ExitOrbitalCamera
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p, null);
	}
}
