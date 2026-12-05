using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionDisableKey4Func : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params = null)
	{
		BattleUiModel.Instance.SetTimeDilationSkillButtonEnable(enable: false);
	}
}
