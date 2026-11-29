using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRefreshInputTag : LevelEventBase
{
	public LevelEventRefreshInputTag(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
		LevelEventLockInputState.Instance.Unlock();
		InputDistributeController.Instance.RefreshInputTag();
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
		int num = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"];
		if (val != null && ((ObjectBase)val).Valid)
		{
			BaseTagComponent component = val.GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(num))
			{
				component.RemoveTag(num);
			}
		}
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.UnLimitPlayerOperation
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p, null);
	}
}
