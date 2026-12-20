using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GameCtxPb : IMessage<GameCtxPb>, IMessage, IEquatable<GameCtxPb>, IDeepCloneable<GameCtxPb>, IBufferMessage
{
	public enum CtxInfoOneofCase
	{
		None = 0,
		BehaviorTree = 2,
		Entity = 3,
		NormalInteract = 4,
		DynamicInteract = 5,
		RandomInteract = 6,
		StateChangeAction = 7,
		EntityGroupAction = 8,
		EntityTrigger = 9,
		EntityLeaveTriggerCtx = 10,
		EntityDestructible = 11,
		EntityTimelineTrack = 12,
		LevelPlayOpenAction = 13,
		LevelPlayRewardAction = 14,
		QuestActiveAction = 15,
		QuestAcceptAction = 16,
		QuestFinishAction = 17,
		ChildQuestNodeEnterAction = 18,
		ChildQuestNodeFinishAction = 19,
		SuccessNodeAction = 20,
		FailedNodeAction = 21,
		CompositionEnterAction = 22,
		EntityConditionListeningAction = 23,
		PlayFlowChildQuestNode = 24,
		HandInItemChildQuestNode = 25,
		DoInteractChildQuestNode = 26,
		ActionGroupNodeAction = 27,
		ExploreSkillPullGiantAction = 28,
		LevelPlay = 29,
		GmLevelAction = 30,
		LifeCycleCreateAction = 31,
		LifeCycleDestroyAction = 32,
		FlowAction = 33,
		DailyQuestTerminateAction = 34,
		EntityBeamReceiveAction = 35,
		EntityGroupFailureAction = 36,
		StateChangeConditionAction = 37,
		FlowStartTeleport = 38,
		LeaveInstEscAction = 39,
		TrampleActive = 40,
		TrampleDeActive = 41,
		RenjuCompleteAction = 42,
		JigsawFoundationMatchedAction = 43,
		JigsawFoundationUnMatchedActionCtx = 44,
		HookLockPointAction = 45,
		ClientTriggerAction = 46,
		ExploreSkillCustomAction = 47,
		JigsawFoundationMatchedConditionAction = 48,
		LevelPlayDestroyAction = 49,
		TemplateSpawnerAction = 50,
		QuestDestroyAction = 51,
		CompositionConditionEnterAction = 52,
		TargetGearHitPartCtxAction = 53,
		GlobalFix = 54,
		StuckCheckCtxPb = 55,
		AfterConditionActionCtxPb = 56,
		MotorSliderCtxPb = 58,
		RollBlockGamePlayActionCtxPb = 59,
		TransferCtxPb = 60,
		DynamicEntityRewardCtxPb = 61,
		BeamCastHitPlayerActionCtxPb = 62,
		ExploreSkillAction = 63,
		PollutionRangeAction = 64,
		EntityQuickHackSkillAction = 65,
		RecallQuestActiveAction = 66,
		RecallQuestAcceptAction = 67,
		RecallQuestFinishAction = 68,
		RecallQuestDestroyAction = 69,
		EdDebugEnterAction = 3401,
		CasketTrigger = 3501,
		FoundationOperateAction = 3502,
		TargetGearActionByHitTypeAction = 3701,
		LongPressInteractActionCtxPb = 3702,
		FollowShooterInteractPointAction = 4001,
		ExploreSkillActionGroup = 4002
	}

	private UnknownFieldSet _unknownFields;

	public const int CtxTypeFieldNumber = 1;

	private GameCtxType ctxType_;

	public const int BehaviorTreeFieldNumber = 2;

	public const int EntityFieldNumber = 3;

	public const int NormalInteractFieldNumber = 4;

	public const int DynamicInteractFieldNumber = 5;

	public const int RandomInteractFieldNumber = 6;

	public const int StateChangeActionFieldNumber = 7;

	public const int EntityGroupActionFieldNumber = 8;

	public const int EntityTriggerFieldNumber = 9;

	public const int EntityLeaveTriggerCtxFieldNumber = 10;

	public const int EntityDestructibleFieldNumber = 11;

	public const int EntityTimelineTrackFieldNumber = 12;

	public const int LevelPlayOpenActionFieldNumber = 13;

	public const int LevelPlayRewardActionFieldNumber = 14;

	public const int QuestActiveActionFieldNumber = 15;

	public const int QuestAcceptActionFieldNumber = 16;

	public const int QuestFinishActionFieldNumber = 17;

	public const int ChildQuestNodeEnterActionFieldNumber = 18;

	public const int ChildQuestNodeFinishActionFieldNumber = 19;

	public const int SuccessNodeActionFieldNumber = 20;

	public const int FailedNodeActionFieldNumber = 21;

	public const int CompositionEnterActionFieldNumber = 22;

	public const int EntityConditionListeningActionFieldNumber = 23;

	public const int PlayFlowChildQuestNodeFieldNumber = 24;

	public const int HandInItemChildQuestNodeFieldNumber = 25;

	public const int DoInteractChildQuestNodeFieldNumber = 26;

	public const int ActionGroupNodeActionFieldNumber = 27;

	public const int ExploreSkillPullGiantActionFieldNumber = 28;

	public const int LevelPlayFieldNumber = 29;

	public const int GmLevelActionFieldNumber = 30;

	public const int LifeCycleCreateActionFieldNumber = 31;

	public const int LifeCycleDestroyActionFieldNumber = 32;

	public const int FlowActionFieldNumber = 33;

	public const int DailyQuestTerminateActionFieldNumber = 34;

	public const int EntityBeamReceiveActionFieldNumber = 35;

	public const int EntityGroupFailureActionFieldNumber = 36;

	public const int StateChangeConditionActionFieldNumber = 37;

	public const int FlowStartTeleportFieldNumber = 38;

	public const int LeaveInstEscActionFieldNumber = 39;

	public const int TrampleActiveFieldNumber = 40;

	public const int TrampleDeActiveFieldNumber = 41;

	public const int RenjuCompleteActionFieldNumber = 42;

	public const int JigsawFoundationMatchedActionFieldNumber = 43;

	public const int JigsawFoundationUnMatchedActionCtxFieldNumber = 44;

	public const int HookLockPointActionFieldNumber = 45;

	public const int ClientTriggerActionFieldNumber = 46;

	public const int ExploreSkillCustomActionFieldNumber = 47;

	public const int JigsawFoundationMatchedConditionActionFieldNumber = 48;

	public const int LevelPlayDestroyActionFieldNumber = 49;

	public const int TemplateSpawnerActionFieldNumber = 50;

	public const int QuestDestroyActionFieldNumber = 51;

	public const int CompositionConditionEnterActionFieldNumber = 52;

	public const int TargetGearHitPartCtxActionFieldNumber = 53;

	public const int GlobalFixFieldNumber = 54;

	public const int StuckCheckCtxPbFieldNumber = 55;

	public const int AfterConditionActionCtxPbFieldNumber = 56;

	public const int MotorSliderCtxPbFieldNumber = 58;

	public const int RollBlockGamePlayActionCtxPbFieldNumber = 59;

	public const int TransferCtxPbFieldNumber = 60;

	public const int DynamicEntityRewardCtxPbFieldNumber = 61;

	public const int BeamCastHitPlayerActionCtxPbFieldNumber = 62;

	public const int ExploreSkillActionFieldNumber = 63;

	public const int PollutionRangeActionFieldNumber = 64;

	public const int EntityQuickHackSkillActionFieldNumber = 65;

	public const int RecallQuestActiveActionFieldNumber = 66;

	public const int RecallQuestAcceptActionFieldNumber = 67;

	public const int RecallQuestFinishActionFieldNumber = 68;

	public const int RecallQuestDestroyActionFieldNumber = 69;

	public const int EdDebugEnterActionFieldNumber = 3401;

	public const int CasketTriggerFieldNumber = 3501;

	public const int FoundationOperateActionFieldNumber = 3502;

	public const int TargetGearActionByHitTypeActionFieldNumber = 3701;

	public const int LongPressInteractActionCtxPbFieldNumber = 3702;

	public const int FollowShooterInteractPointActionFieldNumber = 4001;

	public const int ExploreSkillActionGroupFieldNumber = 4002;

	private object ctxInfo_;

	private CtxInfoOneofCase ctxInfoCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxType CtxType
	{
		get
		{
			return ctxType_;
		}
		set
		{
			ctxType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeCtxPb BehaviorTree
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.BehaviorTree)
			{
				return null;
			}
			return (BehaviorTreeCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.BehaviorTree : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCtxPb Entity
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.Entity)
			{
				return null;
			}
			return (EntityCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.Entity : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalInteractCtxPb NormalInteract
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.NormalInteract)
			{
				return null;
			}
			return (NormalInteractCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.NormalInteract : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicInteractCtxPb DynamicInteract
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.DynamicInteract)
			{
				return null;
			}
			return (DynamicInteractCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.DynamicInteract : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RandomInteractCtxPb RandomInteract
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RandomInteract)
			{
				return null;
			}
			return (RandomInteractCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RandomInteract : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StateChangeActionCtxPb StateChangeAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.StateChangeAction)
			{
				return null;
			}
			return (StateChangeActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.StateChangeAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityGroupActionCtxPb EntityGroupAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityGroupAction)
			{
				return null;
			}
			return (EntityGroupActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityGroupAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityTriggerCtxPb EntityTrigger
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityTrigger)
			{
				return null;
			}
			return (EntityTriggerCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityTrigger : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLeaveTriggerCtxPb EntityLeaveTriggerCtx
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityLeaveTriggerCtx)
			{
				return null;
			}
			return (EntityLeaveTriggerCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityLeaveTriggerCtx : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityDestructibleCtxPb EntityDestructible
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityDestructible)
			{
				return null;
			}
			return (EntityDestructibleCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityDestructible : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityTimelineTrackCtxPb EntityTimelineTrack
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityTimelineTrack)
			{
				return null;
			}
			return (EntityTimelineTrackCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityTimelineTrack : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayOpenActionCtxPb LevelPlayOpenAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LevelPlayOpenAction)
			{
				return null;
			}
			return (LevelPlayOpenActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LevelPlayOpenAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayRewardActionCtxPb LevelPlayRewardAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LevelPlayRewardAction)
			{
				return null;
			}
			return (LevelPlayRewardActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LevelPlayRewardAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestActiveActionCtxPb QuestActiveAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.QuestActiveAction)
			{
				return null;
			}
			return (QuestActiveActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.QuestActiveAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestAcceptActionCtxPb QuestAcceptAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.QuestAcceptAction)
			{
				return null;
			}
			return (QuestAcceptActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.QuestAcceptAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestFinishActionCtxPb QuestFinishAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.QuestFinishAction)
			{
				return null;
			}
			return (QuestFinishActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.QuestFinishAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeEnterActionCtxPb ChildQuestNodeEnterAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ChildQuestNodeEnterAction)
			{
				return null;
			}
			return (ChildQuestNodeEnterActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ChildQuestNodeEnterAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeFinishActionCtxPb ChildQuestNodeFinishAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ChildQuestNodeFinishAction)
			{
				return null;
			}
			return (ChildQuestNodeFinishActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ChildQuestNodeFinishAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SuccessNodeActionCtxPb SuccessNodeAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.SuccessNodeAction)
			{
				return null;
			}
			return (SuccessNodeActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.SuccessNodeAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailedNodeActionCtxPb FailedNodeAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.FailedNodeAction)
			{
				return null;
			}
			return (FailedNodeActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.FailedNodeAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CompositionEnterActionCtxPb CompositionEnterAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.CompositionEnterAction)
			{
				return null;
			}
			return (CompositionEnterActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.CompositionEnterAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityConditionListeningActionCtxPb EntityConditionListeningAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityConditionListeningAction)
			{
				return null;
			}
			return (EntityConditionListeningActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityConditionListeningAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayFlowChildQuestNodeCtxPb PlayFlowChildQuestNode
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.PlayFlowChildQuestNode)
			{
				return null;
			}
			return (PlayFlowChildQuestNodeCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.PlayFlowChildQuestNode : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HandInItemChildQuestNodeCtxPb HandInItemChildQuestNode
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.HandInItemChildQuestNode)
			{
				return null;
			}
			return (HandInItemChildQuestNodeCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.HandInItemChildQuestNode : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DoInteractChildQuestNodeCtxPb DoInteractChildQuestNode
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.DoInteractChildQuestNode)
			{
				return null;
			}
			return (DoInteractChildQuestNodeCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.DoInteractChildQuestNode : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionGroupNodeActionCtxPb ActionGroupNodeAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ActionGroupNodeAction)
			{
				return null;
			}
			return (ActionGroupNodeActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ActionGroupNodeAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillPullGiantCtxPb ExploreSkillPullGiantAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ExploreSkillPullGiantAction)
			{
				return null;
			}
			return (ExploreSkillPullGiantCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ExploreSkillPullGiantAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayCtxPb LevelPlay
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LevelPlay)
			{
				return null;
			}
			return (LevelPlayCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LevelPlay : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmLevelActionCtxPb GmLevelAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.GmLevelAction)
			{
				return null;
			}
			return (GmLevelActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.GmLevelAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemLifeCycleComponentCreateCtxPb LifeCycleCreateAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LifeCycleCreateAction)
			{
				return null;
			}
			return (SceneItemLifeCycleComponentCreateCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LifeCycleCreateAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemLifeCycleComponentDestroyCtxPb LifeCycleDestroyAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LifeCycleDestroyAction)
			{
				return null;
			}
			return (SceneItemLifeCycleComponentDestroyCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LifeCycleDestroyAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowActionCtxPb FlowAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.FlowAction)
			{
				return null;
			}
			return (FlowActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.FlowAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestTerminateActionCtxPb DailyQuestTerminateAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.DailyQuestTerminateAction)
			{
				return null;
			}
			return (DailyQuestTerminateActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.DailyQuestTerminateAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBeamReceiveCtxPb EntityBeamReceiveAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityBeamReceiveAction)
			{
				return null;
			}
			return (EntityBeamReceiveCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityBeamReceiveAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityGroupFailureActionCtxPb EntityGroupFailureAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityGroupFailureAction)
			{
				return null;
			}
			return (EntityGroupFailureActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityGroupFailureAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StateChangeConditionActionCtxPb StateChangeConditionAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.StateChangeConditionAction)
			{
				return null;
			}
			return (StateChangeConditionActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.StateChangeConditionAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowStartTeleportCtxPb FlowStartTeleport
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.FlowStartTeleport)
			{
				return null;
			}
			return (FlowStartTeleportCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.FlowStartTeleport : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveInstEscActionCtxPb LeaveInstEscAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LeaveInstEscAction)
			{
				return null;
			}
			return (LeaveInstEscActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LeaveInstEscAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrampleActiveCtxPb TrampleActive
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.TrampleActive)
			{
				return null;
			}
			return (TrampleActiveCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.TrampleActive : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrampleDeActiveCtxPb TrampleDeActive
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.TrampleDeActive)
			{
				return null;
			}
			return (TrampleDeActiveCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.TrampleDeActive : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenjuCompleteActionCtxPb RenjuCompleteAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RenjuCompleteAction)
			{
				return null;
			}
			return (RenjuCompleteActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RenjuCompleteAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JigsawFoundationMatchedActionCtxPb JigsawFoundationMatchedAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.JigsawFoundationMatchedAction)
			{
				return null;
			}
			return (JigsawFoundationMatchedActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.JigsawFoundationMatchedAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JigsawFoundationUnMatchedActionCtxPb JigsawFoundationUnMatchedActionCtx
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx)
			{
				return null;
			}
			return (JigsawFoundationUnMatchedActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockPointActionCtxPb HookLockPointAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.HookLockPointAction)
			{
				return null;
			}
			return (HookLockPointActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.HookLockPointAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientTriggerActionCtxPb ClientTriggerAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ClientTriggerAction)
			{
				return null;
			}
			return (ClientTriggerActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ClientTriggerAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillCustomCtxPb ExploreSkillCustomAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ExploreSkillCustomAction)
			{
				return null;
			}
			return (ExploreSkillCustomCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ExploreSkillCustomAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JigsawFoundationMatchedConditionActionCtxPb JigsawFoundationMatchedConditionAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.JigsawFoundationMatchedConditionAction)
			{
				return null;
			}
			return (JigsawFoundationMatchedConditionActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.JigsawFoundationMatchedConditionAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayDestroyActionCtxPb LevelPlayDestroyAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LevelPlayDestroyAction)
			{
				return null;
			}
			return (LevelPlayDestroyActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LevelPlayDestroyAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemplateSpawnerActionCtxPb TemplateSpawnerAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.TemplateSpawnerAction)
			{
				return null;
			}
			return (TemplateSpawnerActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.TemplateSpawnerAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestDestroyActionCtxPb QuestDestroyAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.QuestDestroyAction)
			{
				return null;
			}
			return (QuestDestroyActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.QuestDestroyAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CompositionConditionEnterActionCtxPb CompositionConditionEnterAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.CompositionConditionEnterAction)
			{
				return null;
			}
			return (CompositionConditionEnterActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.CompositionConditionEnterAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetGearHitPartCtxPb TargetGearHitPartCtxAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.TargetGearHitPartCtxAction)
			{
				return null;
			}
			return (TargetGearHitPartCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.TargetGearHitPartCtxAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlobalFixCtxPb GlobalFix
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.GlobalFix)
			{
				return null;
			}
			return (GlobalFixCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.GlobalFix : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StuckCheckCtxPb StuckCheckCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.StuckCheckCtxPb)
			{
				return null;
			}
			return (StuckCheckCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.StuckCheckCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAfterConditionActionCtxPb AfterConditionActionCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.AfterConditionActionCtxPb)
			{
				return null;
			}
			return (EntityAfterConditionActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.AfterConditionActionCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSliderCtxPb MotorSliderCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.MotorSliderCtxPb)
			{
				return null;
			}
			return (MotorSliderCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.MotorSliderCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockGamePlayActionCtxPb RollBlockGamePlayActionCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RollBlockGamePlayActionCtxPb)
			{
				return null;
			}
			return (RollBlockGamePlayActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RollBlockGamePlayActionCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransferCtxPb TransferCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.TransferCtxPb)
			{
				return null;
			}
			return (TransferCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.TransferCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicEntityRewardCtxPb DynamicEntityRewardCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.DynamicEntityRewardCtxPb)
			{
				return null;
			}
			return (DynamicEntityRewardCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.DynamicEntityRewardCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeamCastHitPlayerActionCtxPb BeamCastHitPlayerActionCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb)
			{
				return null;
			}
			return (BeamCastHitPlayerActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillActionCtxPb ExploreSkillAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ExploreSkillAction)
			{
				return null;
			}
			return (ExploreSkillActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ExploreSkillAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayEnterOrExitPollutionRangeCtxPb PollutionRangeAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.PollutionRangeAction)
			{
				return null;
			}
			return (PlayEnterOrExitPollutionRangeCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.PollutionRangeAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityQuickHackSkillCtxPb EntityQuickHackSkillAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EntityQuickHackSkillAction)
			{
				return null;
			}
			return (EntityQuickHackSkillCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EntityQuickHackSkillAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestActiveActionCtxPb RecallQuestActiveAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RecallQuestActiveAction)
			{
				return null;
			}
			return (RecallQuestActiveActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RecallQuestActiveAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestAcceptActionCtxPb RecallQuestAcceptAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RecallQuestAcceptAction)
			{
				return null;
			}
			return (RecallQuestAcceptActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RecallQuestAcceptAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionCtxPb RecallQuestFinishAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RecallQuestFinishAction)
			{
				return null;
			}
			return (RecallQuestFinishActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RecallQuestFinishAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestDestroyActionCtxPb RecallQuestDestroyAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.RecallQuestDestroyAction)
			{
				return null;
			}
			return (RecallQuestDestroyActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.RecallQuestDestroyAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdDebugEnterActionCtxPb EdDebugEnterAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.EdDebugEnterAction)
			{
				return null;
			}
			return (EdDebugEnterActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.EdDebugEnterAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CasketTriggerCtxPb CasketTrigger
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.CasketTrigger)
			{
				return null;
			}
			return (CasketTriggerCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.CasketTrigger : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationOperateActionCtxPb FoundationOperateAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.FoundationOperateAction)
			{
				return null;
			}
			return (FoundationOperateActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.FoundationOperateAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetGearActionByHitTypeCtxPb TargetGearActionByHitTypeAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.TargetGearActionByHitTypeAction)
			{
				return null;
			}
			return (TargetGearActionByHitTypeCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.TargetGearActionByHitTypeAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongPressInteractActionCtxPb LongPressInteractActionCtxPb
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.LongPressInteractActionCtxPb)
			{
				return null;
			}
			return (LongPressInteractActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.LongPressInteractActionCtxPb : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointActionCtxPb FollowShooterInteractPointAction
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.FollowShooterInteractPointAction)
			{
				return null;
			}
			return (FollowShooterInteractPointActionCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.FollowShooterInteractPointAction : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillActionGroupCtxPb ExploreSkillActionGroup
	{
		get
		{
			if (ctxInfoCase_ != CtxInfoOneofCase.ExploreSkillActionGroup)
			{
				return null;
			}
			return (ExploreSkillActionGroupCtxPb)ctxInfo_;
		}
		set
		{
			ctxInfo_ = value;
			ctxInfoCase_ = ((value != null) ? CtxInfoOneofCase.ExploreSkillActionGroup : CtxInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CtxInfoOneofCase CtxInfoCase => ctxInfoCase_;

	public static GameCtxPb Create()
	{
		return new GameCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb(GameCtxPb other)
		: this()
	{
		ctxType_ = other.ctxType_;
		switch (other.CtxInfoCase)
		{
		case CtxInfoOneofCase.BehaviorTree:
			BehaviorTree = other.BehaviorTree.Clone();
			break;
		case CtxInfoOneofCase.Entity:
			Entity = other.Entity.Clone();
			break;
		case CtxInfoOneofCase.NormalInteract:
			NormalInteract = other.NormalInteract.Clone();
			break;
		case CtxInfoOneofCase.DynamicInteract:
			DynamicInteract = other.DynamicInteract.Clone();
			break;
		case CtxInfoOneofCase.RandomInteract:
			RandomInteract = other.RandomInteract.Clone();
			break;
		case CtxInfoOneofCase.StateChangeAction:
			StateChangeAction = other.StateChangeAction.Clone();
			break;
		case CtxInfoOneofCase.EntityGroupAction:
			EntityGroupAction = other.EntityGroupAction.Clone();
			break;
		case CtxInfoOneofCase.EntityTrigger:
			EntityTrigger = other.EntityTrigger.Clone();
			break;
		case CtxInfoOneofCase.EntityLeaveTriggerCtx:
			EntityLeaveTriggerCtx = other.EntityLeaveTriggerCtx.Clone();
			break;
		case CtxInfoOneofCase.EntityDestructible:
			EntityDestructible = other.EntityDestructible.Clone();
			break;
		case CtxInfoOneofCase.EntityTimelineTrack:
			EntityTimelineTrack = other.EntityTimelineTrack.Clone();
			break;
		case CtxInfoOneofCase.LevelPlayOpenAction:
			LevelPlayOpenAction = other.LevelPlayOpenAction.Clone();
			break;
		case CtxInfoOneofCase.LevelPlayRewardAction:
			LevelPlayRewardAction = other.LevelPlayRewardAction.Clone();
			break;
		case CtxInfoOneofCase.QuestActiveAction:
			QuestActiveAction = other.QuestActiveAction.Clone();
			break;
		case CtxInfoOneofCase.QuestAcceptAction:
			QuestAcceptAction = other.QuestAcceptAction.Clone();
			break;
		case CtxInfoOneofCase.QuestFinishAction:
			QuestFinishAction = other.QuestFinishAction.Clone();
			break;
		case CtxInfoOneofCase.ChildQuestNodeEnterAction:
			ChildQuestNodeEnterAction = other.ChildQuestNodeEnterAction.Clone();
			break;
		case CtxInfoOneofCase.ChildQuestNodeFinishAction:
			ChildQuestNodeFinishAction = other.ChildQuestNodeFinishAction.Clone();
			break;
		case CtxInfoOneofCase.SuccessNodeAction:
			SuccessNodeAction = other.SuccessNodeAction.Clone();
			break;
		case CtxInfoOneofCase.FailedNodeAction:
			FailedNodeAction = other.FailedNodeAction.Clone();
			break;
		case CtxInfoOneofCase.CompositionEnterAction:
			CompositionEnterAction = other.CompositionEnterAction.Clone();
			break;
		case CtxInfoOneofCase.EntityConditionListeningAction:
			EntityConditionListeningAction = other.EntityConditionListeningAction.Clone();
			break;
		case CtxInfoOneofCase.PlayFlowChildQuestNode:
			PlayFlowChildQuestNode = other.PlayFlowChildQuestNode.Clone();
			break;
		case CtxInfoOneofCase.HandInItemChildQuestNode:
			HandInItemChildQuestNode = other.HandInItemChildQuestNode.Clone();
			break;
		case CtxInfoOneofCase.DoInteractChildQuestNode:
			DoInteractChildQuestNode = other.DoInteractChildQuestNode.Clone();
			break;
		case CtxInfoOneofCase.ActionGroupNodeAction:
			ActionGroupNodeAction = other.ActionGroupNodeAction.Clone();
			break;
		case CtxInfoOneofCase.ExploreSkillPullGiantAction:
			ExploreSkillPullGiantAction = other.ExploreSkillPullGiantAction.Clone();
			break;
		case CtxInfoOneofCase.LevelPlay:
			LevelPlay = other.LevelPlay.Clone();
			break;
		case CtxInfoOneofCase.GmLevelAction:
			GmLevelAction = other.GmLevelAction.Clone();
			break;
		case CtxInfoOneofCase.LifeCycleCreateAction:
			LifeCycleCreateAction = other.LifeCycleCreateAction.Clone();
			break;
		case CtxInfoOneofCase.LifeCycleDestroyAction:
			LifeCycleDestroyAction = other.LifeCycleDestroyAction.Clone();
			break;
		case CtxInfoOneofCase.FlowAction:
			FlowAction = other.FlowAction.Clone();
			break;
		case CtxInfoOneofCase.DailyQuestTerminateAction:
			DailyQuestTerminateAction = other.DailyQuestTerminateAction.Clone();
			break;
		case CtxInfoOneofCase.EntityBeamReceiveAction:
			EntityBeamReceiveAction = other.EntityBeamReceiveAction.Clone();
			break;
		case CtxInfoOneofCase.EntityGroupFailureAction:
			EntityGroupFailureAction = other.EntityGroupFailureAction.Clone();
			break;
		case CtxInfoOneofCase.StateChangeConditionAction:
			StateChangeConditionAction = other.StateChangeConditionAction.Clone();
			break;
		case CtxInfoOneofCase.FlowStartTeleport:
			FlowStartTeleport = other.FlowStartTeleport.Clone();
			break;
		case CtxInfoOneofCase.LeaveInstEscAction:
			LeaveInstEscAction = other.LeaveInstEscAction.Clone();
			break;
		case CtxInfoOneofCase.TrampleActive:
			TrampleActive = other.TrampleActive.Clone();
			break;
		case CtxInfoOneofCase.TrampleDeActive:
			TrampleDeActive = other.TrampleDeActive.Clone();
			break;
		case CtxInfoOneofCase.RenjuCompleteAction:
			RenjuCompleteAction = other.RenjuCompleteAction.Clone();
			break;
		case CtxInfoOneofCase.JigsawFoundationMatchedAction:
			JigsawFoundationMatchedAction = other.JigsawFoundationMatchedAction.Clone();
			break;
		case CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx:
			JigsawFoundationUnMatchedActionCtx = other.JigsawFoundationUnMatchedActionCtx.Clone();
			break;
		case CtxInfoOneofCase.HookLockPointAction:
			HookLockPointAction = other.HookLockPointAction.Clone();
			break;
		case CtxInfoOneofCase.ClientTriggerAction:
			ClientTriggerAction = other.ClientTriggerAction.Clone();
			break;
		case CtxInfoOneofCase.ExploreSkillCustomAction:
			ExploreSkillCustomAction = other.ExploreSkillCustomAction.Clone();
			break;
		case CtxInfoOneofCase.JigsawFoundationMatchedConditionAction:
			JigsawFoundationMatchedConditionAction = other.JigsawFoundationMatchedConditionAction.Clone();
			break;
		case CtxInfoOneofCase.LevelPlayDestroyAction:
			LevelPlayDestroyAction = other.LevelPlayDestroyAction.Clone();
			break;
		case CtxInfoOneofCase.TemplateSpawnerAction:
			TemplateSpawnerAction = other.TemplateSpawnerAction.Clone();
			break;
		case CtxInfoOneofCase.QuestDestroyAction:
			QuestDestroyAction = other.QuestDestroyAction.Clone();
			break;
		case CtxInfoOneofCase.CompositionConditionEnterAction:
			CompositionConditionEnterAction = other.CompositionConditionEnterAction.Clone();
			break;
		case CtxInfoOneofCase.TargetGearHitPartCtxAction:
			TargetGearHitPartCtxAction = other.TargetGearHitPartCtxAction.Clone();
			break;
		case CtxInfoOneofCase.GlobalFix:
			GlobalFix = other.GlobalFix.Clone();
			break;
		case CtxInfoOneofCase.StuckCheckCtxPb:
			StuckCheckCtxPb = other.StuckCheckCtxPb.Clone();
			break;
		case CtxInfoOneofCase.AfterConditionActionCtxPb:
			AfterConditionActionCtxPb = other.AfterConditionActionCtxPb.Clone();
			break;
		case CtxInfoOneofCase.MotorSliderCtxPb:
			MotorSliderCtxPb = other.MotorSliderCtxPb.Clone();
			break;
		case CtxInfoOneofCase.RollBlockGamePlayActionCtxPb:
			RollBlockGamePlayActionCtxPb = other.RollBlockGamePlayActionCtxPb.Clone();
			break;
		case CtxInfoOneofCase.TransferCtxPb:
			TransferCtxPb = other.TransferCtxPb.Clone();
			break;
		case CtxInfoOneofCase.DynamicEntityRewardCtxPb:
			DynamicEntityRewardCtxPb = other.DynamicEntityRewardCtxPb.Clone();
			break;
		case CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb:
			BeamCastHitPlayerActionCtxPb = other.BeamCastHitPlayerActionCtxPb.Clone();
			break;
		case CtxInfoOneofCase.ExploreSkillAction:
			ExploreSkillAction = other.ExploreSkillAction.Clone();
			break;
		case CtxInfoOneofCase.PollutionRangeAction:
			PollutionRangeAction = other.PollutionRangeAction.Clone();
			break;
		case CtxInfoOneofCase.EntityQuickHackSkillAction:
			EntityQuickHackSkillAction = other.EntityQuickHackSkillAction.Clone();
			break;
		case CtxInfoOneofCase.RecallQuestActiveAction:
			RecallQuestActiveAction = other.RecallQuestActiveAction.Clone();
			break;
		case CtxInfoOneofCase.RecallQuestAcceptAction:
			RecallQuestAcceptAction = other.RecallQuestAcceptAction.Clone();
			break;
		case CtxInfoOneofCase.RecallQuestFinishAction:
			RecallQuestFinishAction = other.RecallQuestFinishAction.Clone();
			break;
		case CtxInfoOneofCase.RecallQuestDestroyAction:
			RecallQuestDestroyAction = other.RecallQuestDestroyAction.Clone();
			break;
		case CtxInfoOneofCase.EdDebugEnterAction:
			EdDebugEnterAction = other.EdDebugEnterAction.Clone();
			break;
		case CtxInfoOneofCase.CasketTrigger:
			CasketTrigger = other.CasketTrigger.Clone();
			break;
		case CtxInfoOneofCase.FoundationOperateAction:
			FoundationOperateAction = other.FoundationOperateAction.Clone();
			break;
		case CtxInfoOneofCase.TargetGearActionByHitTypeAction:
			TargetGearActionByHitTypeAction = other.TargetGearActionByHitTypeAction.Clone();
			break;
		case CtxInfoOneofCase.LongPressInteractActionCtxPb:
			LongPressInteractActionCtxPb = other.LongPressInteractActionCtxPb.Clone();
			break;
		case CtxInfoOneofCase.FollowShooterInteractPointAction:
			FollowShooterInteractPointAction = other.FollowShooterInteractPointAction.Clone();
			break;
		case CtxInfoOneofCase.ExploreSkillActionGroup:
			ExploreSkillActionGroup = other.ExploreSkillActionGroup.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb Clone()
	{
		return new GameCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCtxInfo()
	{
		ctxInfoCase_ = CtxInfoOneofCase.None;
		ctxInfo_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CtxType != other.CtxType)
		{
			return false;
		}
		if (!object.Equals(BehaviorTree, other.BehaviorTree))
		{
			return false;
		}
		if (!object.Equals(Entity, other.Entity))
		{
			return false;
		}
		if (!object.Equals(NormalInteract, other.NormalInteract))
		{
			return false;
		}
		if (!object.Equals(DynamicInteract, other.DynamicInteract))
		{
			return false;
		}
		if (!object.Equals(RandomInteract, other.RandomInteract))
		{
			return false;
		}
		if (!object.Equals(StateChangeAction, other.StateChangeAction))
		{
			return false;
		}
		if (!object.Equals(EntityGroupAction, other.EntityGroupAction))
		{
			return false;
		}
		if (!object.Equals(EntityTrigger, other.EntityTrigger))
		{
			return false;
		}
		if (!object.Equals(EntityLeaveTriggerCtx, other.EntityLeaveTriggerCtx))
		{
			return false;
		}
		if (!object.Equals(EntityDestructible, other.EntityDestructible))
		{
			return false;
		}
		if (!object.Equals(EntityTimelineTrack, other.EntityTimelineTrack))
		{
			return false;
		}
		if (!object.Equals(LevelPlayOpenAction, other.LevelPlayOpenAction))
		{
			return false;
		}
		if (!object.Equals(LevelPlayRewardAction, other.LevelPlayRewardAction))
		{
			return false;
		}
		if (!object.Equals(QuestActiveAction, other.QuestActiveAction))
		{
			return false;
		}
		if (!object.Equals(QuestAcceptAction, other.QuestAcceptAction))
		{
			return false;
		}
		if (!object.Equals(QuestFinishAction, other.QuestFinishAction))
		{
			return false;
		}
		if (!object.Equals(ChildQuestNodeEnterAction, other.ChildQuestNodeEnterAction))
		{
			return false;
		}
		if (!object.Equals(ChildQuestNodeFinishAction, other.ChildQuestNodeFinishAction))
		{
			return false;
		}
		if (!object.Equals(SuccessNodeAction, other.SuccessNodeAction))
		{
			return false;
		}
		if (!object.Equals(FailedNodeAction, other.FailedNodeAction))
		{
			return false;
		}
		if (!object.Equals(CompositionEnterAction, other.CompositionEnterAction))
		{
			return false;
		}
		if (!object.Equals(EntityConditionListeningAction, other.EntityConditionListeningAction))
		{
			return false;
		}
		if (!object.Equals(PlayFlowChildQuestNode, other.PlayFlowChildQuestNode))
		{
			return false;
		}
		if (!object.Equals(HandInItemChildQuestNode, other.HandInItemChildQuestNode))
		{
			return false;
		}
		if (!object.Equals(DoInteractChildQuestNode, other.DoInteractChildQuestNode))
		{
			return false;
		}
		if (!object.Equals(ActionGroupNodeAction, other.ActionGroupNodeAction))
		{
			return false;
		}
		if (!object.Equals(ExploreSkillPullGiantAction, other.ExploreSkillPullGiantAction))
		{
			return false;
		}
		if (!object.Equals(LevelPlay, other.LevelPlay))
		{
			return false;
		}
		if (!object.Equals(GmLevelAction, other.GmLevelAction))
		{
			return false;
		}
		if (!object.Equals(LifeCycleCreateAction, other.LifeCycleCreateAction))
		{
			return false;
		}
		if (!object.Equals(LifeCycleDestroyAction, other.LifeCycleDestroyAction))
		{
			return false;
		}
		if (!object.Equals(FlowAction, other.FlowAction))
		{
			return false;
		}
		if (!object.Equals(DailyQuestTerminateAction, other.DailyQuestTerminateAction))
		{
			return false;
		}
		if (!object.Equals(EntityBeamReceiveAction, other.EntityBeamReceiveAction))
		{
			return false;
		}
		if (!object.Equals(EntityGroupFailureAction, other.EntityGroupFailureAction))
		{
			return false;
		}
		if (!object.Equals(StateChangeConditionAction, other.StateChangeConditionAction))
		{
			return false;
		}
		if (!object.Equals(FlowStartTeleport, other.FlowStartTeleport))
		{
			return false;
		}
		if (!object.Equals(LeaveInstEscAction, other.LeaveInstEscAction))
		{
			return false;
		}
		if (!object.Equals(TrampleActive, other.TrampleActive))
		{
			return false;
		}
		if (!object.Equals(TrampleDeActive, other.TrampleDeActive))
		{
			return false;
		}
		if (!object.Equals(RenjuCompleteAction, other.RenjuCompleteAction))
		{
			return false;
		}
		if (!object.Equals(JigsawFoundationMatchedAction, other.JigsawFoundationMatchedAction))
		{
			return false;
		}
		if (!object.Equals(JigsawFoundationUnMatchedActionCtx, other.JigsawFoundationUnMatchedActionCtx))
		{
			return false;
		}
		if (!object.Equals(HookLockPointAction, other.HookLockPointAction))
		{
			return false;
		}
		if (!object.Equals(ClientTriggerAction, other.ClientTriggerAction))
		{
			return false;
		}
		if (!object.Equals(ExploreSkillCustomAction, other.ExploreSkillCustomAction))
		{
			return false;
		}
		if (!object.Equals(JigsawFoundationMatchedConditionAction, other.JigsawFoundationMatchedConditionAction))
		{
			return false;
		}
		if (!object.Equals(LevelPlayDestroyAction, other.LevelPlayDestroyAction))
		{
			return false;
		}
		if (!object.Equals(TemplateSpawnerAction, other.TemplateSpawnerAction))
		{
			return false;
		}
		if (!object.Equals(QuestDestroyAction, other.QuestDestroyAction))
		{
			return false;
		}
		if (!object.Equals(CompositionConditionEnterAction, other.CompositionConditionEnterAction))
		{
			return false;
		}
		if (!object.Equals(TargetGearHitPartCtxAction, other.TargetGearHitPartCtxAction))
		{
			return false;
		}
		if (!object.Equals(GlobalFix, other.GlobalFix))
		{
			return false;
		}
		if (!object.Equals(StuckCheckCtxPb, other.StuckCheckCtxPb))
		{
			return false;
		}
		if (!object.Equals(AfterConditionActionCtxPb, other.AfterConditionActionCtxPb))
		{
			return false;
		}
		if (!object.Equals(MotorSliderCtxPb, other.MotorSliderCtxPb))
		{
			return false;
		}
		if (!object.Equals(RollBlockGamePlayActionCtxPb, other.RollBlockGamePlayActionCtxPb))
		{
			return false;
		}
		if (!object.Equals(TransferCtxPb, other.TransferCtxPb))
		{
			return false;
		}
		if (!object.Equals(DynamicEntityRewardCtxPb, other.DynamicEntityRewardCtxPb))
		{
			return false;
		}
		if (!object.Equals(BeamCastHitPlayerActionCtxPb, other.BeamCastHitPlayerActionCtxPb))
		{
			return false;
		}
		if (!object.Equals(ExploreSkillAction, other.ExploreSkillAction))
		{
			return false;
		}
		if (!object.Equals(PollutionRangeAction, other.PollutionRangeAction))
		{
			return false;
		}
		if (!object.Equals(EntityQuickHackSkillAction, other.EntityQuickHackSkillAction))
		{
			return false;
		}
		if (!object.Equals(RecallQuestActiveAction, other.RecallQuestActiveAction))
		{
			return false;
		}
		if (!object.Equals(RecallQuestAcceptAction, other.RecallQuestAcceptAction))
		{
			return false;
		}
		if (!object.Equals(RecallQuestFinishAction, other.RecallQuestFinishAction))
		{
			return false;
		}
		if (!object.Equals(RecallQuestDestroyAction, other.RecallQuestDestroyAction))
		{
			return false;
		}
		if (!object.Equals(EdDebugEnterAction, other.EdDebugEnterAction))
		{
			return false;
		}
		if (!object.Equals(CasketTrigger, other.CasketTrigger))
		{
			return false;
		}
		if (!object.Equals(FoundationOperateAction, other.FoundationOperateAction))
		{
			return false;
		}
		if (!object.Equals(TargetGearActionByHitTypeAction, other.TargetGearActionByHitTypeAction))
		{
			return false;
		}
		if (!object.Equals(LongPressInteractActionCtxPb, other.LongPressInteractActionCtxPb))
		{
			return false;
		}
		if (!object.Equals(FollowShooterInteractPointAction, other.FollowShooterInteractPointAction))
		{
			return false;
		}
		if (!object.Equals(ExploreSkillActionGroup, other.ExploreSkillActionGroup))
		{
			return false;
		}
		if (CtxInfoCase != other.CtxInfoCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CtxType != GameCtxType.BehaviorTree)
		{
			num ^= CtxType.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.BehaviorTree)
		{
			num ^= BehaviorTree.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.Entity)
		{
			num ^= Entity.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.NormalInteract)
		{
			num ^= NormalInteract.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DynamicInteract)
		{
			num ^= DynamicInteract.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RandomInteract)
		{
			num ^= RandomInteract.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeAction)
		{
			num ^= StateChangeAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupAction)
		{
			num ^= EntityGroupAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityTrigger)
		{
			num ^= EntityTrigger.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityLeaveTriggerCtx)
		{
			num ^= EntityLeaveTriggerCtx.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityDestructible)
		{
			num ^= EntityDestructible.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityTimelineTrack)
		{
			num ^= EntityTimelineTrack.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayOpenAction)
		{
			num ^= LevelPlayOpenAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayRewardAction)
		{
			num ^= LevelPlayRewardAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestActiveAction)
		{
			num ^= QuestActiveAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestAcceptAction)
		{
			num ^= QuestAcceptAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestFinishAction)
		{
			num ^= QuestFinishAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeEnterAction)
		{
			num ^= ChildQuestNodeEnterAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeFinishAction)
		{
			num ^= ChildQuestNodeFinishAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.SuccessNodeAction)
		{
			num ^= SuccessNodeAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FailedNodeAction)
		{
			num ^= FailedNodeAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CompositionEnterAction)
		{
			num ^= CompositionEnterAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityConditionListeningAction)
		{
			num ^= EntityConditionListeningAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.PlayFlowChildQuestNode)
		{
			num ^= PlayFlowChildQuestNode.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.HandInItemChildQuestNode)
		{
			num ^= HandInItemChildQuestNode.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DoInteractChildQuestNode)
		{
			num ^= DoInteractChildQuestNode.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ActionGroupNodeAction)
		{
			num ^= ActionGroupNodeAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillPullGiantAction)
		{
			num ^= ExploreSkillPullGiantAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlay)
		{
			num ^= LevelPlay.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.GmLevelAction)
		{
			num ^= GmLevelAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleCreateAction)
		{
			num ^= LifeCycleCreateAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleDestroyAction)
		{
			num ^= LifeCycleDestroyAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FlowAction)
		{
			num ^= FlowAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DailyQuestTerminateAction)
		{
			num ^= DailyQuestTerminateAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityBeamReceiveAction)
		{
			num ^= EntityBeamReceiveAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupFailureAction)
		{
			num ^= EntityGroupFailureAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeConditionAction)
		{
			num ^= StateChangeConditionAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FlowStartTeleport)
		{
			num ^= FlowStartTeleport.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LeaveInstEscAction)
		{
			num ^= LeaveInstEscAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TrampleActive)
		{
			num ^= TrampleActive.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TrampleDeActive)
		{
			num ^= TrampleDeActive.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RenjuCompleteAction)
		{
			num ^= RenjuCompleteAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedAction)
		{
			num ^= JigsawFoundationMatchedAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx)
		{
			num ^= JigsawFoundationUnMatchedActionCtx.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.HookLockPointAction)
		{
			num ^= HookLockPointAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ClientTriggerAction)
		{
			num ^= ClientTriggerAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillCustomAction)
		{
			num ^= ExploreSkillCustomAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedConditionAction)
		{
			num ^= JigsawFoundationMatchedConditionAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayDestroyAction)
		{
			num ^= LevelPlayDestroyAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TemplateSpawnerAction)
		{
			num ^= TemplateSpawnerAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestDestroyAction)
		{
			num ^= QuestDestroyAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CompositionConditionEnterAction)
		{
			num ^= CompositionConditionEnterAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearHitPartCtxAction)
		{
			num ^= TargetGearHitPartCtxAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.GlobalFix)
		{
			num ^= GlobalFix.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StuckCheckCtxPb)
		{
			num ^= StuckCheckCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.AfterConditionActionCtxPb)
		{
			num ^= AfterConditionActionCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.MotorSliderCtxPb)
		{
			num ^= MotorSliderCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RollBlockGamePlayActionCtxPb)
		{
			num ^= RollBlockGamePlayActionCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TransferCtxPb)
		{
			num ^= TransferCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DynamicEntityRewardCtxPb)
		{
			num ^= DynamicEntityRewardCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb)
		{
			num ^= BeamCastHitPlayerActionCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillAction)
		{
			num ^= ExploreSkillAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.PollutionRangeAction)
		{
			num ^= PollutionRangeAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityQuickHackSkillAction)
		{
			num ^= EntityQuickHackSkillAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestActiveAction)
		{
			num ^= RecallQuestActiveAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestAcceptAction)
		{
			num ^= RecallQuestAcceptAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestFinishAction)
		{
			num ^= RecallQuestFinishAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestDestroyAction)
		{
			num ^= RecallQuestDestroyAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EdDebugEnterAction)
		{
			num ^= EdDebugEnterAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CasketTrigger)
		{
			num ^= CasketTrigger.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FoundationOperateAction)
		{
			num ^= FoundationOperateAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearActionByHitTypeAction)
		{
			num ^= TargetGearActionByHitTypeAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LongPressInteractActionCtxPb)
		{
			num ^= LongPressInteractActionCtxPb.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FollowShooterInteractPointAction)
		{
			num ^= FollowShooterInteractPointAction.GetHashCode();
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillActionGroup)
		{
			num ^= ExploreSkillActionGroup.GetHashCode();
		}
		num ^= (int)ctxInfoCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (CtxType != GameCtxType.BehaviorTree)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)CtxType);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.BehaviorTree)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)BehaviorTree);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.Entity)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Entity);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.NormalInteract)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)NormalInteract);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DynamicInteract)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DynamicInteract);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RandomInteract)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RandomInteract);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeAction)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)StateChangeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupAction)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)EntityGroupAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityTrigger)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)EntityTrigger);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityLeaveTriggerCtx)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)EntityLeaveTriggerCtx);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityDestructible)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)EntityDestructible);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityTimelineTrack)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)EntityTimelineTrack);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayOpenAction)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)LevelPlayOpenAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayRewardAction)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)LevelPlayRewardAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestActiveAction)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)QuestActiveAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestAcceptAction)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)QuestAcceptAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestFinishAction)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)QuestFinishAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeEnterAction)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)ChildQuestNodeEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeFinishAction)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)ChildQuestNodeFinishAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.SuccessNodeAction)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)SuccessNodeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FailedNodeAction)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)FailedNodeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CompositionEnterAction)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)CompositionEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityConditionListeningAction)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)EntityConditionListeningAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.PlayFlowChildQuestNode)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)PlayFlowChildQuestNode);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.HandInItemChildQuestNode)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)HandInItemChildQuestNode);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DoInteractChildQuestNode)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)DoInteractChildQuestNode);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ActionGroupNodeAction)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)ActionGroupNodeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillPullGiantAction)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)ExploreSkillPullGiantAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlay)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)LevelPlay);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.GmLevelAction)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)GmLevelAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleCreateAction)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)LifeCycleCreateAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleDestroyAction)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)LifeCycleDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FlowAction)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)FlowAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DailyQuestTerminateAction)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)DailyQuestTerminateAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityBeamReceiveAction)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)EntityBeamReceiveAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupFailureAction)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)EntityGroupFailureAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeConditionAction)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)StateChangeConditionAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FlowStartTeleport)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)FlowStartTeleport);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LeaveInstEscAction)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)LeaveInstEscAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TrampleActive)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)TrampleActive);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TrampleDeActive)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)TrampleDeActive);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RenjuCompleteAction)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteMessage((IMessage)(object)RenjuCompleteAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedAction)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)JigsawFoundationMatchedAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)JigsawFoundationUnMatchedActionCtx);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.HookLockPointAction)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)HookLockPointAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ClientTriggerAction)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)ClientTriggerAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillCustomAction)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)ExploreSkillCustomAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedConditionAction)
		{
			output.WriteRawTag((byte)130, (byte)3);
			output.WriteMessage((IMessage)(object)JigsawFoundationMatchedConditionAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayDestroyAction)
		{
			output.WriteRawTag((byte)138, (byte)3);
			output.WriteMessage((IMessage)(object)LevelPlayDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TemplateSpawnerAction)
		{
			output.WriteRawTag((byte)146, (byte)3);
			output.WriteMessage((IMessage)(object)TemplateSpawnerAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestDestroyAction)
		{
			output.WriteRawTag((byte)154, (byte)3);
			output.WriteMessage((IMessage)(object)QuestDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CompositionConditionEnterAction)
		{
			output.WriteRawTag((byte)162, (byte)3);
			output.WriteMessage((IMessage)(object)CompositionConditionEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearHitPartCtxAction)
		{
			output.WriteRawTag((byte)170, (byte)3);
			output.WriteMessage((IMessage)(object)TargetGearHitPartCtxAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.GlobalFix)
		{
			output.WriteRawTag((byte)178, (byte)3);
			output.WriteMessage((IMessage)(object)GlobalFix);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StuckCheckCtxPb)
		{
			output.WriteRawTag((byte)186, (byte)3);
			output.WriteMessage((IMessage)(object)StuckCheckCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.AfterConditionActionCtxPb)
		{
			output.WriteRawTag((byte)194, (byte)3);
			output.WriteMessage((IMessage)(object)AfterConditionActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.MotorSliderCtxPb)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)MotorSliderCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RollBlockGamePlayActionCtxPb)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)RollBlockGamePlayActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TransferCtxPb)
		{
			output.WriteRawTag((byte)226, (byte)3);
			output.WriteMessage((IMessage)(object)TransferCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DynamicEntityRewardCtxPb)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)DynamicEntityRewardCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)BeamCastHitPlayerActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillAction)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)ExploreSkillAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.PollutionRangeAction)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)PollutionRangeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityQuickHackSkillAction)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)EntityQuickHackSkillAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestActiveAction)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)RecallQuestActiveAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestAcceptAction)
		{
			output.WriteRawTag((byte)154, (byte)4);
			output.WriteMessage((IMessage)(object)RecallQuestAcceptAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestFinishAction)
		{
			output.WriteRawTag((byte)162, (byte)4);
			output.WriteMessage((IMessage)(object)RecallQuestFinishAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestDestroyAction)
		{
			output.WriteRawTag((byte)170, (byte)4);
			output.WriteMessage((IMessage)(object)RecallQuestDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EdDebugEnterAction)
		{
			output.WriteRawTag((byte)202, (byte)212, (byte)1);
			output.WriteMessage((IMessage)(object)EdDebugEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CasketTrigger)
		{
			output.WriteRawTag((byte)234, (byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)CasketTrigger);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FoundationOperateAction)
		{
			output.WriteRawTag((byte)242, (byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)FoundationOperateAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearActionByHitTypeAction)
		{
			output.WriteRawTag((byte)170, (byte)231, (byte)1);
			output.WriteMessage((IMessage)(object)TargetGearActionByHitTypeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LongPressInteractActionCtxPb)
		{
			output.WriteRawTag((byte)178, (byte)231, (byte)1);
			output.WriteMessage((IMessage)(object)LongPressInteractActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FollowShooterInteractPointAction)
		{
			output.WriteRawTag((byte)138, (byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)FollowShooterInteractPointAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillActionGroup)
		{
			output.WriteRawTag((byte)146, (byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)ExploreSkillActionGroup);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CtxType != GameCtxType.BehaviorTree)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CtxType);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.BehaviorTree)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BehaviorTree);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.Entity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Entity);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.NormalInteract)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NormalInteract);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DynamicInteract)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DynamicInteract);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RandomInteract)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RandomInteract);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StateChangeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityGroupAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityTrigger)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityTrigger);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityLeaveTriggerCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityLeaveTriggerCtx);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityDestructible)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityDestructible);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityTimelineTrack)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityTimelineTrack);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayOpenAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelPlayOpenAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayRewardAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelPlayRewardAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestActiveAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuestActiveAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestAcceptAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuestAcceptAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestFinishAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuestFinishAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeEnterAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChildQuestNodeEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeFinishAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChildQuestNodeFinishAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.SuccessNodeAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SuccessNodeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FailedNodeAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FailedNodeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CompositionEnterAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CompositionEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityConditionListeningAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityConditionListeningAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.PlayFlowChildQuestNode)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayFlowChildQuestNode);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.HandInItemChildQuestNode)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HandInItemChildQuestNode);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DoInteractChildQuestNode)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DoInteractChildQuestNode);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ActionGroupNodeAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActionGroupNodeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillPullGiantAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreSkillPullGiantAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlay)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelPlay);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.GmLevelAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GmLevelAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleCreateAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LifeCycleCreateAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleDestroyAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LifeCycleDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FlowAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlowAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DailyQuestTerminateAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DailyQuestTerminateAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityBeamReceiveAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityBeamReceiveAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupFailureAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityGroupFailureAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeConditionAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StateChangeConditionAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FlowStartTeleport)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlowStartTeleport);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LeaveInstEscAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LeaveInstEscAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TrampleActive)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrampleActive);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TrampleDeActive)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrampleDeActive);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RenjuCompleteAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RenjuCompleteAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JigsawFoundationMatchedAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JigsawFoundationUnMatchedActionCtx);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.HookLockPointAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HookLockPointAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ClientTriggerAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientTriggerAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillCustomAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreSkillCustomAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedConditionAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JigsawFoundationMatchedConditionAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayDestroyAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelPlayDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TemplateSpawnerAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TemplateSpawnerAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.QuestDestroyAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuestDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CompositionConditionEnterAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CompositionConditionEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearHitPartCtxAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetGearHitPartCtxAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.GlobalFix)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GlobalFix);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.StuckCheckCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StuckCheckCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.AfterConditionActionCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AfterConditionActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.MotorSliderCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorSliderCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RollBlockGamePlayActionCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RollBlockGamePlayActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TransferCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransferCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.DynamicEntityRewardCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DynamicEntityRewardCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BeamCastHitPlayerActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreSkillAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.PollutionRangeAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PollutionRangeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EntityQuickHackSkillAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityQuickHackSkillAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestActiveAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RecallQuestActiveAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestAcceptAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RecallQuestAcceptAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestFinishAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RecallQuestFinishAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestDestroyAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RecallQuestDestroyAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.EdDebugEnterAction)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EdDebugEnterAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.CasketTrigger)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CasketTrigger);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FoundationOperateAction)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FoundationOperateAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearActionByHitTypeAction)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetGearActionByHitTypeAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.LongPressInteractActionCtxPb)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongPressInteractActionCtxPb);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.FollowShooterInteractPointAction)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FollowShooterInteractPointAction);
		}
		if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillActionGroup)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreSkillActionGroup);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CtxType != GameCtxType.BehaviorTree)
		{
			CtxType = other.CtxType;
		}
		switch (other.CtxInfoCase)
		{
		case CtxInfoOneofCase.BehaviorTree:
			if (BehaviorTree == null)
			{
				BehaviorTree = new BehaviorTreeCtxPb();
			}
			BehaviorTree.MergeFrom(other.BehaviorTree);
			break;
		case CtxInfoOneofCase.Entity:
			if (Entity == null)
			{
				Entity = new EntityCtxPb();
			}
			Entity.MergeFrom(other.Entity);
			break;
		case CtxInfoOneofCase.NormalInteract:
			if (NormalInteract == null)
			{
				NormalInteract = new NormalInteractCtxPb();
			}
			NormalInteract.MergeFrom(other.NormalInteract);
			break;
		case CtxInfoOneofCase.DynamicInteract:
			if (DynamicInteract == null)
			{
				DynamicInteract = new DynamicInteractCtxPb();
			}
			DynamicInteract.MergeFrom(other.DynamicInteract);
			break;
		case CtxInfoOneofCase.RandomInteract:
			if (RandomInteract == null)
			{
				RandomInteract = new RandomInteractCtxPb();
			}
			RandomInteract.MergeFrom(other.RandomInteract);
			break;
		case CtxInfoOneofCase.StateChangeAction:
			if (StateChangeAction == null)
			{
				StateChangeAction = new StateChangeActionCtxPb();
			}
			StateChangeAction.MergeFrom(other.StateChangeAction);
			break;
		case CtxInfoOneofCase.EntityGroupAction:
			if (EntityGroupAction == null)
			{
				EntityGroupAction = new EntityGroupActionCtxPb();
			}
			EntityGroupAction.MergeFrom(other.EntityGroupAction);
			break;
		case CtxInfoOneofCase.EntityTrigger:
			if (EntityTrigger == null)
			{
				EntityTrigger = new EntityTriggerCtxPb();
			}
			EntityTrigger.MergeFrom(other.EntityTrigger);
			break;
		case CtxInfoOneofCase.EntityLeaveTriggerCtx:
			if (EntityLeaveTriggerCtx == null)
			{
				EntityLeaveTriggerCtx = new EntityLeaveTriggerCtxPb();
			}
			EntityLeaveTriggerCtx.MergeFrom(other.EntityLeaveTriggerCtx);
			break;
		case CtxInfoOneofCase.EntityDestructible:
			if (EntityDestructible == null)
			{
				EntityDestructible = new EntityDestructibleCtxPb();
			}
			EntityDestructible.MergeFrom(other.EntityDestructible);
			break;
		case CtxInfoOneofCase.EntityTimelineTrack:
			if (EntityTimelineTrack == null)
			{
				EntityTimelineTrack = new EntityTimelineTrackCtxPb();
			}
			EntityTimelineTrack.MergeFrom(other.EntityTimelineTrack);
			break;
		case CtxInfoOneofCase.LevelPlayOpenAction:
			if (LevelPlayOpenAction == null)
			{
				LevelPlayOpenAction = new LevelPlayOpenActionCtxPb();
			}
			LevelPlayOpenAction.MergeFrom(other.LevelPlayOpenAction);
			break;
		case CtxInfoOneofCase.LevelPlayRewardAction:
			if (LevelPlayRewardAction == null)
			{
				LevelPlayRewardAction = new LevelPlayRewardActionCtxPb();
			}
			LevelPlayRewardAction.MergeFrom(other.LevelPlayRewardAction);
			break;
		case CtxInfoOneofCase.QuestActiveAction:
			if (QuestActiveAction == null)
			{
				QuestActiveAction = new QuestActiveActionCtxPb();
			}
			QuestActiveAction.MergeFrom(other.QuestActiveAction);
			break;
		case CtxInfoOneofCase.QuestAcceptAction:
			if (QuestAcceptAction == null)
			{
				QuestAcceptAction = new QuestAcceptActionCtxPb();
			}
			QuestAcceptAction.MergeFrom(other.QuestAcceptAction);
			break;
		case CtxInfoOneofCase.QuestFinishAction:
			if (QuestFinishAction == null)
			{
				QuestFinishAction = new QuestFinishActionCtxPb();
			}
			QuestFinishAction.MergeFrom(other.QuestFinishAction);
			break;
		case CtxInfoOneofCase.ChildQuestNodeEnterAction:
			if (ChildQuestNodeEnterAction == null)
			{
				ChildQuestNodeEnterAction = new ChildQuestNodeEnterActionCtxPb();
			}
			ChildQuestNodeEnterAction.MergeFrom(other.ChildQuestNodeEnterAction);
			break;
		case CtxInfoOneofCase.ChildQuestNodeFinishAction:
			if (ChildQuestNodeFinishAction == null)
			{
				ChildQuestNodeFinishAction = new ChildQuestNodeFinishActionCtxPb();
			}
			ChildQuestNodeFinishAction.MergeFrom(other.ChildQuestNodeFinishAction);
			break;
		case CtxInfoOneofCase.SuccessNodeAction:
			if (SuccessNodeAction == null)
			{
				SuccessNodeAction = new SuccessNodeActionCtxPb();
			}
			SuccessNodeAction.MergeFrom(other.SuccessNodeAction);
			break;
		case CtxInfoOneofCase.FailedNodeAction:
			if (FailedNodeAction == null)
			{
				FailedNodeAction = new FailedNodeActionCtxPb();
			}
			FailedNodeAction.MergeFrom(other.FailedNodeAction);
			break;
		case CtxInfoOneofCase.CompositionEnterAction:
			if (CompositionEnterAction == null)
			{
				CompositionEnterAction = new CompositionEnterActionCtxPb();
			}
			CompositionEnterAction.MergeFrom(other.CompositionEnterAction);
			break;
		case CtxInfoOneofCase.EntityConditionListeningAction:
			if (EntityConditionListeningAction == null)
			{
				EntityConditionListeningAction = new EntityConditionListeningActionCtxPb();
			}
			EntityConditionListeningAction.MergeFrom(other.EntityConditionListeningAction);
			break;
		case CtxInfoOneofCase.PlayFlowChildQuestNode:
			if (PlayFlowChildQuestNode == null)
			{
				PlayFlowChildQuestNode = new PlayFlowChildQuestNodeCtxPb();
			}
			PlayFlowChildQuestNode.MergeFrom(other.PlayFlowChildQuestNode);
			break;
		case CtxInfoOneofCase.HandInItemChildQuestNode:
			if (HandInItemChildQuestNode == null)
			{
				HandInItemChildQuestNode = new HandInItemChildQuestNodeCtxPb();
			}
			HandInItemChildQuestNode.MergeFrom(other.HandInItemChildQuestNode);
			break;
		case CtxInfoOneofCase.DoInteractChildQuestNode:
			if (DoInteractChildQuestNode == null)
			{
				DoInteractChildQuestNode = new DoInteractChildQuestNodeCtxPb();
			}
			DoInteractChildQuestNode.MergeFrom(other.DoInteractChildQuestNode);
			break;
		case CtxInfoOneofCase.ActionGroupNodeAction:
			if (ActionGroupNodeAction == null)
			{
				ActionGroupNodeAction = new ActionGroupNodeActionCtxPb();
			}
			ActionGroupNodeAction.MergeFrom(other.ActionGroupNodeAction);
			break;
		case CtxInfoOneofCase.ExploreSkillPullGiantAction:
			if (ExploreSkillPullGiantAction == null)
			{
				ExploreSkillPullGiantAction = new ExploreSkillPullGiantCtxPb();
			}
			ExploreSkillPullGiantAction.MergeFrom(other.ExploreSkillPullGiantAction);
			break;
		case CtxInfoOneofCase.LevelPlay:
			if (LevelPlay == null)
			{
				LevelPlay = new LevelPlayCtxPb();
			}
			LevelPlay.MergeFrom(other.LevelPlay);
			break;
		case CtxInfoOneofCase.GmLevelAction:
			if (GmLevelAction == null)
			{
				GmLevelAction = new GmLevelActionCtxPb();
			}
			GmLevelAction.MergeFrom(other.GmLevelAction);
			break;
		case CtxInfoOneofCase.LifeCycleCreateAction:
			if (LifeCycleCreateAction == null)
			{
				LifeCycleCreateAction = new SceneItemLifeCycleComponentCreateCtxPb();
			}
			LifeCycleCreateAction.MergeFrom(other.LifeCycleCreateAction);
			break;
		case CtxInfoOneofCase.LifeCycleDestroyAction:
			if (LifeCycleDestroyAction == null)
			{
				LifeCycleDestroyAction = new SceneItemLifeCycleComponentDestroyCtxPb();
			}
			LifeCycleDestroyAction.MergeFrom(other.LifeCycleDestroyAction);
			break;
		case CtxInfoOneofCase.FlowAction:
			if (FlowAction == null)
			{
				FlowAction = new FlowActionCtxPb();
			}
			FlowAction.MergeFrom(other.FlowAction);
			break;
		case CtxInfoOneofCase.DailyQuestTerminateAction:
			if (DailyQuestTerminateAction == null)
			{
				DailyQuestTerminateAction = new DailyQuestTerminateActionCtxPb();
			}
			DailyQuestTerminateAction.MergeFrom(other.DailyQuestTerminateAction);
			break;
		case CtxInfoOneofCase.EntityBeamReceiveAction:
			if (EntityBeamReceiveAction == null)
			{
				EntityBeamReceiveAction = new EntityBeamReceiveCtxPb();
			}
			EntityBeamReceiveAction.MergeFrom(other.EntityBeamReceiveAction);
			break;
		case CtxInfoOneofCase.EntityGroupFailureAction:
			if (EntityGroupFailureAction == null)
			{
				EntityGroupFailureAction = new EntityGroupFailureActionCtxPb();
			}
			EntityGroupFailureAction.MergeFrom(other.EntityGroupFailureAction);
			break;
		case CtxInfoOneofCase.StateChangeConditionAction:
			if (StateChangeConditionAction == null)
			{
				StateChangeConditionAction = new StateChangeConditionActionCtxPb();
			}
			StateChangeConditionAction.MergeFrom(other.StateChangeConditionAction);
			break;
		case CtxInfoOneofCase.FlowStartTeleport:
			if (FlowStartTeleport == null)
			{
				FlowStartTeleport = new FlowStartTeleportCtxPb();
			}
			FlowStartTeleport.MergeFrom(other.FlowStartTeleport);
			break;
		case CtxInfoOneofCase.LeaveInstEscAction:
			if (LeaveInstEscAction == null)
			{
				LeaveInstEscAction = new LeaveInstEscActionCtxPb();
			}
			LeaveInstEscAction.MergeFrom(other.LeaveInstEscAction);
			break;
		case CtxInfoOneofCase.TrampleActive:
			if (TrampleActive == null)
			{
				TrampleActive = new TrampleActiveCtxPb();
			}
			TrampleActive.MergeFrom(other.TrampleActive);
			break;
		case CtxInfoOneofCase.TrampleDeActive:
			if (TrampleDeActive == null)
			{
				TrampleDeActive = new TrampleDeActiveCtxPb();
			}
			TrampleDeActive.MergeFrom(other.TrampleDeActive);
			break;
		case CtxInfoOneofCase.RenjuCompleteAction:
			if (RenjuCompleteAction == null)
			{
				RenjuCompleteAction = new RenjuCompleteActionCtxPb();
			}
			RenjuCompleteAction.MergeFrom(other.RenjuCompleteAction);
			break;
		case CtxInfoOneofCase.JigsawFoundationMatchedAction:
			if (JigsawFoundationMatchedAction == null)
			{
				JigsawFoundationMatchedAction = new JigsawFoundationMatchedActionCtxPb();
			}
			JigsawFoundationMatchedAction.MergeFrom(other.JigsawFoundationMatchedAction);
			break;
		case CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx:
			if (JigsawFoundationUnMatchedActionCtx == null)
			{
				JigsawFoundationUnMatchedActionCtx = new JigsawFoundationUnMatchedActionCtxPb();
			}
			JigsawFoundationUnMatchedActionCtx.MergeFrom(other.JigsawFoundationUnMatchedActionCtx);
			break;
		case CtxInfoOneofCase.HookLockPointAction:
			if (HookLockPointAction == null)
			{
				HookLockPointAction = new HookLockPointActionCtxPb();
			}
			HookLockPointAction.MergeFrom(other.HookLockPointAction);
			break;
		case CtxInfoOneofCase.ClientTriggerAction:
			if (ClientTriggerAction == null)
			{
				ClientTriggerAction = new ClientTriggerActionCtxPb();
			}
			ClientTriggerAction.MergeFrom(other.ClientTriggerAction);
			break;
		case CtxInfoOneofCase.ExploreSkillCustomAction:
			if (ExploreSkillCustomAction == null)
			{
				ExploreSkillCustomAction = new ExploreSkillCustomCtxPb();
			}
			ExploreSkillCustomAction.MergeFrom(other.ExploreSkillCustomAction);
			break;
		case CtxInfoOneofCase.JigsawFoundationMatchedConditionAction:
			if (JigsawFoundationMatchedConditionAction == null)
			{
				JigsawFoundationMatchedConditionAction = new JigsawFoundationMatchedConditionActionCtxPb();
			}
			JigsawFoundationMatchedConditionAction.MergeFrom(other.JigsawFoundationMatchedConditionAction);
			break;
		case CtxInfoOneofCase.LevelPlayDestroyAction:
			if (LevelPlayDestroyAction == null)
			{
				LevelPlayDestroyAction = new LevelPlayDestroyActionCtxPb();
			}
			LevelPlayDestroyAction.MergeFrom(other.LevelPlayDestroyAction);
			break;
		case CtxInfoOneofCase.TemplateSpawnerAction:
			if (TemplateSpawnerAction == null)
			{
				TemplateSpawnerAction = new TemplateSpawnerActionCtxPb();
			}
			TemplateSpawnerAction.MergeFrom(other.TemplateSpawnerAction);
			break;
		case CtxInfoOneofCase.QuestDestroyAction:
			if (QuestDestroyAction == null)
			{
				QuestDestroyAction = new QuestDestroyActionCtxPb();
			}
			QuestDestroyAction.MergeFrom(other.QuestDestroyAction);
			break;
		case CtxInfoOneofCase.CompositionConditionEnterAction:
			if (CompositionConditionEnterAction == null)
			{
				CompositionConditionEnterAction = new CompositionConditionEnterActionCtxPb();
			}
			CompositionConditionEnterAction.MergeFrom(other.CompositionConditionEnterAction);
			break;
		case CtxInfoOneofCase.TargetGearHitPartCtxAction:
			if (TargetGearHitPartCtxAction == null)
			{
				TargetGearHitPartCtxAction = new TargetGearHitPartCtxPb();
			}
			TargetGearHitPartCtxAction.MergeFrom(other.TargetGearHitPartCtxAction);
			break;
		case CtxInfoOneofCase.GlobalFix:
			if (GlobalFix == null)
			{
				GlobalFix = new GlobalFixCtxPb();
			}
			GlobalFix.MergeFrom(other.GlobalFix);
			break;
		case CtxInfoOneofCase.StuckCheckCtxPb:
			if (StuckCheckCtxPb == null)
			{
				StuckCheckCtxPb = new StuckCheckCtxPb();
			}
			StuckCheckCtxPb.MergeFrom(other.StuckCheckCtxPb);
			break;
		case CtxInfoOneofCase.AfterConditionActionCtxPb:
			if (AfterConditionActionCtxPb == null)
			{
				AfterConditionActionCtxPb = new EntityAfterConditionActionCtxPb();
			}
			AfterConditionActionCtxPb.MergeFrom(other.AfterConditionActionCtxPb);
			break;
		case CtxInfoOneofCase.MotorSliderCtxPb:
			if (MotorSliderCtxPb == null)
			{
				MotorSliderCtxPb = new MotorSliderCtxPb();
			}
			MotorSliderCtxPb.MergeFrom(other.MotorSliderCtxPb);
			break;
		case CtxInfoOneofCase.RollBlockGamePlayActionCtxPb:
			if (RollBlockGamePlayActionCtxPb == null)
			{
				RollBlockGamePlayActionCtxPb = new RollBlockGamePlayActionCtxPb();
			}
			RollBlockGamePlayActionCtxPb.MergeFrom(other.RollBlockGamePlayActionCtxPb);
			break;
		case CtxInfoOneofCase.TransferCtxPb:
			if (TransferCtxPb == null)
			{
				TransferCtxPb = new TransferCtxPb();
			}
			TransferCtxPb.MergeFrom(other.TransferCtxPb);
			break;
		case CtxInfoOneofCase.DynamicEntityRewardCtxPb:
			if (DynamicEntityRewardCtxPb == null)
			{
				DynamicEntityRewardCtxPb = new DynamicEntityRewardCtxPb();
			}
			DynamicEntityRewardCtxPb.MergeFrom(other.DynamicEntityRewardCtxPb);
			break;
		case CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb:
			if (BeamCastHitPlayerActionCtxPb == null)
			{
				BeamCastHitPlayerActionCtxPb = new BeamCastHitPlayerActionCtxPb();
			}
			BeamCastHitPlayerActionCtxPb.MergeFrom(other.BeamCastHitPlayerActionCtxPb);
			break;
		case CtxInfoOneofCase.ExploreSkillAction:
			if (ExploreSkillAction == null)
			{
				ExploreSkillAction = new ExploreSkillActionCtxPb();
			}
			ExploreSkillAction.MergeFrom(other.ExploreSkillAction);
			break;
		case CtxInfoOneofCase.PollutionRangeAction:
			if (PollutionRangeAction == null)
			{
				PollutionRangeAction = new PlayEnterOrExitPollutionRangeCtxPb();
			}
			PollutionRangeAction.MergeFrom(other.PollutionRangeAction);
			break;
		case CtxInfoOneofCase.EntityQuickHackSkillAction:
			if (EntityQuickHackSkillAction == null)
			{
				EntityQuickHackSkillAction = new EntityQuickHackSkillCtxPb();
			}
			EntityQuickHackSkillAction.MergeFrom(other.EntityQuickHackSkillAction);
			break;
		case CtxInfoOneofCase.RecallQuestActiveAction:
			if (RecallQuestActiveAction == null)
			{
				RecallQuestActiveAction = new RecallQuestActiveActionCtxPb();
			}
			RecallQuestActiveAction.MergeFrom(other.RecallQuestActiveAction);
			break;
		case CtxInfoOneofCase.RecallQuestAcceptAction:
			if (RecallQuestAcceptAction == null)
			{
				RecallQuestAcceptAction = new RecallQuestAcceptActionCtxPb();
			}
			RecallQuestAcceptAction.MergeFrom(other.RecallQuestAcceptAction);
			break;
		case CtxInfoOneofCase.RecallQuestFinishAction:
			if (RecallQuestFinishAction == null)
			{
				RecallQuestFinishAction = new RecallQuestFinishActionCtxPb();
			}
			RecallQuestFinishAction.MergeFrom(other.RecallQuestFinishAction);
			break;
		case CtxInfoOneofCase.RecallQuestDestroyAction:
			if (RecallQuestDestroyAction == null)
			{
				RecallQuestDestroyAction = new RecallQuestDestroyActionCtxPb();
			}
			RecallQuestDestroyAction.MergeFrom(other.RecallQuestDestroyAction);
			break;
		case CtxInfoOneofCase.EdDebugEnterAction:
			if (EdDebugEnterAction == null)
			{
				EdDebugEnterAction = new EdDebugEnterActionCtxPb();
			}
			EdDebugEnterAction.MergeFrom(other.EdDebugEnterAction);
			break;
		case CtxInfoOneofCase.CasketTrigger:
			if (CasketTrigger == null)
			{
				CasketTrigger = new CasketTriggerCtxPb();
			}
			CasketTrigger.MergeFrom(other.CasketTrigger);
			break;
		case CtxInfoOneofCase.FoundationOperateAction:
			if (FoundationOperateAction == null)
			{
				FoundationOperateAction = new FoundationOperateActionCtxPb();
			}
			FoundationOperateAction.MergeFrom(other.FoundationOperateAction);
			break;
		case CtxInfoOneofCase.TargetGearActionByHitTypeAction:
			if (TargetGearActionByHitTypeAction == null)
			{
				TargetGearActionByHitTypeAction = new TargetGearActionByHitTypeCtxPb();
			}
			TargetGearActionByHitTypeAction.MergeFrom(other.TargetGearActionByHitTypeAction);
			break;
		case CtxInfoOneofCase.LongPressInteractActionCtxPb:
			if (LongPressInteractActionCtxPb == null)
			{
				LongPressInteractActionCtxPb = new LongPressInteractActionCtxPb();
			}
			LongPressInteractActionCtxPb.MergeFrom(other.LongPressInteractActionCtxPb);
			break;
		case CtxInfoOneofCase.FollowShooterInteractPointAction:
			if (FollowShooterInteractPointAction == null)
			{
				FollowShooterInteractPointAction = new FollowShooterInteractPointActionCtxPb();
			}
			FollowShooterInteractPointAction.MergeFrom(other.FollowShooterInteractPointAction);
			break;
		case CtxInfoOneofCase.ExploreSkillActionGroup:
			if (ExploreSkillActionGroup == null)
			{
				ExploreSkillActionGroup = new ExploreSkillActionGroupCtxPb();
			}
			ExploreSkillActionGroup.MergeFrom(other.ExploreSkillActionGroup);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				CtxType = (GameCtxType)input.ReadEnum();
				break;
			case 18u:
			{
				BehaviorTreeCtxPb behaviorTreeCtxPb = new BehaviorTreeCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.BehaviorTree)
				{
					behaviorTreeCtxPb.MergeFrom(BehaviorTree);
				}
				input.ReadMessage((IMessage)(object)behaviorTreeCtxPb);
				BehaviorTree = behaviorTreeCtxPb;
				break;
			}
			case 26u:
			{
				EntityCtxPb entityCtxPb = new EntityCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.Entity)
				{
					entityCtxPb.MergeFrom(Entity);
				}
				input.ReadMessage((IMessage)(object)entityCtxPb);
				Entity = entityCtxPb;
				break;
			}
			case 34u:
			{
				NormalInteractCtxPb normalInteractCtxPb = new NormalInteractCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.NormalInteract)
				{
					normalInteractCtxPb.MergeFrom(NormalInteract);
				}
				input.ReadMessage((IMessage)(object)normalInteractCtxPb);
				NormalInteract = normalInteractCtxPb;
				break;
			}
			case 42u:
			{
				DynamicInteractCtxPb dynamicInteractCtxPb = new DynamicInteractCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.DynamicInteract)
				{
					dynamicInteractCtxPb.MergeFrom(DynamicInteract);
				}
				input.ReadMessage((IMessage)(object)dynamicInteractCtxPb);
				DynamicInteract = dynamicInteractCtxPb;
				break;
			}
			case 50u:
			{
				RandomInteractCtxPb randomInteractCtxPb = new RandomInteractCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RandomInteract)
				{
					randomInteractCtxPb.MergeFrom(RandomInteract);
				}
				input.ReadMessage((IMessage)(object)randomInteractCtxPb);
				RandomInteract = randomInteractCtxPb;
				break;
			}
			case 58u:
			{
				StateChangeActionCtxPb stateChangeActionCtxPb = new StateChangeActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeAction)
				{
					stateChangeActionCtxPb.MergeFrom(StateChangeAction);
				}
				input.ReadMessage((IMessage)(object)stateChangeActionCtxPb);
				StateChangeAction = stateChangeActionCtxPb;
				break;
			}
			case 66u:
			{
				EntityGroupActionCtxPb entityGroupActionCtxPb = new EntityGroupActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupAction)
				{
					entityGroupActionCtxPb.MergeFrom(EntityGroupAction);
				}
				input.ReadMessage((IMessage)(object)entityGroupActionCtxPb);
				EntityGroupAction = entityGroupActionCtxPb;
				break;
			}
			case 74u:
			{
				EntityTriggerCtxPb entityTriggerCtxPb = new EntityTriggerCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityTrigger)
				{
					entityTriggerCtxPb.MergeFrom(EntityTrigger);
				}
				input.ReadMessage((IMessage)(object)entityTriggerCtxPb);
				EntityTrigger = entityTriggerCtxPb;
				break;
			}
			case 82u:
			{
				EntityLeaveTriggerCtxPb entityLeaveTriggerCtxPb = new EntityLeaveTriggerCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityLeaveTriggerCtx)
				{
					entityLeaveTriggerCtxPb.MergeFrom(EntityLeaveTriggerCtx);
				}
				input.ReadMessage((IMessage)(object)entityLeaveTriggerCtxPb);
				EntityLeaveTriggerCtx = entityLeaveTriggerCtxPb;
				break;
			}
			case 90u:
			{
				EntityDestructibleCtxPb entityDestructibleCtxPb = new EntityDestructibleCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityDestructible)
				{
					entityDestructibleCtxPb.MergeFrom(EntityDestructible);
				}
				input.ReadMessage((IMessage)(object)entityDestructibleCtxPb);
				EntityDestructible = entityDestructibleCtxPb;
				break;
			}
			case 98u:
			{
				EntityTimelineTrackCtxPb entityTimelineTrackCtxPb = new EntityTimelineTrackCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityTimelineTrack)
				{
					entityTimelineTrackCtxPb.MergeFrom(EntityTimelineTrack);
				}
				input.ReadMessage((IMessage)(object)entityTimelineTrackCtxPb);
				EntityTimelineTrack = entityTimelineTrackCtxPb;
				break;
			}
			case 106u:
			{
				LevelPlayOpenActionCtxPb levelPlayOpenActionCtxPb = new LevelPlayOpenActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayOpenAction)
				{
					levelPlayOpenActionCtxPb.MergeFrom(LevelPlayOpenAction);
				}
				input.ReadMessage((IMessage)(object)levelPlayOpenActionCtxPb);
				LevelPlayOpenAction = levelPlayOpenActionCtxPb;
				break;
			}
			case 114u:
			{
				LevelPlayRewardActionCtxPb levelPlayRewardActionCtxPb = new LevelPlayRewardActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayRewardAction)
				{
					levelPlayRewardActionCtxPb.MergeFrom(LevelPlayRewardAction);
				}
				input.ReadMessage((IMessage)(object)levelPlayRewardActionCtxPb);
				LevelPlayRewardAction = levelPlayRewardActionCtxPb;
				break;
			}
			case 122u:
			{
				QuestActiveActionCtxPb questActiveActionCtxPb = new QuestActiveActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.QuestActiveAction)
				{
					questActiveActionCtxPb.MergeFrom(QuestActiveAction);
				}
				input.ReadMessage((IMessage)(object)questActiveActionCtxPb);
				QuestActiveAction = questActiveActionCtxPb;
				break;
			}
			case 130u:
			{
				QuestAcceptActionCtxPb questAcceptActionCtxPb = new QuestAcceptActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.QuestAcceptAction)
				{
					questAcceptActionCtxPb.MergeFrom(QuestAcceptAction);
				}
				input.ReadMessage((IMessage)(object)questAcceptActionCtxPb);
				QuestAcceptAction = questAcceptActionCtxPb;
				break;
			}
			case 138u:
			{
				QuestFinishActionCtxPb questFinishActionCtxPb = new QuestFinishActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.QuestFinishAction)
				{
					questFinishActionCtxPb.MergeFrom(QuestFinishAction);
				}
				input.ReadMessage((IMessage)(object)questFinishActionCtxPb);
				QuestFinishAction = questFinishActionCtxPb;
				break;
			}
			case 146u:
			{
				ChildQuestNodeEnterActionCtxPb childQuestNodeEnterActionCtxPb = new ChildQuestNodeEnterActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeEnterAction)
				{
					childQuestNodeEnterActionCtxPb.MergeFrom(ChildQuestNodeEnterAction);
				}
				input.ReadMessage((IMessage)(object)childQuestNodeEnterActionCtxPb);
				ChildQuestNodeEnterAction = childQuestNodeEnterActionCtxPb;
				break;
			}
			case 154u:
			{
				ChildQuestNodeFinishActionCtxPb childQuestNodeFinishActionCtxPb = new ChildQuestNodeFinishActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ChildQuestNodeFinishAction)
				{
					childQuestNodeFinishActionCtxPb.MergeFrom(ChildQuestNodeFinishAction);
				}
				input.ReadMessage((IMessage)(object)childQuestNodeFinishActionCtxPb);
				ChildQuestNodeFinishAction = childQuestNodeFinishActionCtxPb;
				break;
			}
			case 162u:
			{
				SuccessNodeActionCtxPb successNodeActionCtxPb = new SuccessNodeActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.SuccessNodeAction)
				{
					successNodeActionCtxPb.MergeFrom(SuccessNodeAction);
				}
				input.ReadMessage((IMessage)(object)successNodeActionCtxPb);
				SuccessNodeAction = successNodeActionCtxPb;
				break;
			}
			case 170u:
			{
				FailedNodeActionCtxPb failedNodeActionCtxPb = new FailedNodeActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.FailedNodeAction)
				{
					failedNodeActionCtxPb.MergeFrom(FailedNodeAction);
				}
				input.ReadMessage((IMessage)(object)failedNodeActionCtxPb);
				FailedNodeAction = failedNodeActionCtxPb;
				break;
			}
			case 178u:
			{
				CompositionEnterActionCtxPb compositionEnterActionCtxPb = new CompositionEnterActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.CompositionEnterAction)
				{
					compositionEnterActionCtxPb.MergeFrom(CompositionEnterAction);
				}
				input.ReadMessage((IMessage)(object)compositionEnterActionCtxPb);
				CompositionEnterAction = compositionEnterActionCtxPb;
				break;
			}
			case 186u:
			{
				EntityConditionListeningActionCtxPb entityConditionListeningActionCtxPb = new EntityConditionListeningActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityConditionListeningAction)
				{
					entityConditionListeningActionCtxPb.MergeFrom(EntityConditionListeningAction);
				}
				input.ReadMessage((IMessage)(object)entityConditionListeningActionCtxPb);
				EntityConditionListeningAction = entityConditionListeningActionCtxPb;
				break;
			}
			case 194u:
			{
				PlayFlowChildQuestNodeCtxPb playFlowChildQuestNodeCtxPb = new PlayFlowChildQuestNodeCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.PlayFlowChildQuestNode)
				{
					playFlowChildQuestNodeCtxPb.MergeFrom(PlayFlowChildQuestNode);
				}
				input.ReadMessage((IMessage)(object)playFlowChildQuestNodeCtxPb);
				PlayFlowChildQuestNode = playFlowChildQuestNodeCtxPb;
				break;
			}
			case 202u:
			{
				HandInItemChildQuestNodeCtxPb handInItemChildQuestNodeCtxPb = new HandInItemChildQuestNodeCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.HandInItemChildQuestNode)
				{
					handInItemChildQuestNodeCtxPb.MergeFrom(HandInItemChildQuestNode);
				}
				input.ReadMessage((IMessage)(object)handInItemChildQuestNodeCtxPb);
				HandInItemChildQuestNode = handInItemChildQuestNodeCtxPb;
				break;
			}
			case 210u:
			{
				DoInteractChildQuestNodeCtxPb doInteractChildQuestNodeCtxPb = new DoInteractChildQuestNodeCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.DoInteractChildQuestNode)
				{
					doInteractChildQuestNodeCtxPb.MergeFrom(DoInteractChildQuestNode);
				}
				input.ReadMessage((IMessage)(object)doInteractChildQuestNodeCtxPb);
				DoInteractChildQuestNode = doInteractChildQuestNodeCtxPb;
				break;
			}
			case 218u:
			{
				ActionGroupNodeActionCtxPb actionGroupNodeActionCtxPb = new ActionGroupNodeActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ActionGroupNodeAction)
				{
					actionGroupNodeActionCtxPb.MergeFrom(ActionGroupNodeAction);
				}
				input.ReadMessage((IMessage)(object)actionGroupNodeActionCtxPb);
				ActionGroupNodeAction = actionGroupNodeActionCtxPb;
				break;
			}
			case 226u:
			{
				ExploreSkillPullGiantCtxPb exploreSkillPullGiantCtxPb = new ExploreSkillPullGiantCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillPullGiantAction)
				{
					exploreSkillPullGiantCtxPb.MergeFrom(ExploreSkillPullGiantAction);
				}
				input.ReadMessage((IMessage)(object)exploreSkillPullGiantCtxPb);
				ExploreSkillPullGiantAction = exploreSkillPullGiantCtxPb;
				break;
			}
			case 234u:
			{
				LevelPlayCtxPb levelPlayCtxPb = new LevelPlayCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlay)
				{
					levelPlayCtxPb.MergeFrom(LevelPlay);
				}
				input.ReadMessage((IMessage)(object)levelPlayCtxPb);
				LevelPlay = levelPlayCtxPb;
				break;
			}
			case 242u:
			{
				GmLevelActionCtxPb gmLevelActionCtxPb = new GmLevelActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.GmLevelAction)
				{
					gmLevelActionCtxPb.MergeFrom(GmLevelAction);
				}
				input.ReadMessage((IMessage)(object)gmLevelActionCtxPb);
				GmLevelAction = gmLevelActionCtxPb;
				break;
			}
			case 250u:
			{
				SceneItemLifeCycleComponentCreateCtxPb sceneItemLifeCycleComponentCreateCtxPb = new SceneItemLifeCycleComponentCreateCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleCreateAction)
				{
					sceneItemLifeCycleComponentCreateCtxPb.MergeFrom(LifeCycleCreateAction);
				}
				input.ReadMessage((IMessage)(object)sceneItemLifeCycleComponentCreateCtxPb);
				LifeCycleCreateAction = sceneItemLifeCycleComponentCreateCtxPb;
				break;
			}
			case 258u:
			{
				SceneItemLifeCycleComponentDestroyCtxPb sceneItemLifeCycleComponentDestroyCtxPb = new SceneItemLifeCycleComponentDestroyCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LifeCycleDestroyAction)
				{
					sceneItemLifeCycleComponentDestroyCtxPb.MergeFrom(LifeCycleDestroyAction);
				}
				input.ReadMessage((IMessage)(object)sceneItemLifeCycleComponentDestroyCtxPb);
				LifeCycleDestroyAction = sceneItemLifeCycleComponentDestroyCtxPb;
				break;
			}
			case 266u:
			{
				FlowActionCtxPb flowActionCtxPb = new FlowActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.FlowAction)
				{
					flowActionCtxPb.MergeFrom(FlowAction);
				}
				input.ReadMessage((IMessage)(object)flowActionCtxPb);
				FlowAction = flowActionCtxPb;
				break;
			}
			case 274u:
			{
				DailyQuestTerminateActionCtxPb dailyQuestTerminateActionCtxPb = new DailyQuestTerminateActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.DailyQuestTerminateAction)
				{
					dailyQuestTerminateActionCtxPb.MergeFrom(DailyQuestTerminateAction);
				}
				input.ReadMessage((IMessage)(object)dailyQuestTerminateActionCtxPb);
				DailyQuestTerminateAction = dailyQuestTerminateActionCtxPb;
				break;
			}
			case 282u:
			{
				EntityBeamReceiveCtxPb entityBeamReceiveCtxPb = new EntityBeamReceiveCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityBeamReceiveAction)
				{
					entityBeamReceiveCtxPb.MergeFrom(EntityBeamReceiveAction);
				}
				input.ReadMessage((IMessage)(object)entityBeamReceiveCtxPb);
				EntityBeamReceiveAction = entityBeamReceiveCtxPb;
				break;
			}
			case 290u:
			{
				EntityGroupFailureActionCtxPb entityGroupFailureActionCtxPb = new EntityGroupFailureActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityGroupFailureAction)
				{
					entityGroupFailureActionCtxPb.MergeFrom(EntityGroupFailureAction);
				}
				input.ReadMessage((IMessage)(object)entityGroupFailureActionCtxPb);
				EntityGroupFailureAction = entityGroupFailureActionCtxPb;
				break;
			}
			case 298u:
			{
				StateChangeConditionActionCtxPb stateChangeConditionActionCtxPb = new StateChangeConditionActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.StateChangeConditionAction)
				{
					stateChangeConditionActionCtxPb.MergeFrom(StateChangeConditionAction);
				}
				input.ReadMessage((IMessage)(object)stateChangeConditionActionCtxPb);
				StateChangeConditionAction = stateChangeConditionActionCtxPb;
				break;
			}
			case 306u:
			{
				FlowStartTeleportCtxPb flowStartTeleportCtxPb = new FlowStartTeleportCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.FlowStartTeleport)
				{
					flowStartTeleportCtxPb.MergeFrom(FlowStartTeleport);
				}
				input.ReadMessage((IMessage)(object)flowStartTeleportCtxPb);
				FlowStartTeleport = flowStartTeleportCtxPb;
				break;
			}
			case 314u:
			{
				LeaveInstEscActionCtxPb leaveInstEscActionCtxPb = new LeaveInstEscActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LeaveInstEscAction)
				{
					leaveInstEscActionCtxPb.MergeFrom(LeaveInstEscAction);
				}
				input.ReadMessage((IMessage)(object)leaveInstEscActionCtxPb);
				LeaveInstEscAction = leaveInstEscActionCtxPb;
				break;
			}
			case 322u:
			{
				TrampleActiveCtxPb trampleActiveCtxPb = new TrampleActiveCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.TrampleActive)
				{
					trampleActiveCtxPb.MergeFrom(TrampleActive);
				}
				input.ReadMessage((IMessage)(object)trampleActiveCtxPb);
				TrampleActive = trampleActiveCtxPb;
				break;
			}
			case 330u:
			{
				TrampleDeActiveCtxPb trampleDeActiveCtxPb = new TrampleDeActiveCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.TrampleDeActive)
				{
					trampleDeActiveCtxPb.MergeFrom(TrampleDeActive);
				}
				input.ReadMessage((IMessage)(object)trampleDeActiveCtxPb);
				TrampleDeActive = trampleDeActiveCtxPb;
				break;
			}
			case 338u:
			{
				RenjuCompleteActionCtxPb renjuCompleteActionCtxPb = new RenjuCompleteActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RenjuCompleteAction)
				{
					renjuCompleteActionCtxPb.MergeFrom(RenjuCompleteAction);
				}
				input.ReadMessage((IMessage)(object)renjuCompleteActionCtxPb);
				RenjuCompleteAction = renjuCompleteActionCtxPb;
				break;
			}
			case 346u:
			{
				JigsawFoundationMatchedActionCtxPb jigsawFoundationMatchedActionCtxPb = new JigsawFoundationMatchedActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedAction)
				{
					jigsawFoundationMatchedActionCtxPb.MergeFrom(JigsawFoundationMatchedAction);
				}
				input.ReadMessage((IMessage)(object)jigsawFoundationMatchedActionCtxPb);
				JigsawFoundationMatchedAction = jigsawFoundationMatchedActionCtxPb;
				break;
			}
			case 354u:
			{
				JigsawFoundationUnMatchedActionCtxPb jigsawFoundationUnMatchedActionCtxPb = new JigsawFoundationUnMatchedActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationUnMatchedActionCtx)
				{
					jigsawFoundationUnMatchedActionCtxPb.MergeFrom(JigsawFoundationUnMatchedActionCtx);
				}
				input.ReadMessage((IMessage)(object)jigsawFoundationUnMatchedActionCtxPb);
				JigsawFoundationUnMatchedActionCtx = jigsawFoundationUnMatchedActionCtxPb;
				break;
			}
			case 362u:
			{
				HookLockPointActionCtxPb hookLockPointActionCtxPb = new HookLockPointActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.HookLockPointAction)
				{
					hookLockPointActionCtxPb.MergeFrom(HookLockPointAction);
				}
				input.ReadMessage((IMessage)(object)hookLockPointActionCtxPb);
				HookLockPointAction = hookLockPointActionCtxPb;
				break;
			}
			case 370u:
			{
				ClientTriggerActionCtxPb clientTriggerActionCtxPb = new ClientTriggerActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ClientTriggerAction)
				{
					clientTriggerActionCtxPb.MergeFrom(ClientTriggerAction);
				}
				input.ReadMessage((IMessage)(object)clientTriggerActionCtxPb);
				ClientTriggerAction = clientTriggerActionCtxPb;
				break;
			}
			case 378u:
			{
				ExploreSkillCustomCtxPb exploreSkillCustomCtxPb = new ExploreSkillCustomCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillCustomAction)
				{
					exploreSkillCustomCtxPb.MergeFrom(ExploreSkillCustomAction);
				}
				input.ReadMessage((IMessage)(object)exploreSkillCustomCtxPb);
				ExploreSkillCustomAction = exploreSkillCustomCtxPb;
				break;
			}
			case 386u:
			{
				JigsawFoundationMatchedConditionActionCtxPb jigsawFoundationMatchedConditionActionCtxPb = new JigsawFoundationMatchedConditionActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.JigsawFoundationMatchedConditionAction)
				{
					jigsawFoundationMatchedConditionActionCtxPb.MergeFrom(JigsawFoundationMatchedConditionAction);
				}
				input.ReadMessage((IMessage)(object)jigsawFoundationMatchedConditionActionCtxPb);
				JigsawFoundationMatchedConditionAction = jigsawFoundationMatchedConditionActionCtxPb;
				break;
			}
			case 394u:
			{
				LevelPlayDestroyActionCtxPb levelPlayDestroyActionCtxPb = new LevelPlayDestroyActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LevelPlayDestroyAction)
				{
					levelPlayDestroyActionCtxPb.MergeFrom(LevelPlayDestroyAction);
				}
				input.ReadMessage((IMessage)(object)levelPlayDestroyActionCtxPb);
				LevelPlayDestroyAction = levelPlayDestroyActionCtxPb;
				break;
			}
			case 402u:
			{
				TemplateSpawnerActionCtxPb templateSpawnerActionCtxPb = new TemplateSpawnerActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.TemplateSpawnerAction)
				{
					templateSpawnerActionCtxPb.MergeFrom(TemplateSpawnerAction);
				}
				input.ReadMessage((IMessage)(object)templateSpawnerActionCtxPb);
				TemplateSpawnerAction = templateSpawnerActionCtxPb;
				break;
			}
			case 410u:
			{
				QuestDestroyActionCtxPb questDestroyActionCtxPb = new QuestDestroyActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.QuestDestroyAction)
				{
					questDestroyActionCtxPb.MergeFrom(QuestDestroyAction);
				}
				input.ReadMessage((IMessage)(object)questDestroyActionCtxPb);
				QuestDestroyAction = questDestroyActionCtxPb;
				break;
			}
			case 418u:
			{
				CompositionConditionEnterActionCtxPb compositionConditionEnterActionCtxPb = new CompositionConditionEnterActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.CompositionConditionEnterAction)
				{
					compositionConditionEnterActionCtxPb.MergeFrom(CompositionConditionEnterAction);
				}
				input.ReadMessage((IMessage)(object)compositionConditionEnterActionCtxPb);
				CompositionConditionEnterAction = compositionConditionEnterActionCtxPb;
				break;
			}
			case 426u:
			{
				TargetGearHitPartCtxPb targetGearHitPartCtxPb = new TargetGearHitPartCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearHitPartCtxAction)
				{
					targetGearHitPartCtxPb.MergeFrom(TargetGearHitPartCtxAction);
				}
				input.ReadMessage((IMessage)(object)targetGearHitPartCtxPb);
				TargetGearHitPartCtxAction = targetGearHitPartCtxPb;
				break;
			}
			case 434u:
			{
				GlobalFixCtxPb globalFixCtxPb = new GlobalFixCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.GlobalFix)
				{
					globalFixCtxPb.MergeFrom(GlobalFix);
				}
				input.ReadMessage((IMessage)(object)globalFixCtxPb);
				GlobalFix = globalFixCtxPb;
				break;
			}
			case 442u:
			{
				StuckCheckCtxPb stuckCheckCtxPb = new StuckCheckCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.StuckCheckCtxPb)
				{
					stuckCheckCtxPb.MergeFrom(StuckCheckCtxPb);
				}
				input.ReadMessage((IMessage)(object)stuckCheckCtxPb);
				StuckCheckCtxPb = stuckCheckCtxPb;
				break;
			}
			case 450u:
			{
				EntityAfterConditionActionCtxPb entityAfterConditionActionCtxPb = new EntityAfterConditionActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.AfterConditionActionCtxPb)
				{
					entityAfterConditionActionCtxPb.MergeFrom(AfterConditionActionCtxPb);
				}
				input.ReadMessage((IMessage)(object)entityAfterConditionActionCtxPb);
				AfterConditionActionCtxPb = entityAfterConditionActionCtxPb;
				break;
			}
			case 466u:
			{
				MotorSliderCtxPb motorSliderCtxPb = new MotorSliderCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.MotorSliderCtxPb)
				{
					motorSliderCtxPb.MergeFrom(MotorSliderCtxPb);
				}
				input.ReadMessage((IMessage)(object)motorSliderCtxPb);
				MotorSliderCtxPb = motorSliderCtxPb;
				break;
			}
			case 474u:
			{
				RollBlockGamePlayActionCtxPb rollBlockGamePlayActionCtxPb = new RollBlockGamePlayActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RollBlockGamePlayActionCtxPb)
				{
					rollBlockGamePlayActionCtxPb.MergeFrom(RollBlockGamePlayActionCtxPb);
				}
				input.ReadMessage((IMessage)(object)rollBlockGamePlayActionCtxPb);
				RollBlockGamePlayActionCtxPb = rollBlockGamePlayActionCtxPb;
				break;
			}
			case 482u:
			{
				TransferCtxPb transferCtxPb = new TransferCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.TransferCtxPb)
				{
					transferCtxPb.MergeFrom(TransferCtxPb);
				}
				input.ReadMessage((IMessage)(object)transferCtxPb);
				TransferCtxPb = transferCtxPb;
				break;
			}
			case 490u:
			{
				DynamicEntityRewardCtxPb dynamicEntityRewardCtxPb = new DynamicEntityRewardCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.DynamicEntityRewardCtxPb)
				{
					dynamicEntityRewardCtxPb.MergeFrom(DynamicEntityRewardCtxPb);
				}
				input.ReadMessage((IMessage)(object)dynamicEntityRewardCtxPb);
				DynamicEntityRewardCtxPb = dynamicEntityRewardCtxPb;
				break;
			}
			case 498u:
			{
				BeamCastHitPlayerActionCtxPb beamCastHitPlayerActionCtxPb = new BeamCastHitPlayerActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.BeamCastHitPlayerActionCtxPb)
				{
					beamCastHitPlayerActionCtxPb.MergeFrom(BeamCastHitPlayerActionCtxPb);
				}
				input.ReadMessage((IMessage)(object)beamCastHitPlayerActionCtxPb);
				BeamCastHitPlayerActionCtxPb = beamCastHitPlayerActionCtxPb;
				break;
			}
			case 506u:
			{
				ExploreSkillActionCtxPb exploreSkillActionCtxPb = new ExploreSkillActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillAction)
				{
					exploreSkillActionCtxPb.MergeFrom(ExploreSkillAction);
				}
				input.ReadMessage((IMessage)(object)exploreSkillActionCtxPb);
				ExploreSkillAction = exploreSkillActionCtxPb;
				break;
			}
			case 514u:
			{
				PlayEnterOrExitPollutionRangeCtxPb playEnterOrExitPollutionRangeCtxPb = new PlayEnterOrExitPollutionRangeCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.PollutionRangeAction)
				{
					playEnterOrExitPollutionRangeCtxPb.MergeFrom(PollutionRangeAction);
				}
				input.ReadMessage((IMessage)(object)playEnterOrExitPollutionRangeCtxPb);
				PollutionRangeAction = playEnterOrExitPollutionRangeCtxPb;
				break;
			}
			case 522u:
			{
				EntityQuickHackSkillCtxPb entityQuickHackSkillCtxPb = new EntityQuickHackSkillCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EntityQuickHackSkillAction)
				{
					entityQuickHackSkillCtxPb.MergeFrom(EntityQuickHackSkillAction);
				}
				input.ReadMessage((IMessage)(object)entityQuickHackSkillCtxPb);
				EntityQuickHackSkillAction = entityQuickHackSkillCtxPb;
				break;
			}
			case 530u:
			{
				RecallQuestActiveActionCtxPb recallQuestActiveActionCtxPb = new RecallQuestActiveActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestActiveAction)
				{
					recallQuestActiveActionCtxPb.MergeFrom(RecallQuestActiveAction);
				}
				input.ReadMessage((IMessage)(object)recallQuestActiveActionCtxPb);
				RecallQuestActiveAction = recallQuestActiveActionCtxPb;
				break;
			}
			case 538u:
			{
				RecallQuestAcceptActionCtxPb recallQuestAcceptActionCtxPb = new RecallQuestAcceptActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestAcceptAction)
				{
					recallQuestAcceptActionCtxPb.MergeFrom(RecallQuestAcceptAction);
				}
				input.ReadMessage((IMessage)(object)recallQuestAcceptActionCtxPb);
				RecallQuestAcceptAction = recallQuestAcceptActionCtxPb;
				break;
			}
			case 546u:
			{
				RecallQuestFinishActionCtxPb recallQuestFinishActionCtxPb = new RecallQuestFinishActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestFinishAction)
				{
					recallQuestFinishActionCtxPb.MergeFrom(RecallQuestFinishAction);
				}
				input.ReadMessage((IMessage)(object)recallQuestFinishActionCtxPb);
				RecallQuestFinishAction = recallQuestFinishActionCtxPb;
				break;
			}
			case 554u:
			{
				RecallQuestDestroyActionCtxPb recallQuestDestroyActionCtxPb = new RecallQuestDestroyActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.RecallQuestDestroyAction)
				{
					recallQuestDestroyActionCtxPb.MergeFrom(RecallQuestDestroyAction);
				}
				input.ReadMessage((IMessage)(object)recallQuestDestroyActionCtxPb);
				RecallQuestDestroyAction = recallQuestDestroyActionCtxPb;
				break;
			}
			case 27210u:
			{
				EdDebugEnterActionCtxPb edDebugEnterActionCtxPb = new EdDebugEnterActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.EdDebugEnterAction)
				{
					edDebugEnterActionCtxPb.MergeFrom(EdDebugEnterAction);
				}
				input.ReadMessage((IMessage)(object)edDebugEnterActionCtxPb);
				EdDebugEnterAction = edDebugEnterActionCtxPb;
				break;
			}
			case 28010u:
			{
				CasketTriggerCtxPb casketTriggerCtxPb = new CasketTriggerCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.CasketTrigger)
				{
					casketTriggerCtxPb.MergeFrom(CasketTrigger);
				}
				input.ReadMessage((IMessage)(object)casketTriggerCtxPb);
				CasketTrigger = casketTriggerCtxPb;
				break;
			}
			case 28018u:
			{
				FoundationOperateActionCtxPb foundationOperateActionCtxPb = new FoundationOperateActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.FoundationOperateAction)
				{
					foundationOperateActionCtxPb.MergeFrom(FoundationOperateAction);
				}
				input.ReadMessage((IMessage)(object)foundationOperateActionCtxPb);
				FoundationOperateAction = foundationOperateActionCtxPb;
				break;
			}
			case 29610u:
			{
				TargetGearActionByHitTypeCtxPb targetGearActionByHitTypeCtxPb = new TargetGearActionByHitTypeCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.TargetGearActionByHitTypeAction)
				{
					targetGearActionByHitTypeCtxPb.MergeFrom(TargetGearActionByHitTypeAction);
				}
				input.ReadMessage((IMessage)(object)targetGearActionByHitTypeCtxPb);
				TargetGearActionByHitTypeAction = targetGearActionByHitTypeCtxPb;
				break;
			}
			case 29618u:
			{
				LongPressInteractActionCtxPb longPressInteractActionCtxPb = new LongPressInteractActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.LongPressInteractActionCtxPb)
				{
					longPressInteractActionCtxPb.MergeFrom(LongPressInteractActionCtxPb);
				}
				input.ReadMessage((IMessage)(object)longPressInteractActionCtxPb);
				LongPressInteractActionCtxPb = longPressInteractActionCtxPb;
				break;
			}
			case 32010u:
			{
				FollowShooterInteractPointActionCtxPb followShooterInteractPointActionCtxPb = new FollowShooterInteractPointActionCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.FollowShooterInteractPointAction)
				{
					followShooterInteractPointActionCtxPb.MergeFrom(FollowShooterInteractPointAction);
				}
				input.ReadMessage((IMessage)(object)followShooterInteractPointActionCtxPb);
				FollowShooterInteractPointAction = followShooterInteractPointActionCtxPb;
				break;
			}
			case 32018u:
			{
				ExploreSkillActionGroupCtxPb exploreSkillActionGroupCtxPb = new ExploreSkillActionGroupCtxPb();
				if (ctxInfoCase_ == CtxInfoOneofCase.ExploreSkillActionGroup)
				{
					exploreSkillActionGroupCtxPb.MergeFrom(ExploreSkillActionGroup);
				}
				input.ReadMessage((IMessage)(object)exploreSkillActionGroupCtxPb);
				ExploreSkillActionGroup = exploreSkillActionGroupCtxPb;
				break;
			}
			}
		}
	}
}
