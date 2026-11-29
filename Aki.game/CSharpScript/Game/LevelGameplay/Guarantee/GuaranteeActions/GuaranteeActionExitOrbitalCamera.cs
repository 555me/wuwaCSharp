using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionExitOrbitalCamera : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params)
	{
		if (PlotModel.Instance.PlotProgressSequence.IsPlaying)
		{
			PlotModel.Instance.PlotProgressSequence.Stop();
		}
		else
		{
			CameraController.Instance.MainModel.OrbitalCamera.PlayerComponent.StopCameraOrbital();
		}
	}
}
