using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventAddInputTag(int id) : LevelEventBase(id)
{
	private readonly string Reason = "Input Limited Action";

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I4, but got Unknown
		if (inParams == null)
		{
			return;
		}
		LimitPlayerOperation val = (LimitPlayerOperation)(object)((inParams is LimitPlayerOperation) ? inParams : null);
		string text = null;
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
		Entity val2 = (Entity)obj;
		EventSystem.Instance.Emit(EEventName.ForceReleaseInput, Reason);
		ELimitPlayOperation type = val.Type.Type;
		switch ((int)type)
		{
		case 0:
			text = "FightInputRoot.FightInput.AxisInput.CameraInput";
			break;
		case 1:
			text = "FightInputRoot.FightInput.ActionInput";
			break;
		case 2:
		{
			ILimitPlayerOption type3 = val.Type;
			if (((ILimitPlayerMove)((type3 is ILimitPlayerMove) ? type3 : null)).IsOnlyForward == true)
			{
				InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: false, bLeft: false, bRight: false);
			}
			text = "FightInputRoot.FightInput.AxisInput.MoveInput";
			break;
		}
		case 3:
		{
			ILimitPlayerOption type2 = val.Type;
			ILimitPlayerMoveNew val3 = (ILimitPlayerMoveNew)(object)((type2 is ILimitPlayerMoveNew) ? type2 : null);
			InputController.Instance.SetMoveControlEnabled(val3.Forward, val3.Back, val3.Left, val3.Right);
			text = "FightInputRoot.FightInput.AxisInput.MoveInput";
			if (val2 != null && ((ObjectBase)val2).Valid)
			{
				val2.GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"]);
			}
			break;
		}
		case 4:
			text = "UiInputRoot";
			break;
		case 5:
			text = "UiInputRoot.MouseInputTag";
			break;
		case 6:
			text = "BlockAllInputTag";
			break;
		default:
			Log.Instance.Error((ELogModule)119, (ELogAuthor)25, "没有定义ELimitPlayOperation对应什么InputTag!", new ReadOnlySpan<(string, object)>(("ELimitPlayOperation", (object)val.Type)));
			return;
		}
		if (LevelEventLockInputState.Instance.IsLockInput())
		{
			LevelEventLockInputState.Instance.InputTagNames.Add(text);
			InputDistributeController.Instance.RefreshInputTag();
		}
		else
		{
			InputDistributeModel.Instance.SetInputDistributeTag(text);
			LevelEventLockInputState.Instance.Lock(new List<string> { text });
		}
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.UnLimitPlayerOperation
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, Type, BaseContext, p, null);
	}
}
