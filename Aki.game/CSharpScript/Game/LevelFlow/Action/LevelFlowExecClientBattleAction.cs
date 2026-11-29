using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelEvents;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowExecClientBattleAction : LevelFlowActionBase
{
	private ExecClientBattleAction? Param;

	public LevelFlowExecClientBattleAction Init(ExecClientBattleAction param)
	{
		Param = param;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected I4, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		if (Param == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		EExecClientBattleActionType type = Param.ClientBattleOption.Type;
		switch ((int)type)
		{
		case 0:
		{
			IExecClientBattleActionType clientBattleOption9 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleSendTagEvent((IClientSendTagEventToControlCharacter)(object)((clientBattleOption9 is IClientSendTagEventToControlCharacter) ? clientBattleOption9 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 1:
		{
			IExecClientBattleActionType clientBattleOption8 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleHookPointSkill((ITriggerHookPointSkill)(object)((clientBattleOption8 is ITriggerHookPointSkill) ? clientBattleOption8 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
				Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelFlowExecClientBattleAction] HandleHookPointSkill执行失败", new ReadOnlySpan<(string, object)>(("ActionId", (object)ActionId)));
			});
			break;
		}
		case 2:
		{
			IExecClientBattleActionType clientBattleOption7 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleMotorSkill((ITriggerMotorSkill)(object)((clientBattleOption7 is ITriggerMotorSkill) ? clientBattleOption7 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
				Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "[LevelFlowExecClientBattleAction] HandleHookPointSkill执行失败", new ReadOnlySpan<(string, object)>(("ActionId", (object)ActionId)));
			});
			break;
		}
		case 3:
		{
			IExecClientBattleActionType clientBattleOption6 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleFollowShooterSkill((IFollowShooterSkillSkill)(object)((clientBattleOption6 is IFollowShooterSkillSkill) ? clientBattleOption6 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 6:
		{
			IExecClientBattleActionType clientBattleOption5 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleMonsterNpcInteract((IMonsterNpcInteract)(object)((clientBattleOption5 is IMonsterNpcInteract) ? clientBattleOption5 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 4:
		{
			IExecClientBattleActionType clientBattleOption4 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleGroupAiCommunicate((IClientGroupAiCommunicate)(object)((clientBattleOption4 is IClientGroupAiCommunicate) ? clientBattleOption4 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 5:
		{
			IExecClientBattleActionType clientBattleOption3 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleChangeAnimalEmotionBubble((IChangeAnimalEmotionBubble)(object)((clientBattleOption3 is IChangeAnimalEmotionBubble) ? clientBattleOption3 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 8:
		{
			IExecClientBattleActionType clientBattleOption2 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleAssistCharacterMoveToPoint((IAssistCharacterMoveToPoint)(object)((clientBattleOption2 is IAssistCharacterMoveToPoint) ? clientBattleOption2 : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 9:
		{
			IExecClientBattleActionType clientBattleOption = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleAssistCharacterStopMoveToPoint((IAssistCharacterStopMoveToPoint)(object)((clientBattleOption is IAssistCharacterStopMoveToPoint) ? clientBattleOption : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		default:
			FinishExecute(isSuccess: false);
			Log.Instance.Error((ELogModule)122, (ELogAuthor)114, "[LevelFlowExecClientBattleAction] 尝试执行未定义的行为", new ReadOnlySpan<(string, object)>(("ActionType", (object)Param.ClientBattleOption.Type)));
			break;
		}
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("Param", Param);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
