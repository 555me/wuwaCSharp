using System;
using Aki.Game.Module.Eavesdrop;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.FirstPersonTurret;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

public abstract class LogicNodeBase : BehaviorNodeBase
{
	protected ILogicBtNode? Config;

	public bool AddTrackViewMode;

	public IQuestScheduleConfig? CustomUiConfig
	{
		get
		{
			ILogicBtNode? config = Config;
			if (config == null)
			{
				return null;
			}
			return config.UIConfig;
		}
	}

	public IInformationViewType? SilentAreaInfoViewConfig
	{
		get
		{
			ILogicBtNode? config = Config;
			if (config == null)
			{
				return null;
			}
			IInformationViewConfig informationView = config.InformationView;
			if (informationView == null)
			{
				return null;
			}
			return informationView.InformationView;
		}
	}

	public ITrackAreaText? ModifyTrackAreaTextConfig
	{
		get
		{
			ILogicBtNode? config = Config;
			if (config == null)
			{
				return null;
			}
			return config.ModifyTrackAreaText;
		}
	}

	public ITrackCustomBoardOnBtLogicNode? TrackCustomBoard
	{
		get
		{
			ILogicBtNode? config = Config;
			if (config == null)
			{
				return null;
			}
			return config.TrackCustomBoard;
		}
	}

	public ITrackLevelPlay? TrackLevelPlay
	{
		get
		{
			ITrackTarget? trackTarget = TrackTarget;
			ITrackType obj = ((trackTarget != null) ? trackTarget.TrackType : null);
			return (ITrackLevelPlay?)(object)((obj is ITrackLevelPlay) ? obj : null);
		}
	}

	protected LogicNodeBase(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		Config = (ILogicBtNode?)(object)((nodeConfig is ILogicBtNode) ? nodeConfig : null);
		ILogicBtNode? config = Config;
		object trackTarget;
		if (config == null)
		{
			trackTarget = null;
		}
		else
		{
			IQuestScheduleConfig uIConfig = config.UIConfig;
			trackTarget = ((uIConfig != null) ? uIConfig.TrackTarget : null);
		}
		TrackTarget = (ITrackTarget?)trackTarget;
		return true;
	}

