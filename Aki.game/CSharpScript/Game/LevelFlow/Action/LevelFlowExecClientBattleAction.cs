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
		//IL_004b: Expected I4, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected Obj, but got Unknown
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
			IExecClientBattleActionType clientBattleOption7 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleSendTagEvent((IClientSendTagEventToControlCharacter)(object)((clientBattleOption7 is IClientSendTagEventToControlCharacter) ? clientBattleOption7 : null), () =>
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
			IExecClientBattleActionType clientBattleOption6 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleHookPointSkill((ITriggerHookPointSkill)(object)((clientBattleOption6 is ITriggerHookPointSkill) ? clientBattleOption6 : null), () =>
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
			IExecClientBattleActionType clientBattleOption5 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleMotorSkill((ITriggerMotorSkill)(object)((clientBattleOption5 is ITriggerMotorSkill) ? clientBattleOption5 : null), () =>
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
			IExecClientBattleActionType clientBattleOption4 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleFollowShooterSkill((IFollowShooterSkillSkill)(object)((clientBattleOption4 is IFollowShooterSkillSkill) ? clientBattleOption4 : null), () =>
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
			IExecClientBattleActionType clientBattleOption3 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleMonsterNpcInteract((IMonsterNpcInteract)(object)((clientBattleOption3 is IMonsterNpcInteract) ? clientBattleOption3 : null), () =>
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
			IExecClientBattleActionType clientBattleOption2 = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleGroupAiCommunicate((IClientGroupAiCommunicate)(object)((clientBattleOption2 is IClientGroupAiCommunicate) ? clientBattleOption2 : null), () =>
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
			IExecClientBattleActionType clientBattleOption = Param.ClientBattleOption;
			LevelEventExecClientBattleAction.HandleChangeAnimalEmotionBubble((IChangeAnimalEmotionBubble)(object)((clientBattleOption is IChangeAnimalEmotionBubble) ? clientBattleOption : null), () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
		}
		case 8:
			LevelEventExecClientBattleAction.HandleSetMonsterMoveWithSpline((IClientSetMonsterMoveWithSpline)Param.ClientBattleOption, () =>
			{
				FinishExecute(isSuccess: true);
			}, () =>
			{
				FinishExecute(isSuccess: false);
			});
			break;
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
