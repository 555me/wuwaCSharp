using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Module.InstanceDungeon;

public class BattleTeamEnterFlow
{
	public static void Execute(IBattleTeamEnterContext ctx)
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		int ownRoleCountInRoleSlot = instance.OwnRoleCountInRoleSlot;
		if (ownRoleCountInRoleSlot == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoRole");
		}
		else if (!instance.Context.IsInLimitRoleCount(ownRoleCountInRoleSlot))
		{
			ScrollingTipsController.Instance.ShowTipsById("LimitCount");
		}
		else if (instance.Context.IsMultiInstanceDungeon)
		{
			if (instance.IsLeaderSelf)
			{
				EnterAsLeader(ctx);
			}
			else
			{
				EnterAsMember();
			}
		}
		else if (TowerModel.Instance.IsOpenFloorFormation())
		{
			EnterAsTower();
		}
		else
		{
			EnterAsSolo(ctx);
		}
	}

	private static void EnterAsLeader(IBattleTeamEnterContext ctx)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching)
		{
			InstanceDungeonEntranceModel.Instance.SetEditBattleTeamMatching(bMatching: false);
			ctx.RefreshConfirm();
			InstanceDungeonEntranceController.Instance.SetMatchTeamMatchFlagRequest(InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching);
		}
		else if (!instance.IsAllReady)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoReady");
		}
		else if (instance.HasSameRole && !TowerDefenseController.Instance.CheckInUiFlow() && !DangoAbyssModel.Instance.CheckInAbyssEditFormationState() && !MultiMotorModel.Instance.CheckInMultiMotorEditFormationState())
		{
			ScrollingTipsController.Instance.ShowTipsById("SameRole");
		}
		else if (!instance.GetAllRoleCanAddToTeam().CanAdd)
		{
			FightFormation value = instance.Context.GetFightFormation().Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Content, (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
		}
		else if (instance.IsAllRoleDie)
		{
			ScrollingTipsController.Instance.ShowTipsById("AllRoleDie");
		}
		else if (InstanceDungeonModel.Instance.MatchingPlayerCount() <= 2)
		{
			if (instance.Context.IsMatchingTeamLackConfirmBoxCanEnterInstance())
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MatchingTeamLack);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					TeamLeaderEnterMatchInstRequest();
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				ConfirmBoxController.Instance.ShowConfirmBoxNew(new ConfirmBoxDataNew(EConfirmBoxConfigId.MatchingTeamLackButNoEnter));
			}
		}
		else
		{
			TeamLeaderEnterMatchInstRequest();
		}
	}

	private static void EnterAsMember()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		bool isSelfReady = instance.IsSelfReady;
		int? id = PlayerInfoModel.Instance.GetId();
		if (!isSelfReady && instance.HasSameRole && !TowerDefenseController.Instance.CheckInUiFlow() && !DangoAbyssModel.Instance.CheckInAbyssEditFormationState() && !MultiMotorModel.Instance.CheckInMultiMotorEditFormationState())
		{
			ScrollingTipsController.Instance.ShowTipsById("SameRole");
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("{PlayerId}", id);
		buffer[1] = ("{SelfIsReady}", !isSelfReady);
		instance2.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D]玩家{PlayerId} 请求准备游戏,是否准备:{SelfIsReady}", (ReadOnlySpan<(string, object)>)buffer);
		InstanceDungeonEntranceController.Instance.MatchChangeReadyRequest(!isSelfReady);
	}

	private static void EnterAsSolo(IBattleTeamEnterContext ctx)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (!instance.IsAllReady)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoReady");
		}
		else if (instance.HasSameRole)
		{
			ScrollingTipsController.Instance.ShowTipsById("SameRole");
		}
		else if (!LordGymController.Instance.IsInLordGymDungeon() && !TowerModel.Instance.IsOpenFloorFormation() && instance.IsAllRoleDie)
		{
			ScrollingTipsController.Instance.ShowTipsById("AllRoleDie");
		}
		else if (!instance.GetAllRoleCanAddToTeam().CanAdd)
		{
			FightFormation value = instance.Context.GetFightFormation().Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Content, (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
		}
		else if (WeeklyRogueModel.Instance.IsWeeklyRogueOpen())
		{
			WeeklyRogueController obj = ActivityManager.GetActivityController((ActivityType)36) as WeeklyRogueController;
			List<int> item = instance.OwnRoleConfigIdList.Item1;
			obj?.RogueWeeklyStartRequest(item);
		}
		else if (!ctx.CanUseSpecialTrialRole && instance.HasSpecialTrialRole)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamForbidTrialRole");
		}
		else
		{
			EnterButtonSoloBegin();
		}
	}

	private static void EnterAsTower()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (!instance.IsAllReady)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoReady");
		}
		else if (instance.HasSameRole)
		{
			ScrollingTipsController.Instance.ShowTipsById("SameRole");
		}
		else if (!instance.GetAllRoleCanAddToTeam().CanAdd)
		{
			FightFormation value = instance.Context.GetFightFormation().Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Content, (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
		}
		else
		{
			TowerController.Instance.TowerStartRequest(TowerModel.Instance.CurrentSelectFloor, instance.OwnRoleConfigIdList.Item1);
		}
	}

	private static void EnterButtonSoloBegin()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (instance.NeedEntrance)
		{
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
			return;
		}
		instance.NeedEntrance = true;
		List<int> item = instance.OwnRoleConfigIdList.Item1;
		if (instance.IsFormTeleportAction)
		{
			instance.IsFormTeleportAction = false;
			InstanceDungeonController.Instance.TeleportDungeonRequest(item);
			return;
		}
		IFastReturnDungeonContext fastReturnDungeonContext = instance.FastReturnDungeonContext;
		if (fastReturnDungeonContext != null)
		{
			instance.FastReturnDungeonContext = null;
			GeneralLogicTreeController.Instance.RequestFastReturnDungeon(fastReturnDungeonContext.TreeIncId, fastReturnDungeonContext.NodeId, fastReturnDungeonContext.IsContinue, item, (bool _) =>
			{
			});
		}
		else
		{
			InstanceDungeonController.Instance.PrewarTeamFightRequest(InstanceDungeonEntranceModel.Instance.InstanceId, item, InstanceDungeonEntranceModel.Instance.EntranceId, 0, InstanceDungeonEntranceModel.Instance.TransitionOption, TowerDefenseModel.Instance.GetProtocolPhantomIdList(item));
		}
	}

	private static void TeamLeaderEnterMatchInstRequest()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D]队长{PlayerId} 请求进入副本", new ReadOnlySpan<(string, object)>(("{PlayerId}", (object)PlayerInfoModel.Instance.GetId())));
		UniTaskExtension.Then<bool>(InstanceDungeonEntranceController.Instance.EnterMatchInstRequest(), (Action<bool>)((bool bSuccess) =>
		{
			if (bSuccess)
			{
				FormationController.Instance.CloseBattleTeamView();
			}
		}));
	}
}
