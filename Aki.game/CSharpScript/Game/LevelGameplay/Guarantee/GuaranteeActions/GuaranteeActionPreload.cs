using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionPreload : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params = null)
	{
		if (@params is IGuaranteePreloadParams { Mp4Names: not null })
		{
			VideoBpController.Instance.RemovePreload();
		}
	}
}
