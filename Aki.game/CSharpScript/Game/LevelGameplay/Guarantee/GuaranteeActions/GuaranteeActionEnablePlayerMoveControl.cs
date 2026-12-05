using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionEnablePlayerMoveControl : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params)
	{
		InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
	}
}
