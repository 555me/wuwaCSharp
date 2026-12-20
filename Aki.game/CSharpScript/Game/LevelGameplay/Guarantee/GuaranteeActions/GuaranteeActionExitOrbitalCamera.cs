using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelEvents;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionExitOrbitalCamera : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params)
	{
		LevelEventExitOrbitalCamera.ExitActiveOrbitalCamera();
	}
}
