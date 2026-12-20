using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.Ai;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatRequestData : IMessage<CombatRequestData>, IMessage, IEquatable<CombatRequestData>, IDeepCloneable<CombatRequestData>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		CreateBulletRequest = 3,
		DestroyBulletRequest = 4,
		DamageExecuteRequest = 5,
		ApplyGameplayEffectRequest = 6,
		RemoveGameplayEffectRequest = 7,
		HitRequest = 8,
		HitEndRequest = 9,
		SkillRequest = 10,
		UseSkillRequest = 11,
		EndSkillRequest = 12,
		PartUpdateRequest = 13,
		MaterialRequest = 14,
		GameplayCueRequest = 15,
		EntityIsVisibleRequest = 16,
		SwitchCharacterStateRequest = 17,
		LogicStateInitRequest = 18,
		SwitchLogicStateRequest = 19,
		AnimationStateChangedRequest = 20,
		AnimationStateInitRequest = 21,
		ModifyBulletParamsRequest = 22,
		DrownRequest = 23,
		OrderApplyBuffRequest = 24,
		OrderRemoveBuffRequest = 25,
		ActivateBuffRequest = 26,
		OrderRemoveBuffByTagsRequest = 27,
		AiInformationRequest = 28,
		ToughCalcExtraRatioChangeRequest = 29,
		BattleStateChangeRequest = 30,
		AnimationGameplayTagRequest = 31,
		BoneVisibleChangeRequest = 32,
		AiBlackboardsRequest = 33,
		AiBlackboardCdRequest = 34,
		AiHateRequest = 35,
		MonsterBoomRequest = 36,
		CaughtRequest = 37,
		EntityStaticHookMoveRequest = 38,
		ChangeStateRequest = 39,
		ChangeStateConfirmRequest = 40,
		FsmConditionPassRequest = 41,
		BuffStackCountRequest = 42,
		ANStartRequest = 43,
		UseSkillFailRequest = 44,
		EnterViewDirectionRequest = 45,
		ExitViewDirectionRequest = 46,
		PassiveSkillAddRequest = 47,
		InterruptSkillInDelayRequest = 49,
		TriggerExitSkillRequest = 50,
		ActorVisibleRequest = 55,
		BuffEffectRequest = 56,
		FragileChangeRequest = 57,
		RTimeStopRequest = 58,
		DrownEndTeleportRequest = 59,
		MonsterDrownRequest = 60,
		PassiveSkillRemoveRequest = 61,
		RTimeStopInstRequest = 62,
		FsmStateBehaviorRequest = 63,
		FsmPlayMontageRequest = 64,
		RTimeStopAnimRequest = 65,
		SwitchRoleRequest = 66,
		GameplayTagRequest = 67,
		ExecuteQteRequest = 68,
		CombineEntitiesRequest = 69,
		DissolveCombineRelationRequest = 70,
		ClientCurrentRoleReportRequest = 71,
		GaSwitchCommonEnemyProCampRequest = 72,
		ChangeSummonEntityStateRequest = 73,
		RoleTrialSceneRollbackRequest = 74,
		CombatMaxCaseMessageRequest = 99
	}

	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 1;

	private CombatCommon combatCommon_;

	public const int RequestIdFieldNumber = 2;

	private int requestId_;

	public const int CreateBulletRequestFieldNumber = 3;

	public const int DestroyBulletRequestFieldNumber = 4;

	public const int DamageExecuteRequestFieldNumber = 5;

	public const int ApplyGameplayEffectRequestFieldNumber = 6;

	public const int RemoveGameplayEffectRequestFieldNumber = 7;

	public const int HitRequestFieldNumber = 8;

	public const int HitEndRequestFieldNumber = 9;

	public const int SkillRequestFieldNumber = 10;

	public const int UseSkillRequestFieldNumber = 11;

	public const int EndSkillRequestFieldNumber = 12;

	public const int PartUpdateRequestFieldNumber = 13;

	public const int MaterialRequestFieldNumber = 14;

	public const int GameplayCueRequestFieldNumber = 15;

	public const int EntityIsVisibleRequestFieldNumber = 16;

	public const int SwitchCharacterStateRequestFieldNumber = 17;

	public const int LogicStateInitRequestFieldNumber = 18;

	public const int SwitchLogicStateRequestFieldNumber = 19;

	public const int AnimationStateChangedRequestFieldNumber = 20;

	public const int AnimationStateInitRequestFieldNumber = 21;

	public const int ModifyBulletParamsRequestFieldNumber = 22;

	public const int DrownRequestFieldNumber = 23;

	public const int OrderApplyBuffRequestFieldNumber = 24;

	public const int OrderRemoveBuffRequestFieldNumber = 25;

	public const int ActivateBuffRequestFieldNumber = 26;

	public const int OrderRemoveBuffByTagsRequestFieldNumber = 27;

	public const int AiInformationRequestFieldNumber = 28;

	public const int ToughCalcExtraRatioChangeRequestFieldNumber = 29;

	public const int BattleStateChangeRequestFieldNumber = 30;

	public const int AnimationGameplayTagRequestFieldNumber = 31;

	public const int BoneVisibleChangeRequestFieldNumber = 32;

	public const int AiBlackboardsRequestFieldNumber = 33;

	public const int AiBlackboardCdRequestFieldNumber = 34;

	public const int AiHateRequestFieldNumber = 35;

	public const int MonsterBoomRequestFieldNumber = 36;

	public const int CaughtRequestFieldNumber = 37;

	public const int EntityStaticHookMoveRequestFieldNumber = 38;

	public const int ChangeStateRequestFieldNumber = 39;

	public const int ChangeStateConfirmRequestFieldNumber = 40;

	public const int FsmConditionPassRequestFieldNumber = 41;

	public const int BuffStackCountRequestFieldNumber = 42;

	public const int ANStartRequestFieldNumber = 43;

	public const int UseSkillFailRequestFieldNumber = 44;

	public const int EnterViewDirectionRequestFieldNumber = 45;

	public const int ExitViewDirectionRequestFieldNumber = 46;

	public const int PassiveSkillAddRequestFieldNumber = 47;

	public const int InterruptSkillInDelayRequestFieldNumber = 49;

	public const int TriggerExitSkillRequestFieldNumber = 50;

	public const int ActorVisibleRequestFieldNumber = 55;

	public const int BuffEffectRequestFieldNumber = 56;

	public const int FragileChangeRequestFieldNumber = 57;

	public const int RTimeStopRequestFieldNumber = 58;

	public const int DrownEndTeleportRequestFieldNumber = 59;

	public const int MonsterDrownRequestFieldNumber = 60;

	public const int PassiveSkillRemoveRequestFieldNumber = 61;

	public const int RTimeStopInstRequestFieldNumber = 62;

	public const int FsmStateBehaviorRequestFieldNumber = 63;

	public const int FsmPlayMontageRequestFieldNumber = 64;

	public const int RTimeStopAnimRequestFieldNumber = 65;

	public const int SwitchRoleRequestFieldNumber = 66;

	public const int GameplayTagRequestFieldNumber = 67;

	public const int ExecuteQteRequestFieldNumber = 68;

	public const int CombineEntitiesRequestFieldNumber = 69;

	public const int DissolveCombineRelationRequestFieldNumber = 70;

	public const int ClientCurrentRoleReportRequestFieldNumber = 71;

	public const int GaSwitchCommonEnemyProCampRequestFieldNumber = 72;

	public const int ChangeSummonEntityStateRequestFieldNumber = 73;

	public const int RoleTrialSceneRollbackRequestFieldNumber = 74;

	public const int CombatMaxCaseMessageRequestFieldNumber = 99;

	private object message_;

	private MessageOneofCase messageCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RequestId
	{
		get
		{
			return requestId_;
		}
		set
		{
			requestId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletRequest CreateBulletRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CreateBulletRequest)
			{
				return null;
			}
			return (CreateBulletRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CreateBulletRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletRequest DestroyBulletRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DestroyBulletRequest)
			{
				return null;
			}
			return (DestroyBulletRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DestroyBulletRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteRequest DamageExecuteRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DamageExecuteRequest)
			{
				return null;
			}
			return (DamageExecuteRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DamageExecuteRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectRequest ApplyGameplayEffectRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyGameplayEffectRequest)
			{
				return null;
			}
			return (ApplyGameplayEffectRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyGameplayEffectRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectRequest RemoveGameplayEffectRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveGameplayEffectRequest)
			{
				return null;
			}
			return (RemoveGameplayEffectRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveGameplayEffectRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitRequest HitRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.HitRequest)
			{
				return null;
			}
			return (HitRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.HitRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitEndRequest HitEndRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.HitEndRequest)
			{
				return null;
			}
			return (HitEndRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.HitEndRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillRequest SkillRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SkillRequest)
			{
				return null;
			}
			return (SkillRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SkillRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillRequest UseSkillRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.UseSkillRequest)
			{
				return null;
			}
			return (UseSkillRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.UseSkillRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillRequest EndSkillRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EndSkillRequest)
			{
				return null;
			}
			return (EndSkillRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EndSkillRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartUpdateRequest PartUpdateRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PartUpdateRequest)
			{
				return null;
			}
			return (PartUpdateRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PartUpdateRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialRequest MaterialRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MaterialRequest)
			{
				return null;
			}
			return (MaterialRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MaterialRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayCueRequest GameplayCueRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayCueRequest)
			{
				return null;
			}
			return (GameplayCueRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayCueRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityIsVisibleRequest EntityIsVisibleRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityIsVisibleRequest)
			{
				return null;
			}
			return (EntityIsVisibleRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityIsVisibleRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStateRequest SwitchCharacterStateRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchCharacterStateRequest)
			{
				return null;
			}
			return (SwitchCharacterStateRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchCharacterStateRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateInitRequest LogicStateInitRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.LogicStateInitRequest)
			{
				return null;
			}
			return (LogicStateInitRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.LogicStateInitRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStateRequest SwitchLogicStateRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchLogicStateRequest)
			{
				return null;
			}
			return (SwitchLogicStateRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchLogicStateRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedRequest AnimationStateChangedRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateChangedRequest)
			{
				return null;
			}
			return (AnimationStateChangedRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateChangedRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitRequest AnimationStateInitRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateInitRequest)
			{
				return null;
			}
			return (AnimationStateInitRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateInitRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsRequest ModifyBulletParamsRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ModifyBulletParamsRequest)
			{
				return null;
			}
			return (ModifyBulletParamsRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ModifyBulletParamsRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownRequest DrownRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownRequest)
			{
				return null;
			}
			return (DrownRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffRequest OrderApplyBuffRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderApplyBuffRequest)
			{
				return null;
			}
			return (OrderApplyBuffRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderApplyBuffRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffRequest OrderRemoveBuffRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderRemoveBuffRequest)
			{
				return null;
			}
			return (OrderRemoveBuffRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderRemoveBuffRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateBuffRequest ActivateBuffRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActivateBuffRequest)
			{
				return null;
			}
			return (ActivateBuffRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActivateBuffRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffByTagsRequest OrderRemoveBuffByTagsRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderRemoveBuffByTagsRequest)
			{
				return null;
			}
			return (OrderRemoveBuffByTagsRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderRemoveBuffByTagsRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformationRequest AiInformationRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiInformationRequest)
			{
				return null;
			}
			return (AiInformationRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiInformationRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToughCalcExtraRatioChangeRequest ToughCalcExtraRatioChangeRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ToughCalcExtraRatioChangeRequest)
			{
				return null;
			}
			return (ToughCalcExtraRatioChangeRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ToughCalcExtraRatioChangeRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStateChangeRequest BattleStateChangeRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BattleStateChangeRequest)
			{
				return null;
			}
			return (BattleStateChangeRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BattleStateChangeRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagRequest AnimationGameplayTagRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationGameplayTagRequest)
			{
				return null;
			}
			return (AnimationGameplayTagRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationGameplayTagRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangeRequest BoneVisibleChangeRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BoneVisibleChangeRequest)
			{
				return null;
			}
			return (BoneVisibleChangeRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BoneVisibleChangeRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardsRequest AiBlackboardsRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardsRequest)
			{
				return null;
			}
			return (AiBlackboardsRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardsRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdRequest AiBlackboardCdRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardCdRequest)
			{
				return null;
			}
			return (AiBlackboardCdRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardCdRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiHateRequest AiHateRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiHateRequest)
			{
				return null;
			}
			return (AiHateRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiHateRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterBoomRequest MonsterBoomRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MonsterBoomRequest)
			{
				return null;
			}
			return (MonsterBoomRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MonsterBoomRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtRequest CaughtRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CaughtRequest)
			{
				return null;
			}
			return (CaughtRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CaughtRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMoveRequest EntityStaticHookMoveRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityStaticHookMoveRequest)
			{
				return null;
			}
			return (EntityStaticHookMoveRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityStaticHookMoveRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateRequest ChangeStateRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateRequest)
			{
				return null;
			}
			return (ChangeStateRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmRequest ChangeStateConfirmRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateConfirmRequest)
			{
				return null;
			}
			return (ChangeStateConfirmRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateConfirmRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmConditionPassRequest FsmConditionPassRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmConditionPassRequest)
			{
				return null;
			}
			return (FsmConditionPassRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmConditionPassRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountRequest BuffStackCountRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffStackCountRequest)
			{
				return null;
			}
			return (BuffStackCountRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffStackCountRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartRequest ANStartRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ANStartRequest)
			{
				return null;
			}
			return (ANStartRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ANStartRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillFailRequest UseSkillFailRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.UseSkillFailRequest)
			{
				return null;
			}
			return (UseSkillFailRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.UseSkillFailRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterViewDirectionRequest EnterViewDirectionRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EnterViewDirectionRequest)
			{
				return null;
			}
			return (EnterViewDirectionRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EnterViewDirectionRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExitViewDirectionRequest ExitViewDirectionRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExitViewDirectionRequest)
			{
				return null;
			}
			return (ExitViewDirectionRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExitViewDirectionRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddRequest PassiveSkillAddRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillAddRequest)
			{
				return null;
			}
			return (PassiveSkillAddRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillAddRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InterruptSkillInDelayRequest InterruptSkillInDelayRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.InterruptSkillInDelayRequest)
			{
				return null;
			}
			return (InterruptSkillInDelayRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.InterruptSkillInDelayRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerExitSkillRequest TriggerExitSkillRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.TriggerExitSkillRequest)
			{
				return null;
			}
			return (TriggerExitSkillRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.TriggerExitSkillRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActorVisibleRequest ActorVisibleRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActorVisibleRequest)
			{
				return null;
			}
			return (ActorVisibleRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActorVisibleRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectRequest BuffEffectRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffEffectRequest)
			{
				return null;
			}
			return (BuffEffectRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffEffectRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FragileChangeRequest FragileChangeRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FragileChangeRequest)
			{
				return null;
			}
			return (FragileChangeRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FragileChangeRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopRequest RTimeStopRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopRequest)
			{
				return null;
			}
			return (RTimeStopRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownEndTeleportRequest DrownEndTeleportRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownEndTeleportRequest)
			{
				return null;
			}
			return (DrownEndTeleportRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownEndTeleportRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterDrownRequest MonsterDrownRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MonsterDrownRequest)
			{
				return null;
			}
			return (MonsterDrownRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MonsterDrownRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillRemoveRequest PassiveSkillRemoveRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillRemoveRequest)
			{
				return null;
			}
			return (PassiveSkillRemoveRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillRemoveRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopInstRequest RTimeStopInstRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopInstRequest)
			{
				return null;
			}
			return (RTimeStopInstRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopInstRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateBehaviorRequest FsmStateBehaviorRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmStateBehaviorRequest)
			{
				return null;
			}
			return (FsmStateBehaviorRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmStateBehaviorRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmPlayMontageRequest FsmPlayMontageRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmPlayMontageRequest)
			{
				return null;
			}
			return (FsmPlayMontageRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmPlayMontageRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopAnimRequest RTimeStopAnimRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopAnimRequest)
			{
				return null;
			}
			return (RTimeStopAnimRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopAnimRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleRequest SwitchRoleRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchRoleRequest)
			{
				return null;
			}
			return (SwitchRoleRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchRoleRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagRequest GameplayTagRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayTagRequest)
			{
				return null;
			}
			return (GameplayTagRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayTagRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQteRequest ExecuteQteRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExecuteQteRequest)
			{
				return null;
			}
			return (ExecuteQteRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExecuteQteRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombineEntitiesRequest CombineEntitiesRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombineEntitiesRequest)
			{
				return null;
			}
			return (CombineEntitiesRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombineEntitiesRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DissolveCombineRelationRequest DissolveCombineRelationRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DissolveCombineRelationRequest)
			{
				return null;
			}
			return (DissolveCombineRelationRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DissolveCombineRelationRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientCurrentRoleReportRequest ClientCurrentRoleReportRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ClientCurrentRoleReportRequest)
			{
				return null;
			}
			return (ClientCurrentRoleReportRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ClientCurrentRoleReportRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GaSwitchCommonEnemyProCampRequest GaSwitchCommonEnemyProCampRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GaSwitchCommonEnemyProCampRequest)
			{
				return null;
			}
			return (GaSwitchCommonEnemyProCampRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GaSwitchCommonEnemyProCampRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSummonEntityStateRequest ChangeSummonEntityStateRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeSummonEntityStateRequest)
			{
				return null;
			}
			return (ChangeSummonEntityStateRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeSummonEntityStateRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialSceneRollbackRequest RoleTrialSceneRollbackRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RoleTrialSceneRollbackRequest)
			{
				return null;
			}
			return (RoleTrialSceneRollbackRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RoleTrialSceneRollbackRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatMaxCaseMessageRequest CombatMaxCaseMessageRequest
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatMaxCaseMessageRequest)
			{
				return null;
			}
			return (CombatMaxCaseMessageRequest)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatMaxCaseMessageRequest : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatRequestData Create()
	{
		return new CombatRequestData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatRequestData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatRequestData(CombatRequestData other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		requestId_ = other.requestId_;
		switch (other.MessageCase)
		{
		case MessageOneofCase.CreateBulletRequest:
			CreateBulletRequest = other.CreateBulletRequest.Clone();
			break;
		case MessageOneofCase.DestroyBulletRequest:
			DestroyBulletRequest = other.DestroyBulletRequest.Clone();
			break;
		case MessageOneofCase.DamageExecuteRequest:
			DamageExecuteRequest = other.DamageExecuteRequest.Clone();
			break;
		case MessageOneofCase.ApplyGameplayEffectRequest:
			ApplyGameplayEffectRequest = other.ApplyGameplayEffectRequest.Clone();
			break;
		case MessageOneofCase.RemoveGameplayEffectRequest:
			RemoveGameplayEffectRequest = other.RemoveGameplayEffectRequest.Clone();
			break;
		case MessageOneofCase.HitRequest:
			HitRequest = other.HitRequest.Clone();
			break;
		case MessageOneofCase.HitEndRequest:
			HitEndRequest = other.HitEndRequest.Clone();
			break;
		case MessageOneofCase.SkillRequest:
			SkillRequest = other.SkillRequest.Clone();
			break;
		case MessageOneofCase.UseSkillRequest:
			UseSkillRequest = other.UseSkillRequest.Clone();
			break;
		case MessageOneofCase.EndSkillRequest:
			EndSkillRequest = other.EndSkillRequest.Clone();
			break;
		case MessageOneofCase.PartUpdateRequest:
			PartUpdateRequest = other.PartUpdateRequest.Clone();
			break;
		case MessageOneofCase.MaterialRequest:
			MaterialRequest = other.MaterialRequest.Clone();
			break;
		case MessageOneofCase.GameplayCueRequest:
			GameplayCueRequest = other.GameplayCueRequest.Clone();
			break;
		case MessageOneofCase.EntityIsVisibleRequest:
			EntityIsVisibleRequest = other.EntityIsVisibleRequest.Clone();
			break;
		case MessageOneofCase.SwitchCharacterStateRequest:
			SwitchCharacterStateRequest = other.SwitchCharacterStateRequest.Clone();
			break;
		case MessageOneofCase.LogicStateInitRequest:
			LogicStateInitRequest = other.LogicStateInitRequest.Clone();
			break;
		case MessageOneofCase.SwitchLogicStateRequest:
			SwitchLogicStateRequest = other.SwitchLogicStateRequest.Clone();
			break;
		case MessageOneofCase.AnimationStateChangedRequest:
			AnimationStateChangedRequest = other.AnimationStateChangedRequest.Clone();
			break;
		case MessageOneofCase.AnimationStateInitRequest:
			AnimationStateInitRequest = other.AnimationStateInitRequest.Clone();
			break;
		case MessageOneofCase.ModifyBulletParamsRequest:
			ModifyBulletParamsRequest = other.ModifyBulletParamsRequest.Clone();
			break;
		case MessageOneofCase.DrownRequest:
			DrownRequest = other.DrownRequest.Clone();
			break;
		case MessageOneofCase.OrderApplyBuffRequest:
			OrderApplyBuffRequest = other.OrderApplyBuffRequest.Clone();
			break;
		case MessageOneofCase.OrderRemoveBuffRequest:
			OrderRemoveBuffRequest = other.OrderRemoveBuffRequest.Clone();
			break;
		case MessageOneofCase.ActivateBuffRequest:
			ActivateBuffRequest = other.ActivateBuffRequest.Clone();
			break;
		case MessageOneofCase.OrderRemoveBuffByTagsRequest:
			OrderRemoveBuffByTagsRequest = other.OrderRemoveBuffByTagsRequest.Clone();
			break;
		case MessageOneofCase.AiInformationRequest:
			AiInformationRequest = other.AiInformationRequest.Clone();
			break;
		case MessageOneofCase.ToughCalcExtraRatioChangeRequest:
			ToughCalcExtraRatioChangeRequest = other.ToughCalcExtraRatioChangeRequest.Clone();
			break;
		case MessageOneofCase.BattleStateChangeRequest:
			BattleStateChangeRequest = other.BattleStateChangeRequest.Clone();
			break;
		case MessageOneofCase.AnimationGameplayTagRequest:
			AnimationGameplayTagRequest = other.AnimationGameplayTagRequest.Clone();
			break;
		case MessageOneofCase.BoneVisibleChangeRequest:
			BoneVisibleChangeRequest = other.BoneVisibleChangeRequest.Clone();
			break;
		case MessageOneofCase.AiBlackboardsRequest:
			AiBlackboardsRequest = other.AiBlackboardsRequest.Clone();
			break;
		case MessageOneofCase.AiBlackboardCdRequest:
			AiBlackboardCdRequest = other.AiBlackboardCdRequest.Clone();
			break;
		case MessageOneofCase.AiHateRequest:
			AiHateRequest = other.AiHateRequest.Clone();
			break;
		case MessageOneofCase.MonsterBoomRequest:
			MonsterBoomRequest = other.MonsterBoomRequest.Clone();
			break;
		case MessageOneofCase.CaughtRequest:
			CaughtRequest = other.CaughtRequest.Clone();
			break;
		case MessageOneofCase.EntityStaticHookMoveRequest:
			EntityStaticHookMoveRequest = other.EntityStaticHookMoveRequest.Clone();
			break;
		case MessageOneofCase.ChangeStateRequest:
			ChangeStateRequest = other.ChangeStateRequest.Clone();
			break;
		case MessageOneofCase.ChangeStateConfirmRequest:
			ChangeStateConfirmRequest = other.ChangeStateConfirmRequest.Clone();
			break;
		case MessageOneofCase.FsmConditionPassRequest:
			FsmConditionPassRequest = other.FsmConditionPassRequest.Clone();
			break;
		case MessageOneofCase.BuffStackCountRequest:
			BuffStackCountRequest = other.BuffStackCountRequest.Clone();
			break;
		case MessageOneofCase.ANStartRequest:
			ANStartRequest = other.ANStartRequest.Clone();
			break;
		case MessageOneofCase.UseSkillFailRequest:
			UseSkillFailRequest = other.UseSkillFailRequest.Clone();
			break;
		case MessageOneofCase.EnterViewDirectionRequest:
			EnterViewDirectionRequest = other.EnterViewDirectionRequest.Clone();
			break;
		case MessageOneofCase.ExitViewDirectionRequest:
			ExitViewDirectionRequest = other.ExitViewDirectionRequest.Clone();
			break;
		case MessageOneofCase.PassiveSkillAddRequest:
			PassiveSkillAddRequest = other.PassiveSkillAddRequest.Clone();
			break;
		case MessageOneofCase.InterruptSkillInDelayRequest:
			InterruptSkillInDelayRequest = other.InterruptSkillInDelayRequest.Clone();
			break;
		case MessageOneofCase.TriggerExitSkillRequest:
			TriggerExitSkillRequest = other.TriggerExitSkillRequest.Clone();
			break;
		case MessageOneofCase.ActorVisibleRequest:
			ActorVisibleRequest = other.ActorVisibleRequest.Clone();
			break;
		case MessageOneofCase.BuffEffectRequest:
			BuffEffectRequest = other.BuffEffectRequest.Clone();
			break;
		case MessageOneofCase.FragileChangeRequest:
			FragileChangeRequest = other.FragileChangeRequest.Clone();
			break;
		case MessageOneofCase.RTimeStopRequest:
			RTimeStopRequest = other.RTimeStopRequest.Clone();
			break;
		case MessageOneofCase.DrownEndTeleportRequest:
			DrownEndTeleportRequest = other.DrownEndTeleportRequest.Clone();
			break;
		case MessageOneofCase.MonsterDrownRequest:
			MonsterDrownRequest = other.MonsterDrownRequest.Clone();
			break;
		case MessageOneofCase.PassiveSkillRemoveRequest:
			PassiveSkillRemoveRequest = other.PassiveSkillRemoveRequest.Clone();
			break;
		case MessageOneofCase.RTimeStopInstRequest:
			RTimeStopInstRequest = other.RTimeStopInstRequest.Clone();
			break;
		case MessageOneofCase.FsmStateBehaviorRequest:
			FsmStateBehaviorRequest = other.FsmStateBehaviorRequest.Clone();
			break;
		case MessageOneofCase.FsmPlayMontageRequest:
			FsmPlayMontageRequest = other.FsmPlayMontageRequest.Clone();
			break;
		case MessageOneofCase.RTimeStopAnimRequest:
			RTimeStopAnimRequest = other.RTimeStopAnimRequest.Clone();
			break;
		case MessageOneofCase.SwitchRoleRequest:
			SwitchRoleRequest = other.SwitchRoleRequest.Clone();
			break;
		case MessageOneofCase.GameplayTagRequest:
			GameplayTagRequest = other.GameplayTagRequest.Clone();
			break;
		case MessageOneofCase.ExecuteQteRequest:
			ExecuteQteRequest = other.ExecuteQteRequest.Clone();
			break;
		case MessageOneofCase.CombineEntitiesRequest:
			CombineEntitiesRequest = other.CombineEntitiesRequest.Clone();
			break;
		case MessageOneofCase.DissolveCombineRelationRequest:
			DissolveCombineRelationRequest = other.DissolveCombineRelationRequest.Clone();
			break;
		case MessageOneofCase.ClientCurrentRoleReportRequest:
			ClientCurrentRoleReportRequest = other.ClientCurrentRoleReportRequest.Clone();
			break;
		case MessageOneofCase.GaSwitchCommonEnemyProCampRequest:
			GaSwitchCommonEnemyProCampRequest = other.GaSwitchCommonEnemyProCampRequest.Clone();
			break;
		case MessageOneofCase.ChangeSummonEntityStateRequest:
			ChangeSummonEntityStateRequest = other.ChangeSummonEntityStateRequest.Clone();
			break;
		case MessageOneofCase.RoleTrialSceneRollbackRequest:
			RoleTrialSceneRollbackRequest = other.RoleTrialSceneRollbackRequest.Clone();
			break;
		case MessageOneofCase.CombatMaxCaseMessageRequest:
			CombatMaxCaseMessageRequest = other.CombatMaxCaseMessageRequest.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatRequestData Clone()
	{
		return new CombatRequestData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessage()
	{
		messageCase_ = MessageOneofCase.None;
		message_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatRequestData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatRequestData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (RequestId != other.RequestId)
		{
			return false;
		}
		if (!object.Equals(CreateBulletRequest, other.CreateBulletRequest))
		{
			return false;
		}
		if (!object.Equals(DestroyBulletRequest, other.DestroyBulletRequest))
		{
			return false;
		}
		if (!object.Equals(DamageExecuteRequest, other.DamageExecuteRequest))
		{
			return false;
		}
		if (!object.Equals(ApplyGameplayEffectRequest, other.ApplyGameplayEffectRequest))
		{
			return false;
		}
		if (!object.Equals(RemoveGameplayEffectRequest, other.RemoveGameplayEffectRequest))
		{
			return false;
		}
		if (!object.Equals(HitRequest, other.HitRequest))
		{
			return false;
		}
		if (!object.Equals(HitEndRequest, other.HitEndRequest))
		{
			return false;
		}
		if (!object.Equals(SkillRequest, other.SkillRequest))
		{
			return false;
		}
		if (!object.Equals(UseSkillRequest, other.UseSkillRequest))
		{
			return false;
		}
		if (!object.Equals(EndSkillRequest, other.EndSkillRequest))
		{
			return false;
		}
		if (!object.Equals(PartUpdateRequest, other.PartUpdateRequest))
		{
			return false;
		}
		if (!object.Equals(MaterialRequest, other.MaterialRequest))
		{
			return false;
		}
		if (!object.Equals(GameplayCueRequest, other.GameplayCueRequest))
		{
			return false;
		}
		if (!object.Equals(EntityIsVisibleRequest, other.EntityIsVisibleRequest))
		{
			return false;
		}
		if (!object.Equals(SwitchCharacterStateRequest, other.SwitchCharacterStateRequest))
		{
			return false;
		}
		if (!object.Equals(LogicStateInitRequest, other.LogicStateInitRequest))
		{
			return false;
		}
		if (!object.Equals(SwitchLogicStateRequest, other.SwitchLogicStateRequest))
		{
			return false;
		}
		if (!object.Equals(AnimationStateChangedRequest, other.AnimationStateChangedRequest))
		{
			return false;
		}
		if (!object.Equals(AnimationStateInitRequest, other.AnimationStateInitRequest))
		{
			return false;
		}
		if (!object.Equals(ModifyBulletParamsRequest, other.ModifyBulletParamsRequest))
		{
			return false;
		}
		if (!object.Equals(DrownRequest, other.DrownRequest))
		{
			return false;
		}
		if (!object.Equals(OrderApplyBuffRequest, other.OrderApplyBuffRequest))
		{
			return false;
		}
		if (!object.Equals(OrderRemoveBuffRequest, other.OrderRemoveBuffRequest))
		{
			return false;
		}
		if (!object.Equals(ActivateBuffRequest, other.ActivateBuffRequest))
		{
			return false;
		}
		if (!object.Equals(OrderRemoveBuffByTagsRequest, other.OrderRemoveBuffByTagsRequest))
		{
			return false;
		}
		if (!object.Equals(AiInformationRequest, other.AiInformationRequest))
		{
			return false;
		}
		if (!object.Equals(ToughCalcExtraRatioChangeRequest, other.ToughCalcExtraRatioChangeRequest))
		{
			return false;
		}
		if (!object.Equals(BattleStateChangeRequest, other.BattleStateChangeRequest))
		{
			return false;
		}
		if (!object.Equals(AnimationGameplayTagRequest, other.AnimationGameplayTagRequest))
		{
			return false;
		}
		if (!object.Equals(BoneVisibleChangeRequest, other.BoneVisibleChangeRequest))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardsRequest, other.AiBlackboardsRequest))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardCdRequest, other.AiBlackboardCdRequest))
		{
			return false;
		}
		if (!object.Equals(AiHateRequest, other.AiHateRequest))
		{
			return false;
		}
		if (!object.Equals(MonsterBoomRequest, other.MonsterBoomRequest))
		{
			return false;
		}
		if (!object.Equals(CaughtRequest, other.CaughtRequest))
		{
			return false;
		}
		if (!object.Equals(EntityStaticHookMoveRequest, other.EntityStaticHookMoveRequest))
		{
			return false;
		}
		if (!object.Equals(ChangeStateRequest, other.ChangeStateRequest))
		{
			return false;
		}
		if (!object.Equals(ChangeStateConfirmRequest, other.ChangeStateConfirmRequest))
		{
			return false;
		}
		if (!object.Equals(FsmConditionPassRequest, other.FsmConditionPassRequest))
		{
			return false;
		}
		if (!object.Equals(BuffStackCountRequest, other.BuffStackCountRequest))
		{
			return false;
		}
		if (!object.Equals(ANStartRequest, other.ANStartRequest))
		{
			return false;
		}
		if (!object.Equals(UseSkillFailRequest, other.UseSkillFailRequest))
		{
			return false;
		}
		if (!object.Equals(EnterViewDirectionRequest, other.EnterViewDirectionRequest))
		{
			return false;
		}
		if (!object.Equals(ExitViewDirectionRequest, other.ExitViewDirectionRequest))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillAddRequest, other.PassiveSkillAddRequest))
		{
			return false;
		}
		if (!object.Equals(InterruptSkillInDelayRequest, other.InterruptSkillInDelayRequest))
		{
			return false;
		}
		if (!object.Equals(TriggerExitSkillRequest, other.TriggerExitSkillRequest))
		{
			return false;
		}
		if (!object.Equals(ActorVisibleRequest, other.ActorVisibleRequest))
		{
			return false;
		}
		if (!object.Equals(BuffEffectRequest, other.BuffEffectRequest))
		{
			return false;
		}
		if (!object.Equals(FragileChangeRequest, other.FragileChangeRequest))
		{
			return false;
		}
		if (!object.Equals(RTimeStopRequest, other.RTimeStopRequest))
		{
			return false;
		}
		if (!object.Equals(DrownEndTeleportRequest, other.DrownEndTeleportRequest))
		{
			return false;
		}
		if (!object.Equals(MonsterDrownRequest, other.MonsterDrownRequest))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillRemoveRequest, other.PassiveSkillRemoveRequest))
		{
			return false;
		}
		if (!object.Equals(RTimeStopInstRequest, other.RTimeStopInstRequest))
		{
			return false;
		}
		if (!object.Equals(FsmStateBehaviorRequest, other.FsmStateBehaviorRequest))
		{
			return false;
		}
		if (!object.Equals(FsmPlayMontageRequest, other.FsmPlayMontageRequest))
		{
			return false;
		}
		if (!object.Equals(RTimeStopAnimRequest, other.RTimeStopAnimRequest))
		{
			return false;
		}
		if (!object.Equals(SwitchRoleRequest, other.SwitchRoleRequest))
		{
			return false;
		}
		if (!object.Equals(GameplayTagRequest, other.GameplayTagRequest))
		{
			return false;
		}
		if (!object.Equals(ExecuteQteRequest, other.ExecuteQteRequest))
		{
			return false;
		}
		if (!object.Equals(CombineEntitiesRequest, other.CombineEntitiesRequest))
		{
			return false;
		}
		if (!object.Equals(DissolveCombineRelationRequest, other.DissolveCombineRelationRequest))
		{
			return false;
		}
		if (!object.Equals(ClientCurrentRoleReportRequest, other.ClientCurrentRoleReportRequest))
		{
			return false;
		}
		if (!object.Equals(GaSwitchCommonEnemyProCampRequest, other.GaSwitchCommonEnemyProCampRequest))
		{
			return false;
		}
		if (!object.Equals(ChangeSummonEntityStateRequest, other.ChangeSummonEntityStateRequest))
		{
			return false;
		}
		if (!object.Equals(RoleTrialSceneRollbackRequest, other.RoleTrialSceneRollbackRequest))
		{
			return false;
		}
		if (!object.Equals(CombatMaxCaseMessageRequest, other.CombatMaxCaseMessageRequest))
		{
			return false;
		}
		if (MessageCase != other.MessageCase)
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (RequestId != 0)
		{
			num ^= RequestId.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CreateBulletRequest)
		{
			num ^= CreateBulletRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletRequest)
		{
			num ^= DestroyBulletRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteRequest)
		{
			num ^= DamageExecuteRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectRequest)
		{
			num ^= ApplyGameplayEffectRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectRequest)
		{
			num ^= RemoveGameplayEffectRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.HitRequest)
		{
			num ^= HitRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.HitEndRequest)
		{
			num ^= HitEndRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SkillRequest)
		{
			num ^= SkillRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.UseSkillRequest)
		{
			num ^= UseSkillRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EndSkillRequest)
		{
			num ^= EndSkillRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PartUpdateRequest)
		{
			num ^= PartUpdateRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MaterialRequest)
		{
			num ^= MaterialRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayCueRequest)
		{
			num ^= GameplayCueRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleRequest)
		{
			num ^= EntityIsVisibleRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateRequest)
		{
			num ^= SwitchCharacterStateRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitRequest)
		{
			num ^= LogicStateInitRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateRequest)
		{
			num ^= SwitchLogicStateRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedRequest)
		{
			num ^= AnimationStateChangedRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitRequest)
		{
			num ^= AnimationStateInitRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsRequest)
		{
			num ^= ModifyBulletParamsRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownRequest)
		{
			num ^= DrownRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffRequest)
		{
			num ^= OrderApplyBuffRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffRequest)
		{
			num ^= OrderRemoveBuffRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffRequest)
		{
			num ^= ActivateBuffRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsRequest)
		{
			num ^= OrderRemoveBuffByTagsRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiInformationRequest)
		{
			num ^= AiInformationRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeRequest)
		{
			num ^= ToughCalcExtraRatioChangeRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeRequest)
		{
			num ^= BattleStateChangeRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagRequest)
		{
			num ^= AnimationGameplayTagRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeRequest)
		{
			num ^= BoneVisibleChangeRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsRequest)
		{
			num ^= AiBlackboardsRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdRequest)
		{
			num ^= AiBlackboardCdRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiHateRequest)
		{
			num ^= AiHateRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomRequest)
		{
			num ^= MonsterBoomRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CaughtRequest)
		{
			num ^= CaughtRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveRequest)
		{
			num ^= EntityStaticHookMoveRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateRequest)
		{
			num ^= ChangeStateRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmRequest)
		{
			num ^= ChangeStateConfirmRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassRequest)
		{
			num ^= FsmConditionPassRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountRequest)
		{
			num ^= BuffStackCountRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ANStartRequest)
		{
			num ^= ANStartRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailRequest)
		{
			num ^= UseSkillFailRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionRequest)
		{
			num ^= EnterViewDirectionRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionRequest)
		{
			num ^= ExitViewDirectionRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddRequest)
		{
			num ^= PassiveSkillAddRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayRequest)
		{
			num ^= InterruptSkillInDelayRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillRequest)
		{
			num ^= TriggerExitSkillRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleRequest)
		{
			num ^= ActorVisibleRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffEffectRequest)
		{
			num ^= BuffEffectRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FragileChangeRequest)
		{
			num ^= FragileChangeRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopRequest)
		{
			num ^= RTimeStopRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportRequest)
		{
			num ^= DrownEndTeleportRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownRequest)
		{
			num ^= MonsterDrownRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveRequest)
		{
			num ^= PassiveSkillRemoveRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstRequest)
		{
			num ^= RTimeStopInstRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmStateBehaviorRequest)
		{
			num ^= FsmStateBehaviorRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontageRequest)
		{
			num ^= FsmPlayMontageRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimRequest)
		{
			num ^= RTimeStopAnimRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchRoleRequest)
		{
			num ^= SwitchRoleRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayTagRequest)
		{
			num ^= GameplayTagRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteRequest)
		{
			num ^= ExecuteQteRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombineEntitiesRequest)
		{
			num ^= CombineEntitiesRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DissolveCombineRelationRequest)
		{
			num ^= DissolveCombineRelationRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportRequest)
		{
			num ^= ClientCurrentRoleReportRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampRequest)
		{
			num ^= GaSwitchCommonEnemyProCampRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateRequest)
		{
			num ^= ChangeSummonEntityStateRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackRequest)
		{
			num ^= RoleTrialSceneRollbackRequest.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombatMaxCaseMessageRequest)
		{
			num ^= CombatMaxCaseMessageRequest.GetHashCode();
		}
		num ^= (int)messageCase_;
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
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (RequestId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RequestId);
		}
		if (messageCase_ == MessageOneofCase.CreateBulletRequest)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CreateBulletRequest);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletRequest)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)DestroyBulletRequest);
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteRequest)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DamageExecuteRequest);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectRequest)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ApplyGameplayEffectRequest);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectRequest)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)RemoveGameplayEffectRequest);
		}
		if (messageCase_ == MessageOneofCase.HitRequest)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)HitRequest);
		}
		if (messageCase_ == MessageOneofCase.HitEndRequest)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)HitEndRequest);
		}
		if (messageCase_ == MessageOneofCase.SkillRequest)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)SkillRequest);
		}
		if (messageCase_ == MessageOneofCase.UseSkillRequest)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)UseSkillRequest);
		}
		if (messageCase_ == MessageOneofCase.EndSkillRequest)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)EndSkillRequest);
		}
		if (messageCase_ == MessageOneofCase.PartUpdateRequest)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PartUpdateRequest);
		}
		if (messageCase_ == MessageOneofCase.MaterialRequest)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)MaterialRequest);
		}
		if (messageCase_ == MessageOneofCase.GameplayCueRequest)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)GameplayCueRequest);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleRequest)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)EntityIsVisibleRequest);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateRequest)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchCharacterStateRequest);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitRequest)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)LogicStateInitRequest);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateRequest)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchLogicStateRequest);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedRequest)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateChangedRequest);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitRequest)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateInitRequest);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsRequest)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)ModifyBulletParamsRequest);
		}
		if (messageCase_ == MessageOneofCase.DrownRequest)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)DrownRequest);
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffRequest)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)OrderApplyBuffRequest);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffRequest)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)OrderRemoveBuffRequest);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffRequest)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)ActivateBuffRequest);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsRequest)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)OrderRemoveBuffByTagsRequest);
		}
		if (messageCase_ == MessageOneofCase.AiInformationRequest)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)AiInformationRequest);
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeRequest)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)ToughCalcExtraRatioChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeRequest)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)BattleStateChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagRequest)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationGameplayTagRequest);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeRequest)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)BoneVisibleChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsRequest)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)AiBlackboardsRequest);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdRequest)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)AiBlackboardCdRequest);
		}
		if (messageCase_ == MessageOneofCase.AiHateRequest)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)AiHateRequest);
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomRequest)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)MonsterBoomRequest);
		}
		if (messageCase_ == MessageOneofCase.CaughtRequest)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)CaughtRequest);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveRequest)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)EntityStaticHookMoveRequest);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateRequest)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateRequest);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmRequest)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateConfirmRequest);
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassRequest)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)FsmConditionPassRequest);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountRequest)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteMessage((IMessage)(object)BuffStackCountRequest);
		}
		if (messageCase_ == MessageOneofCase.ANStartRequest)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)ANStartRequest);
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailRequest)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)UseSkillFailRequest);
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionRequest)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)EnterViewDirectionRequest);
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionRequest)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)ExitViewDirectionRequest);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddRequest)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)PassiveSkillAddRequest);
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayRequest)
		{
			output.WriteRawTag((byte)138, (byte)3);
			output.WriteMessage((IMessage)(object)InterruptSkillInDelayRequest);
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillRequest)
		{
			output.WriteRawTag((byte)146, (byte)3);
			output.WriteMessage((IMessage)(object)TriggerExitSkillRequest);
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleRequest)
		{
			output.WriteRawTag((byte)186, (byte)3);
			output.WriteMessage((IMessage)(object)ActorVisibleRequest);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectRequest)
		{
			output.WriteRawTag((byte)194, (byte)3);
			output.WriteMessage((IMessage)(object)BuffEffectRequest);
		}
		if (messageCase_ == MessageOneofCase.FragileChangeRequest)
		{
			output.WriteRawTag((byte)202, (byte)3);
			output.WriteMessage((IMessage)(object)FragileChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopRequest)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)RTimeStopRequest);
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportRequest)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)DrownEndTeleportRequest);
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownRequest)
		{
			output.WriteRawTag((byte)226, (byte)3);
			output.WriteMessage((IMessage)(object)MonsterDrownRequest);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveRequest)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)PassiveSkillRemoveRequest);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstRequest)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)RTimeStopInstRequest);
		}
		if (messageCase_ == MessageOneofCase.FsmStateBehaviorRequest)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)FsmStateBehaviorRequest);
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontageRequest)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)FsmPlayMontageRequest);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimRequest)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)RTimeStopAnimRequest);
		}
		if (messageCase_ == MessageOneofCase.SwitchRoleRequest)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)SwitchRoleRequest);
		}
		if (messageCase_ == MessageOneofCase.GameplayTagRequest)
		{
			output.WriteRawTag((byte)154, (byte)4);
			output.WriteMessage((IMessage)(object)GameplayTagRequest);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteRequest)
		{
			output.WriteRawTag((byte)162, (byte)4);
			output.WriteMessage((IMessage)(object)ExecuteQteRequest);
		}
		if (messageCase_ == MessageOneofCase.CombineEntitiesRequest)
		{
			output.WriteRawTag((byte)170, (byte)4);
			output.WriteMessage((IMessage)(object)CombineEntitiesRequest);
		}
		if (messageCase_ == MessageOneofCase.DissolveCombineRelationRequest)
		{
			output.WriteRawTag((byte)178, (byte)4);
			output.WriteMessage((IMessage)(object)DissolveCombineRelationRequest);
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportRequest)
		{
			output.WriteRawTag((byte)186, (byte)4);
			output.WriteMessage((IMessage)(object)ClientCurrentRoleReportRequest);
		}
		if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampRequest)
		{
			output.WriteRawTag((byte)194, (byte)4);
			output.WriteMessage((IMessage)(object)GaSwitchCommonEnemyProCampRequest);
		}
		if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateRequest)
		{
			output.WriteRawTag((byte)202, (byte)4);
			output.WriteMessage((IMessage)(object)ChangeSummonEntityStateRequest);
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackRequest)
		{
			output.WriteRawTag((byte)210, (byte)4);
			output.WriteMessage((IMessage)(object)RoleTrialSceneRollbackRequest);
		}
		if (messageCase_ == MessageOneofCase.CombatMaxCaseMessageRequest)
		{
			output.WriteRawTag((byte)154, (byte)6);
			output.WriteMessage((IMessage)(object)CombatMaxCaseMessageRequest);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (RequestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RequestId);
		}
		if (messageCase_ == MessageOneofCase.CreateBulletRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CreateBulletRequest);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DestroyBulletRequest);
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageExecuteRequest);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyGameplayEffectRequest);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveGameplayEffectRequest);
		}
		if (messageCase_ == MessageOneofCase.HitRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitRequest);
		}
		if (messageCase_ == MessageOneofCase.HitEndRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitEndRequest);
		}
		if (messageCase_ == MessageOneofCase.SkillRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillRequest);
		}
		if (messageCase_ == MessageOneofCase.UseSkillRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillRequest);
		}
		if (messageCase_ == MessageOneofCase.EndSkillRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndSkillRequest);
		}
		if (messageCase_ == MessageOneofCase.PartUpdateRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartUpdateRequest);
		}
		if (messageCase_ == MessageOneofCase.MaterialRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MaterialRequest);
		}
		if (messageCase_ == MessageOneofCase.GameplayCueRequest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayCueRequest);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityIsVisibleRequest);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchCharacterStateRequest);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LogicStateInitRequest);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchLogicStateRequest);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateChangedRequest);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateInitRequest);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ModifyBulletParamsRequest);
		}
		if (messageCase_ == MessageOneofCase.DrownRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownRequest);
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderApplyBuffRequest);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderRemoveBuffRequest);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivateBuffRequest);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderRemoveBuffByTagsRequest);
		}
		if (messageCase_ == MessageOneofCase.AiInformationRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiInformationRequest);
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ToughCalcExtraRatioChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleStateChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationGameplayTagRequest);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoneVisibleChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardsRequest);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardCdRequest);
		}
		if (messageCase_ == MessageOneofCase.AiHateRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiHateRequest);
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterBoomRequest);
		}
		if (messageCase_ == MessageOneofCase.CaughtRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CaughtRequest);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityStaticHookMoveRequest);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateRequest);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateConfirmRequest);
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmConditionPassRequest);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffStackCountRequest);
		}
		if (messageCase_ == MessageOneofCase.ANStartRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ANStartRequest);
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillFailRequest);
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EnterViewDirectionRequest);
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExitViewDirectionRequest);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillAddRequest);
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InterruptSkillInDelayRequest);
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TriggerExitSkillRequest);
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActorVisibleRequest);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffEffectRequest);
		}
		if (messageCase_ == MessageOneofCase.FragileChangeRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FragileChangeRequest);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopRequest);
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownEndTeleportRequest);
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterDrownRequest);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillRemoveRequest);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopInstRequest);
		}
		if (messageCase_ == MessageOneofCase.FsmStateBehaviorRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmStateBehaviorRequest);
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontageRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmPlayMontageRequest);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopAnimRequest);
		}
		if (messageCase_ == MessageOneofCase.SwitchRoleRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchRoleRequest);
		}
		if (messageCase_ == MessageOneofCase.GameplayTagRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayTagRequest);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExecuteQteRequest);
		}
		if (messageCase_ == MessageOneofCase.CombineEntitiesRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombineEntitiesRequest);
		}
		if (messageCase_ == MessageOneofCase.DissolveCombineRelationRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DissolveCombineRelationRequest);
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientCurrentRoleReportRequest);
		}
		if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GaSwitchCommonEnemyProCampRequest);
		}
		if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeSummonEntityStateRequest);
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTrialSceneRollbackRequest);
		}
		if (messageCase_ == MessageOneofCase.CombatMaxCaseMessageRequest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatMaxCaseMessageRequest);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatRequestData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.RequestId != 0)
		{
			RequestId = other.RequestId;
		}
		switch (other.MessageCase)
		{
		case MessageOneofCase.CreateBulletRequest:
			if (CreateBulletRequest == null)
			{
				CreateBulletRequest = new CreateBulletRequest();
			}
			CreateBulletRequest.MergeFrom(other.CreateBulletRequest);
			break;
		case MessageOneofCase.DestroyBulletRequest:
			if (DestroyBulletRequest == null)
			{
				DestroyBulletRequest = new DestroyBulletRequest();
			}
			DestroyBulletRequest.MergeFrom(other.DestroyBulletRequest);
			break;
		case MessageOneofCase.DamageExecuteRequest:
			if (DamageExecuteRequest == null)
			{
				DamageExecuteRequest = new DamageExecuteRequest();
			}
			DamageExecuteRequest.MergeFrom(other.DamageExecuteRequest);
			break;
		case MessageOneofCase.ApplyGameplayEffectRequest:
			if (ApplyGameplayEffectRequest == null)
			{
				ApplyGameplayEffectRequest = new ApplyGameplayEffectRequest();
			}
			ApplyGameplayEffectRequest.MergeFrom(other.ApplyGameplayEffectRequest);
			break;
		case MessageOneofCase.RemoveGameplayEffectRequest:
			if (RemoveGameplayEffectRequest == null)
			{
				RemoveGameplayEffectRequest = new RemoveGameplayEffectRequest();
			}
			RemoveGameplayEffectRequest.MergeFrom(other.RemoveGameplayEffectRequest);
			break;
		case MessageOneofCase.HitRequest:
			if (HitRequest == null)
			{
				HitRequest = new HitRequest();
			}
			HitRequest.MergeFrom(other.HitRequest);
			break;
		case MessageOneofCase.HitEndRequest:
			if (HitEndRequest == null)
			{
				HitEndRequest = new HitEndRequest();
			}
			HitEndRequest.MergeFrom(other.HitEndRequest);
			break;
		case MessageOneofCase.SkillRequest:
			if (SkillRequest == null)
			{
				SkillRequest = new SkillRequest();
			}
			SkillRequest.MergeFrom(other.SkillRequest);
			break;
		case MessageOneofCase.UseSkillRequest:
			if (UseSkillRequest == null)
			{
				UseSkillRequest = new UseSkillRequest();
			}
			UseSkillRequest.MergeFrom(other.UseSkillRequest);
			break;
		case MessageOneofCase.EndSkillRequest:
			if (EndSkillRequest == null)
			{
				EndSkillRequest = new EndSkillRequest();
			}
			EndSkillRequest.MergeFrom(other.EndSkillRequest);
			break;
		case MessageOneofCase.PartUpdateRequest:
			if (PartUpdateRequest == null)
			{
				PartUpdateRequest = new PartUpdateRequest();
			}
			PartUpdateRequest.MergeFrom(other.PartUpdateRequest);
			break;
		case MessageOneofCase.MaterialRequest:
			if (MaterialRequest == null)
			{
				MaterialRequest = new MaterialRequest();
			}
			MaterialRequest.MergeFrom(other.MaterialRequest);
			break;
		case MessageOneofCase.GameplayCueRequest:
			if (GameplayCueRequest == null)
			{
				GameplayCueRequest = new GameplayCueRequest();
			}
			GameplayCueRequest.MergeFrom(other.GameplayCueRequest);
			break;
		case MessageOneofCase.EntityIsVisibleRequest:
			if (EntityIsVisibleRequest == null)
			{
				EntityIsVisibleRequest = new EntityIsVisibleRequest();
			}
			EntityIsVisibleRequest.MergeFrom(other.EntityIsVisibleRequest);
			break;
		case MessageOneofCase.SwitchCharacterStateRequest:
			if (SwitchCharacterStateRequest == null)
			{
				SwitchCharacterStateRequest = new SwitchCharacterStateRequest();
			}
			SwitchCharacterStateRequest.MergeFrom(other.SwitchCharacterStateRequest);
			break;
		case MessageOneofCase.LogicStateInitRequest:
			if (LogicStateInitRequest == null)
			{
				LogicStateInitRequest = new LogicStateInitRequest();
			}
			LogicStateInitRequest.MergeFrom(other.LogicStateInitRequest);
			break;
		case MessageOneofCase.SwitchLogicStateRequest:
			if (SwitchLogicStateRequest == null)
			{
				SwitchLogicStateRequest = new SwitchLogicStateRequest();
			}
			SwitchLogicStateRequest.MergeFrom(other.SwitchLogicStateRequest);
			break;
		case MessageOneofCase.AnimationStateChangedRequest:
			if (AnimationStateChangedRequest == null)
			{
				AnimationStateChangedRequest = new AnimationStateChangedRequest();
			}
			AnimationStateChangedRequest.MergeFrom(other.AnimationStateChangedRequest);
			break;
		case MessageOneofCase.AnimationStateInitRequest:
			if (AnimationStateInitRequest == null)
			{
				AnimationStateInitRequest = new AnimationStateInitRequest();
			}
			AnimationStateInitRequest.MergeFrom(other.AnimationStateInitRequest);
			break;
		case MessageOneofCase.ModifyBulletParamsRequest:
			if (ModifyBulletParamsRequest == null)
			{
				ModifyBulletParamsRequest = new ModifyBulletParamsRequest();
			}
			ModifyBulletParamsRequest.MergeFrom(other.ModifyBulletParamsRequest);
			break;
		case MessageOneofCase.DrownRequest:
			if (DrownRequest == null)
			{
				DrownRequest = new DrownRequest();
			}
			DrownRequest.MergeFrom(other.DrownRequest);
			break;
		case MessageOneofCase.OrderApplyBuffRequest:
			if (OrderApplyBuffRequest == null)
			{
				OrderApplyBuffRequest = new OrderApplyBuffRequest();
			}
			OrderApplyBuffRequest.MergeFrom(other.OrderApplyBuffRequest);
			break;
		case MessageOneofCase.OrderRemoveBuffRequest:
			if (OrderRemoveBuffRequest == null)
			{
				OrderRemoveBuffRequest = new OrderRemoveBuffRequest();
			}
			OrderRemoveBuffRequest.MergeFrom(other.OrderRemoveBuffRequest);
			break;
		case MessageOneofCase.ActivateBuffRequest:
			if (ActivateBuffRequest == null)
			{
				ActivateBuffRequest = new ActivateBuffRequest();
			}
			ActivateBuffRequest.MergeFrom(other.ActivateBuffRequest);
			break;
		case MessageOneofCase.OrderRemoveBuffByTagsRequest:
			if (OrderRemoveBuffByTagsRequest == null)
			{
				OrderRemoveBuffByTagsRequest = new OrderRemoveBuffByTagsRequest();
			}
			OrderRemoveBuffByTagsRequest.MergeFrom(other.OrderRemoveBuffByTagsRequest);
			break;
		case MessageOneofCase.AiInformationRequest:
			if (AiInformationRequest == null)
			{
				AiInformationRequest = new AiInformationRequest();
			}
			AiInformationRequest.MergeFrom(other.AiInformationRequest);
			break;
		case MessageOneofCase.ToughCalcExtraRatioChangeRequest:
			if (ToughCalcExtraRatioChangeRequest == null)
			{
				ToughCalcExtraRatioChangeRequest = new ToughCalcExtraRatioChangeRequest();
			}
			ToughCalcExtraRatioChangeRequest.MergeFrom(other.ToughCalcExtraRatioChangeRequest);
			break;
		case MessageOneofCase.BattleStateChangeRequest:
			if (BattleStateChangeRequest == null)
			{
				BattleStateChangeRequest = new BattleStateChangeRequest();
			}
			BattleStateChangeRequest.MergeFrom(other.BattleStateChangeRequest);
			break;
		case MessageOneofCase.AnimationGameplayTagRequest:
			if (AnimationGameplayTagRequest == null)
			{
				AnimationGameplayTagRequest = new AnimationGameplayTagRequest();
			}
			AnimationGameplayTagRequest.MergeFrom(other.AnimationGameplayTagRequest);
			break;
		case MessageOneofCase.BoneVisibleChangeRequest:
			if (BoneVisibleChangeRequest == null)
			{
				BoneVisibleChangeRequest = new BoneVisibleChangeRequest();
			}
			BoneVisibleChangeRequest.MergeFrom(other.BoneVisibleChangeRequest);
			break;
		case MessageOneofCase.AiBlackboardsRequest:
			if (AiBlackboardsRequest == null)
			{
				AiBlackboardsRequest = new AiBlackboardsRequest();
			}
			AiBlackboardsRequest.MergeFrom(other.AiBlackboardsRequest);
			break;
		case MessageOneofCase.AiBlackboardCdRequest:
			if (AiBlackboardCdRequest == null)
			{
				AiBlackboardCdRequest = new AiBlackboardCdRequest();
			}
			AiBlackboardCdRequest.MergeFrom(other.AiBlackboardCdRequest);
			break;
		case MessageOneofCase.AiHateRequest:
			if (AiHateRequest == null)
			{
				AiHateRequest = new AiHateRequest();
			}
			AiHateRequest.MergeFrom(other.AiHateRequest);
			break;
		case MessageOneofCase.MonsterBoomRequest:
			if (MonsterBoomRequest == null)
			{
				MonsterBoomRequest = new MonsterBoomRequest();
			}
			MonsterBoomRequest.MergeFrom(other.MonsterBoomRequest);
			break;
		case MessageOneofCase.CaughtRequest:
			if (CaughtRequest == null)
			{
				CaughtRequest = new CaughtRequest();
			}
			CaughtRequest.MergeFrom(other.CaughtRequest);
			break;
		case MessageOneofCase.EntityStaticHookMoveRequest:
			if (EntityStaticHookMoveRequest == null)
			{
				EntityStaticHookMoveRequest = new EntityStaticHookMoveRequest();
			}
			EntityStaticHookMoveRequest.MergeFrom(other.EntityStaticHookMoveRequest);
			break;
		case MessageOneofCase.ChangeStateRequest:
			if (ChangeStateRequest == null)
			{
				ChangeStateRequest = new ChangeStateRequest();
			}
			ChangeStateRequest.MergeFrom(other.ChangeStateRequest);
			break;
		case MessageOneofCase.ChangeStateConfirmRequest:
			if (ChangeStateConfirmRequest == null)
			{
				ChangeStateConfirmRequest = new ChangeStateConfirmRequest();
			}
			ChangeStateConfirmRequest.MergeFrom(other.ChangeStateConfirmRequest);
			break;
		case MessageOneofCase.FsmConditionPassRequest:
			if (FsmConditionPassRequest == null)
			{
				FsmConditionPassRequest = new FsmConditionPassRequest();
			}
			FsmConditionPassRequest.MergeFrom(other.FsmConditionPassRequest);
			break;
		case MessageOneofCase.BuffStackCountRequest:
			if (BuffStackCountRequest == null)
			{
				BuffStackCountRequest = new BuffStackCountRequest();
			}
			BuffStackCountRequest.MergeFrom(other.BuffStackCountRequest);
			break;
		case MessageOneofCase.ANStartRequest:
			if (ANStartRequest == null)
			{
				ANStartRequest = new ANStartRequest();
			}
			ANStartRequest.MergeFrom(other.ANStartRequest);
			break;
		case MessageOneofCase.UseSkillFailRequest:
			if (UseSkillFailRequest == null)
			{
				UseSkillFailRequest = new UseSkillFailRequest();
			}
			UseSkillFailRequest.MergeFrom(other.UseSkillFailRequest);
			break;
		case MessageOneofCase.EnterViewDirectionRequest:
			if (EnterViewDirectionRequest == null)
			{
				EnterViewDirectionRequest = new EnterViewDirectionRequest();
			}
			EnterViewDirectionRequest.MergeFrom(other.EnterViewDirectionRequest);
			break;
		case MessageOneofCase.ExitViewDirectionRequest:
			if (ExitViewDirectionRequest == null)
			{
				ExitViewDirectionRequest = new ExitViewDirectionRequest();
			}
			ExitViewDirectionRequest.MergeFrom(other.ExitViewDirectionRequest);
			break;
		case MessageOneofCase.PassiveSkillAddRequest:
			if (PassiveSkillAddRequest == null)
			{
				PassiveSkillAddRequest = new PassiveSkillAddRequest();
			}
			PassiveSkillAddRequest.MergeFrom(other.PassiveSkillAddRequest);
			break;
		case MessageOneofCase.InterruptSkillInDelayRequest:
			if (InterruptSkillInDelayRequest == null)
			{
				InterruptSkillInDelayRequest = new InterruptSkillInDelayRequest();
			}
			InterruptSkillInDelayRequest.MergeFrom(other.InterruptSkillInDelayRequest);
			break;
		case MessageOneofCase.TriggerExitSkillRequest:
			if (TriggerExitSkillRequest == null)
			{
				TriggerExitSkillRequest = new TriggerExitSkillRequest();
			}
			TriggerExitSkillRequest.MergeFrom(other.TriggerExitSkillRequest);
			break;
		case MessageOneofCase.ActorVisibleRequest:
			if (ActorVisibleRequest == null)
			{
				ActorVisibleRequest = new ActorVisibleRequest();
			}
			ActorVisibleRequest.MergeFrom(other.ActorVisibleRequest);
			break;
		case MessageOneofCase.BuffEffectRequest:
			if (BuffEffectRequest == null)
			{
				BuffEffectRequest = new BuffEffectRequest();
			}
			BuffEffectRequest.MergeFrom(other.BuffEffectRequest);
			break;
		case MessageOneofCase.FragileChangeRequest:
			if (FragileChangeRequest == null)
			{
				FragileChangeRequest = new FragileChangeRequest();
			}
			FragileChangeRequest.MergeFrom(other.FragileChangeRequest);
			break;
		case MessageOneofCase.RTimeStopRequest:
			if (RTimeStopRequest == null)
			{
				RTimeStopRequest = new RTimeStopRequest();
			}
			RTimeStopRequest.MergeFrom(other.RTimeStopRequest);
			break;
		case MessageOneofCase.DrownEndTeleportRequest:
			if (DrownEndTeleportRequest == null)
			{
				DrownEndTeleportRequest = new DrownEndTeleportRequest();
			}
			DrownEndTeleportRequest.MergeFrom(other.DrownEndTeleportRequest);
			break;
		case MessageOneofCase.MonsterDrownRequest:
			if (MonsterDrownRequest == null)
			{
				MonsterDrownRequest = new MonsterDrownRequest();
			}
			MonsterDrownRequest.MergeFrom(other.MonsterDrownRequest);
			break;
		case MessageOneofCase.PassiveSkillRemoveRequest:
			if (PassiveSkillRemoveRequest == null)
			{
				PassiveSkillRemoveRequest = new PassiveSkillRemoveRequest();
			}
			PassiveSkillRemoveRequest.MergeFrom(other.PassiveSkillRemoveRequest);
			break;
		case MessageOneofCase.RTimeStopInstRequest:
			if (RTimeStopInstRequest == null)
			{
				RTimeStopInstRequest = new RTimeStopInstRequest();
			}
			RTimeStopInstRequest.MergeFrom(other.RTimeStopInstRequest);
			break;
		case MessageOneofCase.FsmStateBehaviorRequest:
			if (FsmStateBehaviorRequest == null)
			{
				FsmStateBehaviorRequest = new FsmStateBehaviorRequest();
			}
			FsmStateBehaviorRequest.MergeFrom(other.FsmStateBehaviorRequest);
			break;
		case MessageOneofCase.FsmPlayMontageRequest:
			if (FsmPlayMontageRequest == null)
			{
				FsmPlayMontageRequest = new FsmPlayMontageRequest();
			}
			FsmPlayMontageRequest.MergeFrom(other.FsmPlayMontageRequest);
			break;
		case MessageOneofCase.RTimeStopAnimRequest:
			if (RTimeStopAnimRequest == null)
			{
				RTimeStopAnimRequest = new RTimeStopAnimRequest();
			}
			RTimeStopAnimRequest.MergeFrom(other.RTimeStopAnimRequest);
			break;
		case MessageOneofCase.SwitchRoleRequest:
			if (SwitchRoleRequest == null)
			{
				SwitchRoleRequest = new SwitchRoleRequest();
			}
			SwitchRoleRequest.MergeFrom(other.SwitchRoleRequest);
			break;
		case MessageOneofCase.GameplayTagRequest:
			if (GameplayTagRequest == null)
			{
				GameplayTagRequest = new GameplayTagRequest();
			}
			GameplayTagRequest.MergeFrom(other.GameplayTagRequest);
			break;
		case MessageOneofCase.ExecuteQteRequest:
			if (ExecuteQteRequest == null)
			{
				ExecuteQteRequest = new ExecuteQteRequest();
			}
			ExecuteQteRequest.MergeFrom(other.ExecuteQteRequest);
			break;
		case MessageOneofCase.CombineEntitiesRequest:
			if (CombineEntitiesRequest == null)
			{
				CombineEntitiesRequest = new CombineEntitiesRequest();
			}
			CombineEntitiesRequest.MergeFrom(other.CombineEntitiesRequest);
			break;
		case MessageOneofCase.DissolveCombineRelationRequest:
			if (DissolveCombineRelationRequest == null)
			{
				DissolveCombineRelationRequest = new DissolveCombineRelationRequest();
			}
			DissolveCombineRelationRequest.MergeFrom(other.DissolveCombineRelationRequest);
			break;
		case MessageOneofCase.ClientCurrentRoleReportRequest:
			if (ClientCurrentRoleReportRequest == null)
			{
				ClientCurrentRoleReportRequest = new ClientCurrentRoleReportRequest();
			}
			ClientCurrentRoleReportRequest.MergeFrom(other.ClientCurrentRoleReportRequest);
			break;
		case MessageOneofCase.GaSwitchCommonEnemyProCampRequest:
			if (GaSwitchCommonEnemyProCampRequest == null)
			{
				GaSwitchCommonEnemyProCampRequest = new GaSwitchCommonEnemyProCampRequest();
			}
			GaSwitchCommonEnemyProCampRequest.MergeFrom(other.GaSwitchCommonEnemyProCampRequest);
			break;
		case MessageOneofCase.ChangeSummonEntityStateRequest:
			if (ChangeSummonEntityStateRequest == null)
			{
				ChangeSummonEntityStateRequest = new ChangeSummonEntityStateRequest();
			}
			ChangeSummonEntityStateRequest.MergeFrom(other.ChangeSummonEntityStateRequest);
			break;
		case MessageOneofCase.RoleTrialSceneRollbackRequest:
			if (RoleTrialSceneRollbackRequest == null)
			{
				RoleTrialSceneRollbackRequest = new RoleTrialSceneRollbackRequest();
			}
			RoleTrialSceneRollbackRequest.MergeFrom(other.RoleTrialSceneRollbackRequest);
			break;
		case MessageOneofCase.CombatMaxCaseMessageRequest:
			if (CombatMaxCaseMessageRequest == null)
			{
				CombatMaxCaseMessageRequest = new CombatMaxCaseMessageRequest();
			}
			CombatMaxCaseMessageRequest.MergeFrom(other.CombatMaxCaseMessageRequest);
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
			case 10u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 16u:
				RequestId = input.ReadInt32();
				break;
			case 26u:
			{
				CreateBulletRequest createBulletRequest = new CreateBulletRequest();
				if (messageCase_ == MessageOneofCase.CreateBulletRequest)
				{
					createBulletRequest.MergeFrom(CreateBulletRequest);
				}
				input.ReadMessage((IMessage)(object)createBulletRequest);
				CreateBulletRequest = createBulletRequest;
				break;
			}
			case 34u:
			{
				DestroyBulletRequest destroyBulletRequest = new DestroyBulletRequest();
				if (messageCase_ == MessageOneofCase.DestroyBulletRequest)
				{
					destroyBulletRequest.MergeFrom(DestroyBulletRequest);
				}
				input.ReadMessage((IMessage)(object)destroyBulletRequest);
				DestroyBulletRequest = destroyBulletRequest;
				break;
			}
			case 42u:
			{
				DamageExecuteRequest damageExecuteRequest = new DamageExecuteRequest();
				if (messageCase_ == MessageOneofCase.DamageExecuteRequest)
				{
					damageExecuteRequest.MergeFrom(DamageExecuteRequest);
				}
				input.ReadMessage((IMessage)(object)damageExecuteRequest);
				DamageExecuteRequest = damageExecuteRequest;
				break;
			}
			case 50u:
			{
				ApplyGameplayEffectRequest applyGameplayEffectRequest = new ApplyGameplayEffectRequest();
				if (messageCase_ == MessageOneofCase.ApplyGameplayEffectRequest)
				{
					applyGameplayEffectRequest.MergeFrom(ApplyGameplayEffectRequest);
				}
				input.ReadMessage((IMessage)(object)applyGameplayEffectRequest);
				ApplyGameplayEffectRequest = applyGameplayEffectRequest;
				break;
			}
			case 58u:
			{
				RemoveGameplayEffectRequest removeGameplayEffectRequest = new RemoveGameplayEffectRequest();
				if (messageCase_ == MessageOneofCase.RemoveGameplayEffectRequest)
				{
					removeGameplayEffectRequest.MergeFrom(RemoveGameplayEffectRequest);
				}
				input.ReadMessage((IMessage)(object)removeGameplayEffectRequest);
				RemoveGameplayEffectRequest = removeGameplayEffectRequest;
				break;
			}
			case 66u:
			{
				HitRequest hitRequest = new HitRequest();
				if (messageCase_ == MessageOneofCase.HitRequest)
				{
					hitRequest.MergeFrom(HitRequest);
				}
				input.ReadMessage((IMessage)(object)hitRequest);
				HitRequest = hitRequest;
				break;
			}
			case 74u:
			{
				HitEndRequest hitEndRequest = new HitEndRequest();
				if (messageCase_ == MessageOneofCase.HitEndRequest)
				{
					hitEndRequest.MergeFrom(HitEndRequest);
				}
				input.ReadMessage((IMessage)(object)hitEndRequest);
				HitEndRequest = hitEndRequest;
				break;
			}
			case 82u:
			{
				SkillRequest skillRequest = new SkillRequest();
				if (messageCase_ == MessageOneofCase.SkillRequest)
				{
					skillRequest.MergeFrom(SkillRequest);
				}
				input.ReadMessage((IMessage)(object)skillRequest);
				SkillRequest = skillRequest;
				break;
			}
			case 90u:
			{
				UseSkillRequest useSkillRequest = new UseSkillRequest();
				if (messageCase_ == MessageOneofCase.UseSkillRequest)
				{
					useSkillRequest.MergeFrom(UseSkillRequest);
				}
				input.ReadMessage((IMessage)(object)useSkillRequest);
				UseSkillRequest = useSkillRequest;
				break;
			}
			case 98u:
			{
				EndSkillRequest endSkillRequest = new EndSkillRequest();
				if (messageCase_ == MessageOneofCase.EndSkillRequest)
				{
					endSkillRequest.MergeFrom(EndSkillRequest);
				}
				input.ReadMessage((IMessage)(object)endSkillRequest);
				EndSkillRequest = endSkillRequest;
				break;
			}
			case 106u:
			{
				PartUpdateRequest partUpdateRequest = new PartUpdateRequest();
				if (messageCase_ == MessageOneofCase.PartUpdateRequest)
				{
					partUpdateRequest.MergeFrom(PartUpdateRequest);
				}
				input.ReadMessage((IMessage)(object)partUpdateRequest);
				PartUpdateRequest = partUpdateRequest;
				break;
			}
			case 114u:
			{
				MaterialRequest materialRequest = new MaterialRequest();
				if (messageCase_ == MessageOneofCase.MaterialRequest)
				{
					materialRequest.MergeFrom(MaterialRequest);
				}
				input.ReadMessage((IMessage)(object)materialRequest);
				MaterialRequest = materialRequest;
				break;
			}
			case 122u:
			{
				GameplayCueRequest gameplayCueRequest = new GameplayCueRequest();
				if (messageCase_ == MessageOneofCase.GameplayCueRequest)
				{
					gameplayCueRequest.MergeFrom(GameplayCueRequest);
				}
				input.ReadMessage((IMessage)(object)gameplayCueRequest);
				GameplayCueRequest = gameplayCueRequest;
				break;
			}
			case 130u:
			{
				EntityIsVisibleRequest entityIsVisibleRequest = new EntityIsVisibleRequest();
				if (messageCase_ == MessageOneofCase.EntityIsVisibleRequest)
				{
					entityIsVisibleRequest.MergeFrom(EntityIsVisibleRequest);
				}
				input.ReadMessage((IMessage)(object)entityIsVisibleRequest);
				EntityIsVisibleRequest = entityIsVisibleRequest;
				break;
			}
			case 138u:
			{
				SwitchCharacterStateRequest switchCharacterStateRequest = new SwitchCharacterStateRequest();
				if (messageCase_ == MessageOneofCase.SwitchCharacterStateRequest)
				{
					switchCharacterStateRequest.MergeFrom(SwitchCharacterStateRequest);
				}
				input.ReadMessage((IMessage)(object)switchCharacterStateRequest);
				SwitchCharacterStateRequest = switchCharacterStateRequest;
				break;
			}
			case 146u:
			{
				LogicStateInitRequest logicStateInitRequest = new LogicStateInitRequest();
				if (messageCase_ == MessageOneofCase.LogicStateInitRequest)
				{
					logicStateInitRequest.MergeFrom(LogicStateInitRequest);
				}
				input.ReadMessage((IMessage)(object)logicStateInitRequest);
				LogicStateInitRequest = logicStateInitRequest;
				break;
			}
			case 154u:
			{
				SwitchLogicStateRequest switchLogicStateRequest = new SwitchLogicStateRequest();
				if (messageCase_ == MessageOneofCase.SwitchLogicStateRequest)
				{
					switchLogicStateRequest.MergeFrom(SwitchLogicStateRequest);
				}
				input.ReadMessage((IMessage)(object)switchLogicStateRequest);
				SwitchLogicStateRequest = switchLogicStateRequest;
				break;
			}
			case 162u:
			{
				AnimationStateChangedRequest animationStateChangedRequest = new AnimationStateChangedRequest();
				if (messageCase_ == MessageOneofCase.AnimationStateChangedRequest)
				{
					animationStateChangedRequest.MergeFrom(AnimationStateChangedRequest);
				}
				input.ReadMessage((IMessage)(object)animationStateChangedRequest);
				AnimationStateChangedRequest = animationStateChangedRequest;
				break;
			}
			case 170u:
			{
				AnimationStateInitRequest animationStateInitRequest = new AnimationStateInitRequest();
				if (messageCase_ == MessageOneofCase.AnimationStateInitRequest)
				{
					animationStateInitRequest.MergeFrom(AnimationStateInitRequest);
				}
				input.ReadMessage((IMessage)(object)animationStateInitRequest);
				AnimationStateInitRequest = animationStateInitRequest;
				break;
			}
			case 178u:
			{
				ModifyBulletParamsRequest modifyBulletParamsRequest = new ModifyBulletParamsRequest();
				if (messageCase_ == MessageOneofCase.ModifyBulletParamsRequest)
				{
					modifyBulletParamsRequest.MergeFrom(ModifyBulletParamsRequest);
				}
				input.ReadMessage((IMessage)(object)modifyBulletParamsRequest);
				ModifyBulletParamsRequest = modifyBulletParamsRequest;
				break;
			}
			case 186u:
			{
				DrownRequest drownRequest = new DrownRequest();
				if (messageCase_ == MessageOneofCase.DrownRequest)
				{
					drownRequest.MergeFrom(DrownRequest);
				}
				input.ReadMessage((IMessage)(object)drownRequest);
				DrownRequest = drownRequest;
				break;
			}
			case 194u:
			{
				OrderApplyBuffRequest orderApplyBuffRequest = new OrderApplyBuffRequest();
				if (messageCase_ == MessageOneofCase.OrderApplyBuffRequest)
				{
					orderApplyBuffRequest.MergeFrom(OrderApplyBuffRequest);
				}
				input.ReadMessage((IMessage)(object)orderApplyBuffRequest);
				OrderApplyBuffRequest = orderApplyBuffRequest;
				break;
			}
			case 202u:
			{
				OrderRemoveBuffRequest orderRemoveBuffRequest = new OrderRemoveBuffRequest();
				if (messageCase_ == MessageOneofCase.OrderRemoveBuffRequest)
				{
					orderRemoveBuffRequest.MergeFrom(OrderRemoveBuffRequest);
				}
				input.ReadMessage((IMessage)(object)orderRemoveBuffRequest);
				OrderRemoveBuffRequest = orderRemoveBuffRequest;
				break;
			}
			case 210u:
			{
				ActivateBuffRequest activateBuffRequest = new ActivateBuffRequest();
				if (messageCase_ == MessageOneofCase.ActivateBuffRequest)
				{
					activateBuffRequest.MergeFrom(ActivateBuffRequest);
				}
				input.ReadMessage((IMessage)(object)activateBuffRequest);
				ActivateBuffRequest = activateBuffRequest;
				break;
			}
			case 218u:
			{
				OrderRemoveBuffByTagsRequest orderRemoveBuffByTagsRequest = new OrderRemoveBuffByTagsRequest();
				if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsRequest)
				{
					orderRemoveBuffByTagsRequest.MergeFrom(OrderRemoveBuffByTagsRequest);
				}
				input.ReadMessage((IMessage)(object)orderRemoveBuffByTagsRequest);
				OrderRemoveBuffByTagsRequest = orderRemoveBuffByTagsRequest;
				break;
			}
			case 226u:
			{
				AiInformationRequest aiInformationRequest = new AiInformationRequest();
				if (messageCase_ == MessageOneofCase.AiInformationRequest)
				{
					aiInformationRequest.MergeFrom(AiInformationRequest);
				}
				input.ReadMessage((IMessage)(object)aiInformationRequest);
				AiInformationRequest = aiInformationRequest;
				break;
			}
			case 234u:
			{
				ToughCalcExtraRatioChangeRequest toughCalcExtraRatioChangeRequest = new ToughCalcExtraRatioChangeRequest();
				if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeRequest)
				{
					toughCalcExtraRatioChangeRequest.MergeFrom(ToughCalcExtraRatioChangeRequest);
				}
				input.ReadMessage((IMessage)(object)toughCalcExtraRatioChangeRequest);
				ToughCalcExtraRatioChangeRequest = toughCalcExtraRatioChangeRequest;
				break;
			}
			case 242u:
			{
				BattleStateChangeRequest battleStateChangeRequest = new BattleStateChangeRequest();
				if (messageCase_ == MessageOneofCase.BattleStateChangeRequest)
				{
					battleStateChangeRequest.MergeFrom(BattleStateChangeRequest);
				}
				input.ReadMessage((IMessage)(object)battleStateChangeRequest);
				BattleStateChangeRequest = battleStateChangeRequest;
				break;
			}
			case 250u:
			{
				AnimationGameplayTagRequest animationGameplayTagRequest = new AnimationGameplayTagRequest();
				if (messageCase_ == MessageOneofCase.AnimationGameplayTagRequest)
				{
					animationGameplayTagRequest.MergeFrom(AnimationGameplayTagRequest);
				}
				input.ReadMessage((IMessage)(object)animationGameplayTagRequest);
				AnimationGameplayTagRequest = animationGameplayTagRequest;
				break;
			}
			case 258u:
			{
				BoneVisibleChangeRequest boneVisibleChangeRequest = new BoneVisibleChangeRequest();
				if (messageCase_ == MessageOneofCase.BoneVisibleChangeRequest)
				{
					boneVisibleChangeRequest.MergeFrom(BoneVisibleChangeRequest);
				}
				input.ReadMessage((IMessage)(object)boneVisibleChangeRequest);
				BoneVisibleChangeRequest = boneVisibleChangeRequest;
				break;
			}
			case 266u:
			{
				AiBlackboardsRequest aiBlackboardsRequest = new AiBlackboardsRequest();
				if (messageCase_ == MessageOneofCase.AiBlackboardsRequest)
				{
					aiBlackboardsRequest.MergeFrom(AiBlackboardsRequest);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardsRequest);
				AiBlackboardsRequest = aiBlackboardsRequest;
				break;
			}
			case 274u:
			{
				AiBlackboardCdRequest aiBlackboardCdRequest = new AiBlackboardCdRequest();
				if (messageCase_ == MessageOneofCase.AiBlackboardCdRequest)
				{
					aiBlackboardCdRequest.MergeFrom(AiBlackboardCdRequest);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardCdRequest);
				AiBlackboardCdRequest = aiBlackboardCdRequest;
				break;
			}
			case 282u:
			{
				AiHateRequest aiHateRequest = new AiHateRequest();
				if (messageCase_ == MessageOneofCase.AiHateRequest)
				{
					aiHateRequest.MergeFrom(AiHateRequest);
				}
				input.ReadMessage((IMessage)(object)aiHateRequest);
				AiHateRequest = aiHateRequest;
				break;
			}
			case 290u:
			{
				MonsterBoomRequest monsterBoomRequest = new MonsterBoomRequest();
				if (messageCase_ == MessageOneofCase.MonsterBoomRequest)
				{
					monsterBoomRequest.MergeFrom(MonsterBoomRequest);
				}
				input.ReadMessage((IMessage)(object)monsterBoomRequest);
				MonsterBoomRequest = monsterBoomRequest;
				break;
			}
			case 298u:
			{
				CaughtRequest caughtRequest = new CaughtRequest();
				if (messageCase_ == MessageOneofCase.CaughtRequest)
				{
					caughtRequest.MergeFrom(CaughtRequest);
				}
				input.ReadMessage((IMessage)(object)caughtRequest);
				CaughtRequest = caughtRequest;
				break;
			}
			case 306u:
			{
				EntityStaticHookMoveRequest entityStaticHookMoveRequest = new EntityStaticHookMoveRequest();
				if (messageCase_ == MessageOneofCase.EntityStaticHookMoveRequest)
				{
					entityStaticHookMoveRequest.MergeFrom(EntityStaticHookMoveRequest);
				}
				input.ReadMessage((IMessage)(object)entityStaticHookMoveRequest);
				EntityStaticHookMoveRequest = entityStaticHookMoveRequest;
				break;
			}
			case 314u:
			{
				ChangeStateRequest changeStateRequest = new ChangeStateRequest();
				if (messageCase_ == MessageOneofCase.ChangeStateRequest)
				{
					changeStateRequest.MergeFrom(ChangeStateRequest);
				}
				input.ReadMessage((IMessage)(object)changeStateRequest);
				ChangeStateRequest = changeStateRequest;
				break;
			}
			case 322u:
			{
				ChangeStateConfirmRequest changeStateConfirmRequest = new ChangeStateConfirmRequest();
				if (messageCase_ == MessageOneofCase.ChangeStateConfirmRequest)
				{
					changeStateConfirmRequest.MergeFrom(ChangeStateConfirmRequest);
				}
				input.ReadMessage((IMessage)(object)changeStateConfirmRequest);
				ChangeStateConfirmRequest = changeStateConfirmRequest;
				break;
			}
			case 330u:
			{
				FsmConditionPassRequest fsmConditionPassRequest = new FsmConditionPassRequest();
				if (messageCase_ == MessageOneofCase.FsmConditionPassRequest)
				{
					fsmConditionPassRequest.MergeFrom(FsmConditionPassRequest);
				}
				input.ReadMessage((IMessage)(object)fsmConditionPassRequest);
				FsmConditionPassRequest = fsmConditionPassRequest;
				break;
			}
			case 338u:
			{
				BuffStackCountRequest buffStackCountRequest = new BuffStackCountRequest();
				if (messageCase_ == MessageOneofCase.BuffStackCountRequest)
				{
					buffStackCountRequest.MergeFrom(BuffStackCountRequest);
				}
				input.ReadMessage((IMessage)(object)buffStackCountRequest);
				BuffStackCountRequest = buffStackCountRequest;
				break;
			}
			case 346u:
			{
				ANStartRequest aNStartRequest = new ANStartRequest();
				if (messageCase_ == MessageOneofCase.ANStartRequest)
				{
					aNStartRequest.MergeFrom(ANStartRequest);
				}
				input.ReadMessage((IMessage)(object)aNStartRequest);
				ANStartRequest = aNStartRequest;
				break;
			}
			case 354u:
			{
				UseSkillFailRequest useSkillFailRequest = new UseSkillFailRequest();
				if (messageCase_ == MessageOneofCase.UseSkillFailRequest)
				{
					useSkillFailRequest.MergeFrom(UseSkillFailRequest);
				}
				input.ReadMessage((IMessage)(object)useSkillFailRequest);
				UseSkillFailRequest = useSkillFailRequest;
				break;
			}
			case 362u:
			{
				EnterViewDirectionRequest enterViewDirectionRequest = new EnterViewDirectionRequest();
				if (messageCase_ == MessageOneofCase.EnterViewDirectionRequest)
				{
					enterViewDirectionRequest.MergeFrom(EnterViewDirectionRequest);
				}
				input.ReadMessage((IMessage)(object)enterViewDirectionRequest);
				EnterViewDirectionRequest = enterViewDirectionRequest;
				break;
			}
			case 370u:
			{
				ExitViewDirectionRequest exitViewDirectionRequest = new ExitViewDirectionRequest();
				if (messageCase_ == MessageOneofCase.ExitViewDirectionRequest)
				{
					exitViewDirectionRequest.MergeFrom(ExitViewDirectionRequest);
				}
				input.ReadMessage((IMessage)(object)exitViewDirectionRequest);
				ExitViewDirectionRequest = exitViewDirectionRequest;
				break;
			}
			case 378u:
			{
				PassiveSkillAddRequest passiveSkillAddRequest = new PassiveSkillAddRequest();
				if (messageCase_ == MessageOneofCase.PassiveSkillAddRequest)
				{
					passiveSkillAddRequest.MergeFrom(PassiveSkillAddRequest);
				}
				input.ReadMessage((IMessage)(object)passiveSkillAddRequest);
				PassiveSkillAddRequest = passiveSkillAddRequest;
				break;
			}
			case 394u:
			{
				InterruptSkillInDelayRequest interruptSkillInDelayRequest = new InterruptSkillInDelayRequest();
				if (messageCase_ == MessageOneofCase.InterruptSkillInDelayRequest)
				{
					interruptSkillInDelayRequest.MergeFrom(InterruptSkillInDelayRequest);
				}
				input.ReadMessage((IMessage)(object)interruptSkillInDelayRequest);
				InterruptSkillInDelayRequest = interruptSkillInDelayRequest;
				break;
			}
			case 402u:
			{
				TriggerExitSkillRequest triggerExitSkillRequest = new TriggerExitSkillRequest();
				if (messageCase_ == MessageOneofCase.TriggerExitSkillRequest)
				{
					triggerExitSkillRequest.MergeFrom(TriggerExitSkillRequest);
				}
				input.ReadMessage((IMessage)(object)triggerExitSkillRequest);
				TriggerExitSkillRequest = triggerExitSkillRequest;
				break;
			}
			case 442u:
			{
				ActorVisibleRequest actorVisibleRequest = new ActorVisibleRequest();
				if (messageCase_ == MessageOneofCase.ActorVisibleRequest)
				{
					actorVisibleRequest.MergeFrom(ActorVisibleRequest);
				}
				input.ReadMessage((IMessage)(object)actorVisibleRequest);
				ActorVisibleRequest = actorVisibleRequest;
				break;
			}
			case 450u:
			{
				BuffEffectRequest buffEffectRequest = new BuffEffectRequest();
				if (messageCase_ == MessageOneofCase.BuffEffectRequest)
				{
					buffEffectRequest.MergeFrom(BuffEffectRequest);
				}
				input.ReadMessage((IMessage)(object)buffEffectRequest);
				BuffEffectRequest = buffEffectRequest;
				break;
			}
			case 458u:
			{
				FragileChangeRequest fragileChangeRequest = new FragileChangeRequest();
				if (messageCase_ == MessageOneofCase.FragileChangeRequest)
				{
					fragileChangeRequest.MergeFrom(FragileChangeRequest);
				}
				input.ReadMessage((IMessage)(object)fragileChangeRequest);
				FragileChangeRequest = fragileChangeRequest;
				break;
			}
			case 466u:
			{
				RTimeStopRequest rTimeStopRequest = new RTimeStopRequest();
				if (messageCase_ == MessageOneofCase.RTimeStopRequest)
				{
					rTimeStopRequest.MergeFrom(RTimeStopRequest);
				}
				input.ReadMessage((IMessage)(object)rTimeStopRequest);
				RTimeStopRequest = rTimeStopRequest;
				break;
			}
			case 474u:
			{
				DrownEndTeleportRequest drownEndTeleportRequest = new DrownEndTeleportRequest();
				if (messageCase_ == MessageOneofCase.DrownEndTeleportRequest)
				{
					drownEndTeleportRequest.MergeFrom(DrownEndTeleportRequest);
				}
				input.ReadMessage((IMessage)(object)drownEndTeleportRequest);
				DrownEndTeleportRequest = drownEndTeleportRequest;
				break;
			}
			case 482u:
			{
				MonsterDrownRequest monsterDrownRequest = new MonsterDrownRequest();
				if (messageCase_ == MessageOneofCase.MonsterDrownRequest)
				{
					monsterDrownRequest.MergeFrom(MonsterDrownRequest);
				}
				input.ReadMessage((IMessage)(object)monsterDrownRequest);
				MonsterDrownRequest = monsterDrownRequest;
				break;
			}
			case 490u:
			{
				PassiveSkillRemoveRequest passiveSkillRemoveRequest = new PassiveSkillRemoveRequest();
				if (messageCase_ == MessageOneofCase.PassiveSkillRemoveRequest)
				{
					passiveSkillRemoveRequest.MergeFrom(PassiveSkillRemoveRequest);
				}
				input.ReadMessage((IMessage)(object)passiveSkillRemoveRequest);
				PassiveSkillRemoveRequest = passiveSkillRemoveRequest;
				break;
			}
			case 498u:
			{
				RTimeStopInstRequest rTimeStopInstRequest = new RTimeStopInstRequest();
				if (messageCase_ == MessageOneofCase.RTimeStopInstRequest)
				{
					rTimeStopInstRequest.MergeFrom(RTimeStopInstRequest);
				}
				input.ReadMessage((IMessage)(object)rTimeStopInstRequest);
				RTimeStopInstRequest = rTimeStopInstRequest;
				break;
			}
			case 506u:
			{
				FsmStateBehaviorRequest fsmStateBehaviorRequest = new FsmStateBehaviorRequest();
				if (messageCase_ == MessageOneofCase.FsmStateBehaviorRequest)
				{
					fsmStateBehaviorRequest.MergeFrom(FsmStateBehaviorRequest);
				}
				input.ReadMessage((IMessage)(object)fsmStateBehaviorRequest);
				FsmStateBehaviorRequest = fsmStateBehaviorRequest;
				break;
			}
			case 514u:
			{
				FsmPlayMontageRequest fsmPlayMontageRequest = new FsmPlayMontageRequest();
				if (messageCase_ == MessageOneofCase.FsmPlayMontageRequest)
				{
					fsmPlayMontageRequest.MergeFrom(FsmPlayMontageRequest);
				}
				input.ReadMessage((IMessage)(object)fsmPlayMontageRequest);
				FsmPlayMontageRequest = fsmPlayMontageRequest;
				break;
			}
			case 522u:
			{
				RTimeStopAnimRequest rTimeStopAnimRequest = new RTimeStopAnimRequest();
				if (messageCase_ == MessageOneofCase.RTimeStopAnimRequest)
				{
					rTimeStopAnimRequest.MergeFrom(RTimeStopAnimRequest);
				}
				input.ReadMessage((IMessage)(object)rTimeStopAnimRequest);
				RTimeStopAnimRequest = rTimeStopAnimRequest;
				break;
			}
			case 530u:
			{
				SwitchRoleRequest switchRoleRequest = new SwitchRoleRequest();
				if (messageCase_ == MessageOneofCase.SwitchRoleRequest)
				{
					switchRoleRequest.MergeFrom(SwitchRoleRequest);
				}
				input.ReadMessage((IMessage)(object)switchRoleRequest);
				SwitchRoleRequest = switchRoleRequest;
				break;
			}
			case 538u:
			{
				GameplayTagRequest gameplayTagRequest = new GameplayTagRequest();
				if (messageCase_ == MessageOneofCase.GameplayTagRequest)
				{
					gameplayTagRequest.MergeFrom(GameplayTagRequest);
				}
				input.ReadMessage((IMessage)(object)gameplayTagRequest);
				GameplayTagRequest = gameplayTagRequest;
				break;
			}
			case 546u:
			{
				ExecuteQteRequest executeQteRequest = new ExecuteQteRequest();
				if (messageCase_ == MessageOneofCase.ExecuteQteRequest)
				{
					executeQteRequest.MergeFrom(ExecuteQteRequest);
				}
				input.ReadMessage((IMessage)(object)executeQteRequest);
				ExecuteQteRequest = executeQteRequest;
				break;
			}
			case 554u:
			{
				CombineEntitiesRequest combineEntitiesRequest = new CombineEntitiesRequest();
				if (messageCase_ == MessageOneofCase.CombineEntitiesRequest)
				{
					combineEntitiesRequest.MergeFrom(CombineEntitiesRequest);
				}
				input.ReadMessage((IMessage)(object)combineEntitiesRequest);
				CombineEntitiesRequest = combineEntitiesRequest;
				break;
			}
			case 562u:
			{
				DissolveCombineRelationRequest dissolveCombineRelationRequest = new DissolveCombineRelationRequest();
				if (messageCase_ == MessageOneofCase.DissolveCombineRelationRequest)
				{
					dissolveCombineRelationRequest.MergeFrom(DissolveCombineRelationRequest);
				}
				input.ReadMessage((IMessage)(object)dissolveCombineRelationRequest);
				DissolveCombineRelationRequest = dissolveCombineRelationRequest;
				break;
			}
			case 570u:
			{
				ClientCurrentRoleReportRequest clientCurrentRoleReportRequest = new ClientCurrentRoleReportRequest();
				if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportRequest)
				{
					clientCurrentRoleReportRequest.MergeFrom(ClientCurrentRoleReportRequest);
				}
				input.ReadMessage((IMessage)(object)clientCurrentRoleReportRequest);
				ClientCurrentRoleReportRequest = clientCurrentRoleReportRequest;
				break;
			}
			case 578u:
			{
				GaSwitchCommonEnemyProCampRequest gaSwitchCommonEnemyProCampRequest = new GaSwitchCommonEnemyProCampRequest();
				if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampRequest)
				{
					gaSwitchCommonEnemyProCampRequest.MergeFrom(GaSwitchCommonEnemyProCampRequest);
				}
				input.ReadMessage((IMessage)(object)gaSwitchCommonEnemyProCampRequest);
				GaSwitchCommonEnemyProCampRequest = gaSwitchCommonEnemyProCampRequest;
				break;
			}
			case 586u:
			{
				ChangeSummonEntityStateRequest changeSummonEntityStateRequest = new ChangeSummonEntityStateRequest();
				if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateRequest)
				{
					changeSummonEntityStateRequest.MergeFrom(ChangeSummonEntityStateRequest);
				}
				input.ReadMessage((IMessage)(object)changeSummonEntityStateRequest);
				ChangeSummonEntityStateRequest = changeSummonEntityStateRequest;
				break;
			}
			case 594u:
			{
				RoleTrialSceneRollbackRequest roleTrialSceneRollbackRequest = new RoleTrialSceneRollbackRequest();
				if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackRequest)
				{
					roleTrialSceneRollbackRequest.MergeFrom(RoleTrialSceneRollbackRequest);
				}
				input.ReadMessage((IMessage)(object)roleTrialSceneRollbackRequest);
				RoleTrialSceneRollbackRequest = roleTrialSceneRollbackRequest;
				break;
			}
			case 794u:
			{
				CombatMaxCaseMessageRequest combatMaxCaseMessageRequest = new CombatMaxCaseMessageRequest();
				if (messageCase_ == MessageOneofCase.CombatMaxCaseMessageRequest)
				{
					combatMaxCaseMessageRequest.MergeFrom(CombatMaxCaseMessageRequest);
				}
				input.ReadMessage((IMessage)(object)combatMaxCaseMessageRequest);
				CombatMaxCaseMessageRequest = combatMaxCaseMessageRequest;
				break;
			}
			}
		}
	}
}