	protected override void OnNodeActive()
	{
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Invalid comparison between Unknown and I4
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Invalid comparison between Unknown and I4
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected I4, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		ILogicBtNode config = Config;
		if (config.DisableSceneMusic != null)
		{
			GameAudioController.Instance.AddSceneMusicMuteReason(GetSceneMusicMuteReason(TreeIncId, NodeId));
		}
		int valueOrDefault = config.DungeonId.GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			Blackboard.DungeonId = valueOrDefault;
			Blackboard.ChangeDungeonIdNodeId = InnerNodeId;
		}
		if (config.DisableOnline == true)
		{
			DisableOnline(disable: true);
		}
		if (config.DisableTrackAnim != null && LevelGeneralController.Instance.CheckConditionNew(config.DisableTrackAnim.Condition, null, Context))
		{
			Blackboard?.AddTag(EBehaviorTreeTag.SkipMissionPanelAnim, NodeId.ToString());
		}
		if (config.DisableSkeletalAnimationCheck == true)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.Animation.AnimSeqSkeletonCheck false", (APlayerController)null);
		}
		if (config.ForceClosedRestriction != null)
		{
			Blackboard?.AddTag(EBehaviorTreeTag.ForceClosedRestriction, NodeId.ToString());
		}
		if (Config.LogicProgramSpecialProcess != null)
		{
			ClientSpecialProcess(isFromActive: true);
		}
		if (CustomUiConfig != null)
		{
			AddTag(EBehaviorTreeTag.CanShow);
		}
		IInformationViewType silentAreaInfoViewConfig = SilentAreaInfoViewConfig;
		if (silentAreaInfoViewConfig != null)
		{
			Blackboard?.AddSilentShowInfo(NodeId, silentAreaInfoViewConfig);
		}
		ITrackAreaText modifyTrackAreaTextConfig = ModifyTrackAreaTextConfig;
		if (modifyTrackAreaTextConfig != null)
		{
			Blackboard?.AddModifyTrackAreaConfig(NodeId, modifyTrackAreaTextConfig);
		}
		if (config.CompositeTrackViewMode.HasValue)
		{
			Blackboard.TrackViewModel = config.CompositeTrackViewMode.Value;
			AddTrackViewMode = true;
		}
		if ((int)BtType == 1 || (int)BtType == 5)
		{
			QuestNewModel instance = QuestNewModel.Instance;
			if (!string.IsNullOrEmpty(config.TidQuestAliasName) && !string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(config.TidQuestAliasName)))
			{
				instance.SetQuestStageName(TreeConfigId, config.TidQuestAliasName);
			}
			if (!string.IsNullOrEmpty(config.TidQuestAliasDesc) && !string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(config.TidQuestAliasDesc)))
			{
				instance.SetQuestStageDesc(TreeConfigId, config.TidQuestAliasDesc);
			}
			IQuestRewardConfig rewardConfig = config.RewardConfig;
			int num = ((rewardConfig != null) ? rewardConfig.RewardId : 0);
			if (num != 0)
			{
				instance.SetQuestStageReward(TreeConfigId, num);
			}
		}
		ILogicBtNode? config2 = Config;
		if (((config2 != null) ? config2.SpecialGamePlayConfig : null) != null)
		{
			ESpecialGamePlayConfigType type = Config.SpecialGamePlayConfig.Type;
			switch ((int)type)
			{
			case 0:
				SneakController.Instance.StartSneaking();
				break;
			case 1:
				FreezeOnSightController.Instance.OpenFreezeOnSightGameplay();
				break;
			case 2:
				FirstPersonTurretController.Instance.Start(Context);
				break;
			case 3:
				EavesdropController.Instance.StartEavesdrop((IEavesdropGamePlayConfig)Config.SpecialGamePlayConfig);
				break;
			default:
				Log.Instance.Error((ELogModule)83, (ELogAuthor)32, "未知特殊玩法类型", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
				break;
			}
		}
		ILogicBtNode? config3 = Config;
		if (((config3 != null) ? config3.SaveConfig : null) != null)
		{
			Blackboard.RollbackPoint = NodeId;
		}
		ITrackLevelPlay trackLevelPlay = TrackLevelPlay;
		if (trackLevelPlay != null)
		{
			GeneralLogicTreeModel.Instance.AddLevelPlayTrackBinding(NodeId, TreeIncId, trackLevelPlay.LevelPlayId);
			Blackboard?.AddTag(EBehaviorTreeTag.BindingLevelPlayTrack, NodeId.ToString());
		}
		ILogicBtNode? config4 = Config;
		if (((config4 != null) ? config4.DisableSystemPrompt : null) != null && Config.DisableSystemPrompt.Count != 0)
		{
			HandleDisableSystemPrompt(isDisable: true);
		}
	}

	protected override void OnNodeDeActive(bool success)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected I4, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		RemoveTag(EBehaviorTreeTag.CanShow);
		Blackboard?.RemoveTag(EBehaviorTreeTag.SkipMissionPanelAnim, NodeId.ToString());
		if (SilentAreaInfoViewConfig != null)
		{
			Blackboard?.RemoveSilentShowInfo(NodeId);
		}
		if (ModifyTrackAreaTextConfig != null)
		{
			Blackboard?.RemoveModifyTrackAreaConfig(NodeId);
		}
		if ((int)BtType == 1 || (int)BtType == 5)
		{
			QuestNewModel instance = QuestNewModel.Instance;
			if (!string.IsNullOrEmpty(Config.TidQuestAliasName) && !string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(Config.TidQuestAliasName)))
			{
				instance.SetQuestStageName(TreeConfigId, "");
			}
			if (!string.IsNullOrEmpty(Config.TidQuestAliasDesc) && !string.IsNullOrEmpty(PublicUtil.Instance.GetConfigTextByKey(Config.TidQuestAliasDesc)))
			{
				instance.SetQuestStageDesc(TreeConfigId, "");
			}
			IQuestRewardConfig rewardConfig = Config.RewardConfig;
			if (rewardConfig != null && rewardConfig.RewardId != 0)
			{
				instance.SetQuestStageReward(TreeConfigId, 0);
			}
		}
		if (AddTrackViewMode)
		{
			Blackboard.TrackViewModel = (ETrackViewMode)0;
		}
		if (Config.DungeonId.GetValueOrDefault() != 0)
		{
			if (Blackboard.ChangeDungeonIdNodeId != 0)
			{
				if (Blackboard.ChangeDungeonIdNodeId == InnerNodeId)
				{
					Blackboard.DungeonId = 0;
					Blackboard.ChangeDungeonIdNodeId = 0;
				}
			}
			else
			{
				Blackboard.DungeonId = 0;
			}
		}
		ILogicBtNode? config = Config;
		if (((config != null) ? config.SpecialGamePlayConfig : null) != null)
		{
			ESpecialGamePlayConfigType type = Config.SpecialGamePlayConfig.Type;
			switch ((int)type)
			{
			case 0:
				SneakController.Instance.EndSneaking();
				break;
			case 1:
				FreezeOnSightController.Instance.CloseFreezeOnSightGameplay();
				break;
			case 2:
				FirstPersonTurretController.Instance.End();
				break;
			case 3:
				EavesdropController.Instance.EndEavesdrop();
				break;
			default:
				Log.Instance.Error((ELogModule)83, (ELogAuthor)32, "未知特殊玩法类型", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
				break;
			}
		}
		if (Config.DisableOnline == true)
		{
			DisableOnline(disable: false);
		}
		if (Config.DisableSkeletalAnimationCheck == true)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.Animation.AnimSeqSkeletonCheck true", (APlayerController)null);
		}
		if (Config.LogicProgramSpecialProcess != null)
		{
			ClientSpecialProcess(isFromActive: false);
		}
		ITrackLevelPlay trackLevelPlay = TrackLevelPlay;
		if (trackLevelPlay != null)
		{
			GeneralLogicTreeModel.Instance.RemoveLevelPlayTrackBinding(TreeIncId, trackLevelPlay.LevelPlayId);
			Blackboard?.RemoveTag(EBehaviorTreeTag.BindingLevelPlayTrack, NodeId.ToString());
		}
		ILogicBtNode? config2 = Config;
		if (((config2 != null) ? config2.DisableSystemPrompt : null) != null && Config.DisableSystemPrompt.Count != 0)
		{
			HandleDisableSystemPrompt(isDisable: false);
		}
		if (Config.ForceClosedRestriction != null)
		{
			Blackboard?.RemoveTag(EBehaviorTreeTag.ForceClosedRestriction, NodeId.ToString());
		}
		IDisableSceneMusic disableSceneMusic = Config.DisableSceneMusic;
		if (disableSceneMusic != null)
		{
			GameAudioController.Instance.RemoveSceneMusicMuteReason(GetSceneMusicMuteReason(TreeIncId, NodeId), disableSceneMusic.EndDelayTime.GetValueOrDefault() * 1000f);
		}
		base.OnNodeDeActive(success);
	}

	public static string GetSceneMusicMuteReason(long treeIncId, int nodeId)
	{
		return $"LogicNode:{treeIncId}:{nodeId}";
	}

	private void ClientSpecialProcess(bool isFromActive)
	{
		foreach (IDisableUro specialProcess in Config.LogicProgramSpecialProcess.SpecialProcessList)
		{
			if (specialProcess == null)
			{
				continue;
			}
			IDisableUro val = specialProcess;
			foreach (int entityId in val.EntityIds)
			{
				WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(entityId)?.Entity;
				if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
				{
					if (isFromActive)
					{
						AnimController.Instance.CacheForceDisableAnimOptimization(entityId);
					}
					continue;
				}
				BaseAnimationComponent component = ((Entity)worldEntity).GetComponent<BaseAnimationComponent>();
				if (isFromActive)
				{
					component?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Plot, enableAutoCancel: false);
				}
				else
				{
					component?.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.Plot);
				}
			}
		}
		if (!isFromActive)
		{
			AnimController.Instance.ClearForceDisableAnimOptimizationCache();
		}
	}

	private void DisableOnline(bool disable)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		BtType btType = BtType;
		if ((int)btType != 1)
		{
			if ((int)btType == 2)
			{
				OnlineModel.Instance.DisableOnline(EDisableOnlineType.NonOnlinePlay, disable, TreeConfigId, NodeId);
			}
		}
		else
		{
			OnlineModel.Instance.DisableOnline(EDisableOnlineType.NonOnlineQuest, disable, TreeConfigId, NodeId);
		}
	}

	private void HandleDisableSystemPrompt(bool isDisable)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		foreach (IAreaNameSystemPrompt item in Config.DisableSystemPrompt)
		{
			if ((int)((ISystemPromptType)item).Type == 0)
			{
				AreaModel.Instance.SetEnableAreaNamePrompt(isDisable);
			}
		}
	}
}
