using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionUnLimitPlayerOperation : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params)
	{
		InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
		LevelEventLockInputState.Instance.Unlock();
		InputDistributeController.Instance.RefreshInputTag();
		BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.LevelEvent);
		BattleInputModel.Instance.SetAllInputEnable(enable: true, EBattleInputReason.LevelEvent);
		LevelEventLockInputState.Instance.InputLimitView = new List<EUiViewName>();
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val != null && ((ObjectBase)val).Valid)
		{
			BaseTagComponent component = val.GetComponent<BaseTagComponent>();
			int num = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"];
			if (component != null && component.HasTag(num))
			{
				component.RemoveTag(num);
			}
			int num2 = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"];
			if (component != null && component.HasTag(num2))
			{
				component.RemoveTag(num2);
			}
			int num3 = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"];
			if (component != null && component.HasTag(num3))
			{
				component.RemoveTag(num3);
			}
		}
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.TempTeleporterPlacement, enable: true);
	}
}
