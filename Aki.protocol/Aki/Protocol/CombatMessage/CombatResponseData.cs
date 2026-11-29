using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.Ai;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatResponseData : IMessage<CombatResponseData>, IMessage, IEquatable<CombatResponseData>, IDeepCloneable<CombatResponseData>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		CreateBulletResponse = 3,
		DestroyBulletResponse = 4,
		DamageExecuteResponse = 5,
		ApplyGameplayEffectResponse = 6,
		RemoveGameplayEffectResponse = 7,
		HitResponse = 8,
		HitEndResponse = 9,
		SkillResponse = 10,
		UseSkillResponse = 11,
		EndSkillResponse = 12,
		PartUpdateResponse = 13,
		MaterialResponse = 14,
		GameplayCueResponse = 15,
		EntityIsVisibleResponse = 16,
		SwitchCharacterStateResponse = 17,
		LogicStateInitResponse = 18,
		SwitchLogicStateResponse = 19,
		AnimationStateChangedResponse = 20,
		AnimationStateInitResponse = 21,
		ModifyBulletParamsResponse = 22,
		DrownResponse = 23,
		OrderApplyBuffResponse = 24,
		OrderRemoveBuffResponse = 25,
		ActivateBuffResponse = 26,
		OrderRemoveBuffByTagsResponse = 27,
		AiInformationResponse = 28,
		ToughCalcExtraRatioChangeResponse = 29,
		BattleStateChangeResponse = 30,
		AnimationGameplayTagResponse = 31,
		BoneVisibleChangeResponse = 32,
		AiBlackboardsResponse = 33,
		AiBlackboardCdResponse = 34,
		AiHateResponse = 35,
		MonsterBoomResponse = 36,
		CaughtResponse = 37,
		EntityStaticHookMoveResponse = 38,
		ChangeStateResponse = 39,
		ChangeStateConfirmResponse = 40,
		FsmConditionPassResponse = 41,
		BuffStackCountResponse = 42,
		ANStartResponse = 43,
		UseSkillFailResponse = 44,
		EnterViewDirectionResponse = 45,
		ExitViewDirectionResponse = 46,
		PassiveSkillAddResponse = 47,
		InterruptSkillInDelayResponse = 49,
		TriggerExitSkillResponse = 50,
		ActorVisibleResponse = 55,
		BuffEffectResponse = 56,
		FragileChangeResponse = 57,
		RTimeStopResponse = 58,
		DrownEndTeleportResponse = 59,
		MonsterDrownResponse = 60,
		PassiveSkillRemoveResponse = 61,
		RTimeStopInstResponse = 62,
		FsmStateBehaviorResponse = 63,
		FsmPlayMontageResponse = 64,
		RTimeStopAnimResponse = 65,
		SwitchRoleResponse = 66,
		GameplayTagResponse = 67,
		ExecuteQteResponse = 68,
		CombineEntitiesResponse = 69,
		DissolveCombineRelationResponse = 70,
		ClientCurrentRoleReportResponse = 71,
		GaSwitchCommonEnemyProCampResponse = 72,
		ChangeSummonEntityStateResponse = 73,
		RoleTrialSceneRollbackResponse = 74,
		CombatDataMaxResponse = 100
	}

	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 1;

	private CombatCommon combatCommon_;

	public const int RequestIdFieldNumber = 2;

	private int requestId_;

	public const int CreateBulletResponseFieldNumber = 3;

	public const int DestroyBulletResponseFieldNumber = 4;

	public const int DamageExecuteResponseFieldNumber = 5;

	public const int ApplyGameplayEffectResponseFieldNumber = 6;

	public const int RemoveGameplayEffectResponseFieldNumber = 7;

	public const int HitResponseFieldNumber = 8;

	public const int HitEndResponseFieldNumber = 9;

	public const int SkillResponseFieldNumber = 10;

	public const int UseSkillResponseFieldNumber = 11;

	public const int EndSkillResponseFieldNumber = 12;

	public const int PartUpdateResponseFieldNumber = 13;

	public const int MaterialResponseFieldNumber = 14;

	public const int GameplayCueResponseFieldNumber = 15;

	public const int EntityIsVisibleResponseFieldNumber = 16;

	public const int SwitchCharacterStateResponseFieldNumber = 17;

	public const int LogicStateInitResponseFieldNumber = 18;

	public const int SwitchLogicStateResponseFieldNumber = 19;

	public const int AnimationStateChangedResponseFieldNumber = 20;

	public const int AnimationStateInitResponseFieldNumber = 21;

	public const int ModifyBulletParamsResponseFieldNumber = 22;

	public const int DrownResponseFieldNumber = 23;

	public const int OrderApplyBuffResponseFieldNumber = 24;

	public const int OrderRemoveBuffResponseFieldNumber = 25;

	public const int ActivateBuffResponseFieldNumber = 26;

	public const int OrderRemoveBuffByTagsResponseFieldNumber = 27;

	public const int AiInformationResponseFieldNumber = 28;

	public const int ToughCalcExtraRatioChangeResponseFieldNumber = 29;

	public const int BattleStateChangeResponseFieldNumber = 30;

	public const int AnimationGameplayTagResponseFieldNumber = 31;

	public const int BoneVisibleChangeResponseFieldNumber = 32;

	public const int AiBlackboardsResponseFieldNumber = 33;

	public const int AiBlackboardCdResponseFieldNumber = 34;

	public const int AiHateResponseFieldNumber = 35;

	public const int MonsterBoomResponseFieldNumber = 36;

	public const int CaughtResponseFieldNumber = 37;

	public const int EntityStaticHookMoveResponseFieldNumber = 38;

	public const int ChangeStateResponseFieldNumber = 39;

	public const int ChangeStateConfirmResponseFieldNumber = 40;

	public const int FsmConditionPassResponseFieldNumber = 41;

	public const int BuffStackCountResponseFieldNumber = 42;

	public const int ANStartResponseFieldNumber = 43;

	public const int UseSkillFailResponseFieldNumber = 44;

	public const int EnterViewDirectionResponseFieldNumber = 45;

	public const int ExitViewDirectionResponseFieldNumber = 46;

	public const int PassiveSkillAddResponseFieldNumber = 47;

	public const int InterruptSkillInDelayResponseFieldNumber = 49;

	public const int TriggerExitSkillResponseFieldNumber = 50;

	public const int ActorVisibleResponseFieldNumber = 55;

	public const int BuffEffectResponseFieldNumber = 56;

	public const int FragileChangeResponseFieldNumber = 57;

	public const int RTimeStopResponseFieldNumber = 58;

	public const int DrownEndTeleportResponseFieldNumber = 59;

	public const int MonsterDrownResponseFieldNumber = 60;

	public const int PassiveSkillRemoveResponseFieldNumber = 61;

	public const int RTimeStopInstResponseFieldNumber = 62;

	public const int FsmStateBehaviorResponseFieldNumber = 63;

	public const int FsmPlayMontageResponseFieldNumber = 64;

	public const int RTimeStopAnimResponseFieldNumber = 65;

	public const int SwitchRoleResponseFieldNumber = 66;

	public const int GameplayTagResponseFieldNumber = 67;

	public const int ExecuteQteResponseFieldNumber = 68;

	public const int CombineEntitiesResponseFieldNumber = 69;

	public const int DissolveCombineRelationResponseFieldNumber = 70;

	public const int ClientCurrentRoleReportResponseFieldNumber = 71;

	public const int GaSwitchCommonEnemyProCampResponseFieldNumber = 72;

	public const int ChangeSummonEntityStateResponseFieldNumber = 73;

	public const int RoleTrialSceneRollbackResponseFieldNumber = 74;

	public const int CombatDataMaxResponseFieldNumber = 100;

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
	public CreateBulletResponse CreateBulletResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CreateBulletResponse)
			{
				return null;
			}
			return (CreateBulletResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CreateBulletResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletResponse DestroyBulletResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DestroyBulletResponse)
			{
				return null;
			}
			return (DestroyBulletResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DestroyBulletResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteResponse DamageExecuteResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DamageExecuteResponse)
			{
				return null;
			}
			return (DamageExecuteResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DamageExecuteResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectResponse ApplyGameplayEffectResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyGameplayEffectResponse)
			{
				return null;
			}
			return (ApplyGameplayEffectResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyGameplayEffectResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectResponse RemoveGameplayEffectResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveGameplayEffectResponse)
			{
				return null;
			}
			return (RemoveGameplayEffectResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveGameplayEffectResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitResponse HitResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.HitResponse)
			{
				return null;
			}
			return (HitResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.HitResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitEndResponse HitEndResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.HitEndResponse)
			{
				return null;
			}
			return (HitEndResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.HitEndResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillResponse SkillResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SkillResponse)
			{
				return null;
			}
			return (SkillResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SkillResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillResponse UseSkillResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.UseSkillResponse)
			{
				return null;
			}
			return (UseSkillResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.UseSkillResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillResponse EndSkillResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EndSkillResponse)
			{
				return null;
			}
			return (EndSkillResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EndSkillResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartUpdateResponse PartUpdateResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PartUpdateResponse)
			{
				return null;
			}
			return (PartUpdateResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PartUpdateResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialResponse MaterialResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MaterialResponse)
			{
				return null;
			}
			return (MaterialResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MaterialResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayCueResponse GameplayCueResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayCueResponse)
			{
				return null;
			}
			return (GameplayCueResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayCueResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityIsVisibleResponse EntityIsVisibleResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityIsVisibleResponse)
			{
				return null;
			}
			return (EntityIsVisibleResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityIsVisibleResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStateResponse SwitchCharacterStateResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchCharacterStateResponse)
			{
				return null;
			}
			return (SwitchCharacterStateResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchCharacterStateResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateInitResponse LogicStateInitResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.LogicStateInitResponse)
			{
				return null;
			}
			return (LogicStateInitResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.LogicStateInitResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStateResponse SwitchLogicStateResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchLogicStateResponse)
			{
				return null;
			}
			return (SwitchLogicStateResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchLogicStateResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedResponse AnimationStateChangedResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateChangedResponse)
			{
				return null;
			}
			return (AnimationStateChangedResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateChangedResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitResponse AnimationStateInitResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateInitResponse)
			{
				return null;
			}
			return (AnimationStateInitResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateInitResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsResponse ModifyBulletParamsResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ModifyBulletParamsResponse)
			{
				return null;
			}
			return (ModifyBulletParamsResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ModifyBulletParamsResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownResponse DrownResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownResponse)
			{
				return null;
			}
			return (DrownResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffResponse OrderApplyBuffResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderApplyBuffResponse)
			{
				return null;
			}
			return (OrderApplyBuffResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderApplyBuffResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffResponse OrderRemoveBuffResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderRemoveBuffResponse)
			{
				return null;
			}
			return (OrderRemoveBuffResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderRemoveBuffResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateBuffResponse ActivateBuffResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActivateBuffResponse)
			{
				return null;
			}
			return (ActivateBuffResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActivateBuffResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffByTagsResponse OrderRemoveBuffByTagsResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderRemoveBuffByTagsResponse)
			{
				return null;
			}
			return (OrderRemoveBuffByTagsResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderRemoveBuffByTagsResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformationResponse AiInformationResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiInformationResponse)
			{
				return null;
			}
			return (AiInformationResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiInformationResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToughCalcExtraRatioChangeResponse ToughCalcExtraRatioChangeResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ToughCalcExtraRatioChangeResponse)
			{
				return null;
			}
			return (ToughCalcExtraRatioChangeResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ToughCalcExtraRatioChangeResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStateChangeResponse BattleStateChangeResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BattleStateChangeResponse)
			{
				return null;
			}
			return (BattleStateChangeResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BattleStateChangeResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagResponse AnimationGameplayTagResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationGameplayTagResponse)
			{
				return null;
			}
			return (AnimationGameplayTagResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationGameplayTagResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangeResponse BoneVisibleChangeResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BoneVisibleChangeResponse)
			{
				return null;
			}
			return (BoneVisibleChangeResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BoneVisibleChangeResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardsResponse AiBlackboardsResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardsResponse)
			{
				return null;
			}
			return (AiBlackboardsResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardsResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdResponse AiBlackboardCdResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardCdResponse)
			{
				return null;
			}
			return (AiBlackboardCdResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardCdResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiHateResponse AiHateResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiHateResponse)
			{
				return null;
			}
			return (AiHateResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiHateResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterBoomResponse MonsterBoomResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MonsterBoomResponse)
			{
				return null;
			}
			return (MonsterBoomResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MonsterBoomResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtResponse CaughtResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CaughtResponse)
			{
				return null;
			}
			return (CaughtResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CaughtResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMoveResponse EntityStaticHookMoveResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityStaticHookMoveResponse)
			{
				return null;
			}
			return (EntityStaticHookMoveResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityStaticHookMoveResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateResponse ChangeStateResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateResponse)
			{
				return null;
			}
			return (ChangeStateResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmResponse ChangeStateConfirmResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateConfirmResponse)
			{
				return null;
			}
			return (ChangeStateConfirmResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateConfirmResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmConditionPassResponse FsmConditionPassResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmConditionPassResponse)
			{
				return null;
			}
			return (FsmConditionPassResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmConditionPassResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountResponse BuffStackCountResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffStackCountResponse)
			{
				return null;
			}
			return (BuffStackCountResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffStackCountResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartResponse ANStartResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ANStartResponse)
			{
				return null;
			}
			return (ANStartResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ANStartResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillFailResponse UseSkillFailResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.UseSkillFailResponse)
			{
				return null;
			}
			return (UseSkillFailResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.UseSkillFailResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterViewDirectionResponse EnterViewDirectionResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EnterViewDirectionResponse)
			{
				return null;
			}
			return (EnterViewDirectionResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EnterViewDirectionResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExitViewDirectionResponse ExitViewDirectionResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExitViewDirectionResponse)
			{
				return null;
			}
			return (ExitViewDirectionResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExitViewDirectionResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddResponse PassiveSkillAddResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillAddResponse)
			{
				return null;
			}
			return (PassiveSkillAddResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillAddResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InterruptSkillInDelayResponse InterruptSkillInDelayResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.InterruptSkillInDelayResponse)
			{
				return null;
			}
			return (InterruptSkillInDelayResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.InterruptSkillInDelayResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerExitSkillResponse TriggerExitSkillResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.TriggerExitSkillResponse)
			{
				return null;
			}
			return (TriggerExitSkillResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.TriggerExitSkillResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActorVisibleResponse ActorVisibleResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActorVisibleResponse)
			{
				return null;
			}
			return (ActorVisibleResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActorVisibleResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectResponse BuffEffectResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffEffectResponse)
			{
				return null;
			}
			return (BuffEffectResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffEffectResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FragileChangeResponse FragileChangeResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FragileChangeResponse)
			{
				return null;
			}
			return (FragileChangeResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FragileChangeResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopResponse RTimeStopResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopResponse)
			{
				return null;
			}
			return (RTimeStopResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownEndTeleportResponse DrownEndTeleportResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownEndTeleportResponse)
			{
				return null;
			}
			return (DrownEndTeleportResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownEndTeleportResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterDrownResponse MonsterDrownResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MonsterDrownResponse)
			{
				return null;
			}
			return (MonsterDrownResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MonsterDrownResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillRemoveResponse PassiveSkillRemoveResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillRemoveResponse)
			{
				return null;
			}
			return (PassiveSkillRemoveResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillRemoveResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopInstResponse RTimeStopInstResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopInstResponse)
			{
				return null;
			}
			return (RTimeStopInstResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopInstResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateBehaviorResponse FsmStateBehaviorResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmStateBehaviorResponse)
			{
				return null;
			}
			return (FsmStateBehaviorResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmStateBehaviorResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmPlayMontageResponse FsmPlayMontageResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmPlayMontageResponse)
			{
				return null;
			}
			return (FsmPlayMontageResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmPlayMontageResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopAnimResponse RTimeStopAnimResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopAnimResponse)
			{
				return null;
			}
			return (RTimeStopAnimResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopAnimResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchRoleResponse SwitchRoleResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchRoleResponse)
			{
				return null;
			}
			return (SwitchRoleResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchRoleResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagResponse GameplayTagResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayTagResponse)
			{
				return null;
			}
			return (GameplayTagResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayTagResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQteResponse ExecuteQteResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExecuteQteResponse)
			{
				return null;
			}
			return (ExecuteQteResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExecuteQteResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombineEntitiesResponse CombineEntitiesResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombineEntitiesResponse)
			{
				return null;
			}
			return (CombineEntitiesResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombineEntitiesResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DissolveCombineRelationResponse DissolveCombineRelationResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DissolveCombineRelationResponse)
			{
				return null;
			}
			return (DissolveCombineRelationResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DissolveCombineRelationResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientCurrentRoleReportResponse ClientCurrentRoleReportResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ClientCurrentRoleReportResponse)
			{
				return null;
			}
			return (ClientCurrentRoleReportResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ClientCurrentRoleReportResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GaSwitchCommonEnemyProCampResponse GaSwitchCommonEnemyProCampResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GaSwitchCommonEnemyProCampResponse)
			{
				return null;
			}
			return (GaSwitchCommonEnemyProCampResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GaSwitchCommonEnemyProCampResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSummonEntityStateResponse ChangeSummonEntityStateResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeSummonEntityStateResponse)
			{
				return null;
			}
			return (ChangeSummonEntityStateResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeSummonEntityStateResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialSceneRollbackResponse RoleTrialSceneRollbackResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RoleTrialSceneRollbackResponse)
			{
				return null;
			}
			return (RoleTrialSceneRollbackResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RoleTrialSceneRollbackResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatDataMaxResponse CombatDataMaxResponse
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatDataMaxResponse)
			{
				return null;
			}
			return (CombatDataMaxResponse)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatDataMaxResponse : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatResponseData Create()
	{
		return new CombatResponseData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatResponseData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatResponseData(CombatResponseData other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		requestId_ = other.requestId_;
		switch (other.MessageCase)
		{
		case MessageOneofCase.CreateBulletResponse:
			CreateBulletResponse = other.CreateBulletResponse.Clone();
			break;
		case MessageOneofCase.DestroyBulletResponse:
			DestroyBulletResponse = other.DestroyBulletResponse.Clone();
			break;
		case MessageOneofCase.DamageExecuteResponse:
			DamageExecuteResponse = other.DamageExecuteResponse.Clone();
			break;
		case MessageOneofCase.ApplyGameplayEffectResponse:
			ApplyGameplayEffectResponse = other.ApplyGameplayEffectResponse.Clone();
			break;
		case MessageOneofCase.RemoveGameplayEffectResponse:
			RemoveGameplayEffectResponse = other.RemoveGameplayEffectResponse.Clone();
			break;
		case MessageOneofCase.HitResponse:
			HitResponse = other.HitResponse.Clone();
			break;
		case MessageOneofCase.HitEndResponse:
			HitEndResponse = other.HitEndResponse.Clone();
			break;
		case MessageOneofCase.SkillResponse:
			SkillResponse = other.SkillResponse.Clone();
			break;
		case MessageOneofCase.UseSkillResponse:
			UseSkillResponse = other.UseSkillResponse.Clone();
			break;
		case MessageOneofCase.EndSkillResponse:
			EndSkillResponse = other.EndSkillResponse.Clone();
			break;
		case MessageOneofCase.PartUpdateResponse:
			PartUpdateResponse = other.PartUpdateResponse.Clone();
			break;
		case MessageOneofCase.MaterialResponse:
			MaterialResponse = other.MaterialResponse.Clone();
			break;
		case MessageOneofCase.GameplayCueResponse:
			GameplayCueResponse = other.GameplayCueResponse.Clone();
			break;
		case MessageOneofCase.EntityIsVisibleResponse:
			EntityIsVisibleResponse = other.EntityIsVisibleResponse.Clone();
			break;
		case MessageOneofCase.SwitchCharacterStateResponse:
			SwitchCharacterStateResponse = other.SwitchCharacterStateResponse.Clone();
			break;
		case MessageOneofCase.LogicStateInitResponse:
			LogicStateInitResponse = other.LogicStateInitResponse.Clone();
			break;
		case MessageOneofCase.SwitchLogicStateResponse:
			SwitchLogicStateResponse = other.SwitchLogicStateResponse.Clone();
			break;
		case MessageOneofCase.AnimationStateChangedResponse:
			AnimationStateChangedResponse = other.AnimationStateChangedResponse.Clone();
			break;
		case MessageOneofCase.AnimationStateInitResponse:
			AnimationStateInitResponse = other.AnimationStateInitResponse.Clone();
			break;
		case MessageOneofCase.ModifyBulletParamsResponse:
			ModifyBulletParamsResponse = other.ModifyBulletParamsResponse.Clone();
			break;
		case MessageOneofCase.DrownResponse:
			DrownResponse = other.DrownResponse.Clone();
			break;
		case MessageOneofCase.OrderApplyBuffResponse:
			OrderApplyBuffResponse = other.OrderApplyBuffResponse.Clone();
			break;
		case MessageOneofCase.OrderRemoveBuffResponse:
			OrderRemoveBuffResponse = other.OrderRemoveBuffResponse.Clone();
			break;
		case MessageOneofCase.ActivateBuffResponse:
			ActivateBuffResponse = other.ActivateBuffResponse.Clone();
			break;
		case MessageOneofCase.OrderRemoveBuffByTagsResponse:
			OrderRemoveBuffByTagsResponse = other.OrderRemoveBuffByTagsResponse.Clone();
			break;
		case MessageOneofCase.AiInformationResponse:
			AiInformationResponse = other.AiInformationResponse.Clone();
			break;
		case MessageOneofCase.ToughCalcExtraRatioChangeResponse:
			ToughCalcExtraRatioChangeResponse = other.ToughCalcExtraRatioChangeResponse.Clone();
			break;
		case MessageOneofCase.BattleStateChangeResponse:
			BattleStateChangeResponse = other.BattleStateChangeResponse.Clone();
			break;
		case MessageOneofCase.AnimationGameplayTagResponse:
			AnimationGameplayTagResponse = other.AnimationGameplayTagResponse.Clone();
			break;
		case MessageOneofCase.BoneVisibleChangeResponse:
			BoneVisibleChangeResponse = other.BoneVisibleChangeResponse.Clone();
			break;
		case MessageOneofCase.AiBlackboardsResponse:
			AiBlackboardsResponse = other.AiBlackboardsResponse.Clone();
			break;
		case MessageOneofCase.AiBlackboardCdResponse:
			AiBlackboardCdResponse = other.AiBlackboardCdResponse.Clone();
			break;
		case MessageOneofCase.AiHateResponse:
			AiHateResponse = other.AiHateResponse.Clone();
			break;
		case MessageOneofCase.MonsterBoomResponse:
			MonsterBoomResponse = other.MonsterBoomResponse.Clone();
			break;
		case MessageOneofCase.CaughtResponse:
			CaughtResponse = other.CaughtResponse.Clone();
			break;
		case MessageOneofCase.EntityStaticHookMoveResponse:
			EntityStaticHookMoveResponse = other.EntityStaticHookMoveResponse.Clone();
			break;
		case MessageOneofCase.ChangeStateResponse:
			ChangeStateResponse = other.ChangeStateResponse.Clone();
			break;
		case MessageOneofCase.ChangeStateConfirmResponse:
			ChangeStateConfirmResponse = other.ChangeStateConfirmResponse.Clone();
			break;
		case MessageOneofCase.FsmConditionPassResponse:
			FsmConditionPassResponse = other.FsmConditionPassResponse.Clone();
			break;
		case MessageOneofCase.BuffStackCountResponse:
			BuffStackCountResponse = other.BuffStackCountResponse.Clone();
			break;
		case MessageOneofCase.ANStartResponse:
			ANStartResponse = other.ANStartResponse.Clone();
			break;
		case MessageOneofCase.UseSkillFailResponse:
			UseSkillFailResponse = other.UseSkillFailResponse.Clone();
			break;
		case MessageOneofCase.EnterViewDirectionResponse:
			EnterViewDirectionResponse = other.EnterViewDirectionResponse.Clone();
			break;
		case MessageOneofCase.ExitViewDirectionResponse:
			ExitViewDirectionResponse = other.ExitViewDirectionResponse.Clone();
			break;
		case MessageOneofCase.PassiveSkillAddResponse:
			PassiveSkillAddResponse = other.PassiveSkillAddResponse.Clone();
			break;
		case MessageOneofCase.InterruptSkillInDelayResponse:
			InterruptSkillInDelayResponse = other.InterruptSkillInDelayResponse.Clone();
			break;
		case MessageOneofCase.TriggerExitSkillResponse:
			TriggerExitSkillResponse = other.TriggerExitSkillResponse.Clone();
			break;
		case MessageOneofCase.ActorVisibleResponse:
			ActorVisibleResponse = other.ActorVisibleResponse.Clone();
			break;
		case MessageOneofCase.BuffEffectResponse:
			BuffEffectResponse = other.BuffEffectResponse.Clone();
			break;
		case MessageOneofCase.FragileChangeResponse:
			FragileChangeResponse = other.FragileChangeResponse.Clone();
			break;
		case MessageOneofCase.RTimeStopResponse:
			RTimeStopResponse = other.RTimeStopResponse.Clone();
			break;
		case MessageOneofCase.DrownEndTeleportResponse:
			DrownEndTeleportResponse = other.DrownEndTeleportResponse.Clone();
			break;
		case MessageOneofCase.MonsterDrownResponse:
			MonsterDrownResponse = other.MonsterDrownResponse.Clone();
			break;
		case MessageOneofCase.PassiveSkillRemoveResponse:
			PassiveSkillRemoveResponse = other.PassiveSkillRemoveResponse.Clone();
			break;
		case MessageOneofCase.RTimeStopInstResponse:
			RTimeStopInstResponse = other.RTimeStopInstResponse.Clone();
			break;
		case MessageOneofCase.FsmStateBehaviorResponse:
			FsmStateBehaviorResponse = other.FsmStateBehaviorResponse.Clone();
			break;
		case MessageOneofCase.FsmPlayMontageResponse:
			FsmPlayMontageResponse = other.FsmPlayMontageResponse.Clone();
			break;
		case MessageOneofCase.RTimeStopAnimResponse:
			RTimeStopAnimResponse = other.RTimeStopAnimResponse.Clone();
			break;
		case MessageOneofCase.SwitchRoleResponse:
			SwitchRoleResponse = other.SwitchRoleResponse.Clone();
			break;
		case MessageOneofCase.GameplayTagResponse:
			GameplayTagResponse = other.GameplayTagResponse.Clone();
			break;
		case MessageOneofCase.ExecuteQteResponse:
			ExecuteQteResponse = other.ExecuteQteResponse.Clone();
			break;
		case MessageOneofCase.CombineEntitiesResponse:
			CombineEntitiesResponse = other.CombineEntitiesResponse.Clone();
			break;
		case MessageOneofCase.DissolveCombineRelationResponse:
			DissolveCombineRelationResponse = other.DissolveCombineRelationResponse.Clone();
			break;
		case MessageOneofCase.ClientCurrentRoleReportResponse:
			ClientCurrentRoleReportResponse = other.ClientCurrentRoleReportResponse.Clone();
			break;
		case MessageOneofCase.GaSwitchCommonEnemyProCampResponse:
			GaSwitchCommonEnemyProCampResponse = other.GaSwitchCommonEnemyProCampResponse.Clone();
			break;
		case MessageOneofCase.ChangeSummonEntityStateResponse:
			ChangeSummonEntityStateResponse = other.ChangeSummonEntityStateResponse.Clone();
			break;
		case MessageOneofCase.RoleTrialSceneRollbackResponse:
			RoleTrialSceneRollbackResponse = other.RoleTrialSceneRollbackResponse.Clone();
			break;
		case MessageOneofCase.CombatDataMaxResponse:
			CombatDataMaxResponse = other.CombatDataMaxResponse.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatResponseData Clone()
	{
		return new CombatResponseData(this);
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
		return Equals(other as CombatResponseData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatResponseData other)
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
		if (!object.Equals(CreateBulletResponse, other.CreateBulletResponse))
		{
			return false;
		}
		if (!object.Equals(DestroyBulletResponse, other.DestroyBulletResponse))
		{
			return false;
		}
		if (!object.Equals(DamageExecuteResponse, other.DamageExecuteResponse))
		{
			return false;
		}
		if (!object.Equals(ApplyGameplayEffectResponse, other.ApplyGameplayEffectResponse))
		{
			return false;
		}
		if (!object.Equals(RemoveGameplayEffectResponse, other.RemoveGameplayEffectResponse))
		{
			return false;
		}
		if (!object.Equals(HitResponse, other.HitResponse))
		{
			return false;
		}
		if (!object.Equals(HitEndResponse, other.HitEndResponse))
		{
			return false;
		}
		if (!object.Equals(SkillResponse, other.SkillResponse))
		{
			return false;
		}
		if (!object.Equals(UseSkillResponse, other.UseSkillResponse))
		{
			return false;
		}
		if (!object.Equals(EndSkillResponse, other.EndSkillResponse))
		{
			return false;
		}
		if (!object.Equals(PartUpdateResponse, other.PartUpdateResponse))
		{
			return false;
		}
		if (!object.Equals(MaterialResponse, other.MaterialResponse))
		{
			return false;
		}
		if (!object.Equals(GameplayCueResponse, other.GameplayCueResponse))
		{
			return false;
		}
		if (!object.Equals(EntityIsVisibleResponse, other.EntityIsVisibleResponse))
		{
			return false;
		}
		if (!object.Equals(SwitchCharacterStateResponse, other.SwitchCharacterStateResponse))
		{
			return false;
		}
		if (!object.Equals(LogicStateInitResponse, other.LogicStateInitResponse))
		{
			return false;
		}
		if (!object.Equals(SwitchLogicStateResponse, other.SwitchLogicStateResponse))
		{
			return false;
		}
		if (!object.Equals(AnimationStateChangedResponse, other.AnimationStateChangedResponse))
		{
			return false;
		}
		if (!object.Equals(AnimationStateInitResponse, other.AnimationStateInitResponse))
		{
			return false;
		}
		if (!object.Equals(ModifyBulletParamsResponse, other.ModifyBulletParamsResponse))
		{
			return false;
		}
		if (!object.Equals(DrownResponse, other.DrownResponse))
		{
			return false;
		}
		if (!object.Equals(OrderApplyBuffResponse, other.OrderApplyBuffResponse))
		{
			return false;
		}
		if (!object.Equals(OrderRemoveBuffResponse, other.OrderRemoveBuffResponse))
		{
			return false;
		}
		if (!object.Equals(ActivateBuffResponse, other.ActivateBuffResponse))
		{
			return false;
		}
		if (!object.Equals(OrderRemoveBuffByTagsResponse, other.OrderRemoveBuffByTagsResponse))
		{
			return false;
		}
		if (!object.Equals(AiInformationResponse, other.AiInformationResponse))
		{
			return false;
		}
		if (!object.Equals(ToughCalcExtraRatioChangeResponse, other.ToughCalcExtraRatioChangeResponse))
		{
			return false;
		}
		if (!object.Equals(BattleStateChangeResponse, other.BattleStateChangeResponse))
		{
			return false;
		}
		if (!object.Equals(AnimationGameplayTagResponse, other.AnimationGameplayTagResponse))
		{
			return false;
		}
		if (!object.Equals(BoneVisibleChangeResponse, other.BoneVisibleChangeResponse))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardsResponse, other.AiBlackboardsResponse))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardCdResponse, other.AiBlackboardCdResponse))
		{
			return false;
		}
		if (!object.Equals(AiHateResponse, other.AiHateResponse))
		{
			return false;
		}
		if (!object.Equals(MonsterBoomResponse, other.MonsterBoomResponse))
		{
			return false;
		}
		if (!object.Equals(CaughtResponse, other.CaughtResponse))
		{
			return false;
		}
		if (!object.Equals(EntityStaticHookMoveResponse, other.EntityStaticHookMoveResponse))
		{
			return false;
		}
		if (!object.Equals(ChangeStateResponse, other.ChangeStateResponse))
		{
			return false;
		}
		if (!object.Equals(ChangeStateConfirmResponse, other.ChangeStateConfirmResponse))
		{
			return false;
		}
		if (!object.Equals(FsmConditionPassResponse, other.FsmConditionPassResponse))
		{
			return false;
		}
		if (!object.Equals(BuffStackCountResponse, other.BuffStackCountResponse))
		{
			return false;
		}
		if (!object.Equals(ANStartResponse, other.ANStartResponse))
		{
			return false;
		}
		if (!object.Equals(UseSkillFailResponse, other.UseSkillFailResponse))
		{
			return false;
		}
		if (!object.Equals(EnterViewDirectionResponse, other.EnterViewDirectionResponse))
		{
			return false;
		}
		if (!object.Equals(ExitViewDirectionResponse, other.ExitViewDirectionResponse))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillAddResponse, other.PassiveSkillAddResponse))
		{
			return false;
		}
		if (!object.Equals(InterruptSkillInDelayResponse, other.InterruptSkillInDelayResponse))
		{
			return false;
		}
		if (!object.Equals(TriggerExitSkillResponse, other.TriggerExitSkillResponse))
		{
			return false;
		}
		if (!object.Equals(ActorVisibleResponse, other.ActorVisibleResponse))
		{
			return false;
		}
		if (!object.Equals(BuffEffectResponse, other.BuffEffectResponse))
		{
			return false;
		}
		if (!object.Equals(FragileChangeResponse, other.FragileChangeResponse))
		{
			return false;
		}
		if (!object.Equals(RTimeStopResponse, other.RTimeStopResponse))
		{
			return false;
		}
		if (!object.Equals(DrownEndTeleportResponse, other.DrownEndTeleportResponse))
		{
			return false;
		}
		if (!object.Equals(MonsterDrownResponse, other.MonsterDrownResponse))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillRemoveResponse, other.PassiveSkillRemoveResponse))
		{
			return false;
		}
		if (!object.Equals(RTimeStopInstResponse, other.RTimeStopInstResponse))
		{
			return false;
		}
		if (!object.Equals(FsmStateBehaviorResponse, other.FsmStateBehaviorResponse))
		{
			return false;
		}
		if (!object.Equals(FsmPlayMontageResponse, other.FsmPlayMontageResponse))
		{
			return false;
		}
		if (!object.Equals(RTimeStopAnimResponse, other.RTimeStopAnimResponse))
		{
			return false;
		}
		if (!object.Equals(SwitchRoleResponse, other.SwitchRoleResponse))
		{
			return false;
		}
		if (!object.Equals(GameplayTagResponse, other.GameplayTagResponse))
		{
			return false;
		}
		if (!object.Equals(ExecuteQteResponse, other.ExecuteQteResponse))
		{
			return false;
		}
		if (!object.Equals(CombineEntitiesResponse, other.CombineEntitiesResponse))
		{
			return false;
		}
		if (!object.Equals(DissolveCombineRelationResponse, other.DissolveCombineRelationResponse))
		{
			return false;
		}
		if (!object.Equals(ClientCurrentRoleReportResponse, other.ClientCurrentRoleReportResponse))
		{
			return false;
		}
		if (!object.Equals(GaSwitchCommonEnemyProCampResponse, other.GaSwitchCommonEnemyProCampResponse))
		{
			return false;
		}
		if (!object.Equals(ChangeSummonEntityStateResponse, other.ChangeSummonEntityStateResponse))
		{
			return false;
		}
		if (!object.Equals(RoleTrialSceneRollbackResponse, other.RoleTrialSceneRollbackResponse))
		{
			return false;
		}
		if (!object.Equals(CombatDataMaxResponse, other.CombatDataMaxResponse))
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
		if (messageCase_ == MessageOneofCase.CreateBulletResponse)
		{
			num ^= CreateBulletResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletResponse)
		{
			num ^= DestroyBulletResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteResponse)
		{
			num ^= DamageExecuteResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectResponse)
		{
			num ^= ApplyGameplayEffectResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectResponse)
		{
			num ^= RemoveGameplayEffectResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.HitResponse)
		{
			num ^= HitResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.HitEndResponse)
		{
			num ^= HitEndResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SkillResponse)
		{
			num ^= SkillResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.UseSkillResponse)
		{
			num ^= UseSkillResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EndSkillResponse)
		{
			num ^= EndSkillResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PartUpdateResponse)
		{
			num ^= PartUpdateResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MaterialResponse)
		{
			num ^= MaterialResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayCueResponse)
		{
			num ^= GameplayCueResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleResponse)
		{
			num ^= EntityIsVisibleResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateResponse)
		{
			num ^= SwitchCharacterStateResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitResponse)
		{
			num ^= LogicStateInitResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateResponse)
		{
			num ^= SwitchLogicStateResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedResponse)
		{
			num ^= AnimationStateChangedResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitResponse)
		{
			num ^= AnimationStateInitResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsResponse)
		{
			num ^= ModifyBulletParamsResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownResponse)
		{
			num ^= DrownResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffResponse)
		{
			num ^= OrderApplyBuffResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffResponse)
		{
			num ^= OrderRemoveBuffResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffResponse)
		{
			num ^= ActivateBuffResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsResponse)
		{
			num ^= OrderRemoveBuffByTagsResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiInformationResponse)
		{
			num ^= AiInformationResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeResponse)
		{
			num ^= ToughCalcExtraRatioChangeResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeResponse)
		{
			num ^= BattleStateChangeResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagResponse)
		{
			num ^= AnimationGameplayTagResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeResponse)
		{
			num ^= BoneVisibleChangeResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsResponse)
		{
			num ^= AiBlackboardsResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdResponse)
		{
			num ^= AiBlackboardCdResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiHateResponse)
		{
			num ^= AiHateResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomResponse)
		{
			num ^= MonsterBoomResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CaughtResponse)
		{
			num ^= CaughtResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveResponse)
		{
			num ^= EntityStaticHookMoveResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateResponse)
		{
			num ^= ChangeStateResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmResponse)
		{
			num ^= ChangeStateConfirmResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassResponse)
		{
			num ^= FsmConditionPassResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountResponse)
		{
			num ^= BuffStackCountResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ANStartResponse)
		{
			num ^= ANStartResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailResponse)
		{
			num ^= UseSkillFailResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionResponse)
		{
			num ^= EnterViewDirectionResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionResponse)
		{
			num ^= ExitViewDirectionResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddResponse)
		{
			num ^= PassiveSkillAddResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayResponse)
		{
			num ^= InterruptSkillInDelayResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillResponse)
		{
			num ^= TriggerExitSkillResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleResponse)
		{
			num ^= ActorVisibleResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffEffectResponse)
		{
			num ^= BuffEffectResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FragileChangeResponse)
		{
			num ^= FragileChangeResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopResponse)
		{
			num ^= RTimeStopResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportResponse)
		{
			num ^= DrownEndTeleportResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownResponse)
		{
			num ^= MonsterDrownResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveResponse)
		{
			num ^= PassiveSkillRemoveResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstResponse)
		{
			num ^= RTimeStopInstResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmStateBehaviorResponse)
		{
			num ^= FsmStateBehaviorResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontageResponse)
		{
			num ^= FsmPlayMontageResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimResponse)
		{
			num ^= RTimeStopAnimResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchRoleResponse)
		{
			num ^= SwitchRoleResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayTagResponse)
		{
			num ^= GameplayTagResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteResponse)
		{
			num ^= ExecuteQteResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombineEntitiesResponse)
		{
			num ^= CombineEntitiesResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DissolveCombineRelationResponse)
		{
			num ^= DissolveCombineRelationResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportResponse)
		{
			num ^= ClientCurrentRoleReportResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampResponse)
		{
			num ^= GaSwitchCommonEnemyProCampResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateResponse)
		{
			num ^= ChangeSummonEntityStateResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackResponse)
		{
			num ^= RoleTrialSceneRollbackResponse.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombatDataMaxResponse)
		{
			num ^= CombatDataMaxResponse.GetHashCode();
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
		if (messageCase_ == MessageOneofCase.CreateBulletResponse)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CreateBulletResponse);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletResponse)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)DestroyBulletResponse);
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteResponse)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DamageExecuteResponse);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectResponse)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ApplyGameplayEffectResponse);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectResponse)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)RemoveGameplayEffectResponse);
		}
		if (messageCase_ == MessageOneofCase.HitResponse)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)HitResponse);
		}
		if (messageCase_ == MessageOneofCase.HitEndResponse)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)HitEndResponse);
		}
		if (messageCase_ == MessageOneofCase.SkillResponse)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)SkillResponse);
		}
		if (messageCase_ == MessageOneofCase.UseSkillResponse)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)UseSkillResponse);
		}
		if (messageCase_ == MessageOneofCase.EndSkillResponse)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)EndSkillResponse);
		}
		if (messageCase_ == MessageOneofCase.PartUpdateResponse)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PartUpdateResponse);
		}
		if (messageCase_ == MessageOneofCase.MaterialResponse)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)MaterialResponse);
		}
		if (messageCase_ == MessageOneofCase.GameplayCueResponse)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)GameplayCueResponse);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleResponse)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)EntityIsVisibleResponse);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateResponse)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchCharacterStateResponse);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitResponse)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)LogicStateInitResponse);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateResponse)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchLogicStateResponse);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedResponse)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateChangedResponse);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitResponse)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateInitResponse);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsResponse)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)ModifyBulletParamsResponse);
		}
		if (messageCase_ == MessageOneofCase.DrownResponse)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)DrownResponse);
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffResponse)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)OrderApplyBuffResponse);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffResponse)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)OrderRemoveBuffResponse);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffResponse)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)ActivateBuffResponse);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsResponse)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)OrderRemoveBuffByTagsResponse);
		}
		if (messageCase_ == MessageOneofCase.AiInformationResponse)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)AiInformationResponse);
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeResponse)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)ToughCalcExtraRatioChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeResponse)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)BattleStateChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagResponse)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationGameplayTagResponse);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeResponse)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)BoneVisibleChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsResponse)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)AiBlackboardsResponse);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdResponse)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)AiBlackboardCdResponse);
		}
		if (messageCase_ == MessageOneofCase.AiHateResponse)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)AiHateResponse);
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomResponse)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)MonsterBoomResponse);
		}
		if (messageCase_ == MessageOneofCase.CaughtResponse)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)CaughtResponse);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveResponse)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)EntityStaticHookMoveResponse);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateResponse)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateResponse);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmResponse)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateConfirmResponse);
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassResponse)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)FsmConditionPassResponse);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountResponse)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteMessage((IMessage)(object)BuffStackCountResponse);
		}
		if (messageCase_ == MessageOneofCase.ANStartResponse)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)ANStartResponse);
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailResponse)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)UseSkillFailResponse);
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionResponse)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)EnterViewDirectionResponse);
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionResponse)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)ExitViewDirectionResponse);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddResponse)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)PassiveSkillAddResponse);
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayResponse)
		{
			output.WriteRawTag((byte)138, (byte)3);
			output.WriteMessage((IMessage)(object)InterruptSkillInDelayResponse);
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillResponse)
		{
			output.WriteRawTag((byte)146, (byte)3);
			output.WriteMessage((IMessage)(object)TriggerExitSkillResponse);
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleResponse)
		{
			output.WriteRawTag((byte)186, (byte)3);
			output.WriteMessage((IMessage)(object)ActorVisibleResponse);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectResponse)
		{
			output.WriteRawTag((byte)194, (byte)3);
			output.WriteMessage((IMessage)(object)BuffEffectResponse);
		}
		if (messageCase_ == MessageOneofCase.FragileChangeResponse)
		{
			output.WriteRawTag((byte)202, (byte)3);
			output.WriteMessage((IMessage)(object)FragileChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopResponse)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)RTimeStopResponse);
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportResponse)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)DrownEndTeleportResponse);
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownResponse)
		{
			output.WriteRawTag((byte)226, (byte)3);
			output.WriteMessage((IMessage)(object)MonsterDrownResponse);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveResponse)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)PassiveSkillRemoveResponse);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstResponse)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)RTimeStopInstResponse);
		}
		if (messageCase_ == MessageOneofCase.FsmStateBehaviorResponse)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)FsmStateBehaviorResponse);
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontageResponse)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)FsmPlayMontageResponse);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimResponse)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)RTimeStopAnimResponse);
		}
		if (messageCase_ == MessageOneofCase.SwitchRoleResponse)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)SwitchRoleResponse);
		}
		if (messageCase_ == MessageOneofCase.GameplayTagResponse)
		{
			output.WriteRawTag((byte)154, (byte)4);
			output.WriteMessage((IMessage)(object)GameplayTagResponse);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteResponse)
		{
			output.WriteRawTag((byte)162, (byte)4);
			output.WriteMessage((IMessage)(object)ExecuteQteResponse);
		}
		if (messageCase_ == MessageOneofCase.CombineEntitiesResponse)
		{
			output.WriteRawTag((byte)170, (byte)4);
			output.WriteMessage((IMessage)(object)CombineEntitiesResponse);
		}
		if (messageCase_ == MessageOneofCase.DissolveCombineRelationResponse)
		{
			output.WriteRawTag((byte)178, (byte)4);
			output.WriteMessage((IMessage)(object)DissolveCombineRelationResponse);
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportResponse)
		{
			output.WriteRawTag((byte)186, (byte)4);
			output.WriteMessage((IMessage)(object)ClientCurrentRoleReportResponse);
		}
		if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampResponse)
		{
			output.WriteRawTag((byte)194, (byte)4);
			output.WriteMessage((IMessage)(object)GaSwitchCommonEnemyProCampResponse);
		}
		if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateResponse)
		{
			output.WriteRawTag((byte)202, (byte)4);
			output.WriteMessage((IMessage)(object)ChangeSummonEntityStateResponse);
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackResponse)
		{
			output.WriteRawTag((byte)210, (byte)4);
			output.WriteMessage((IMessage)(object)RoleTrialSceneRollbackResponse);
		}
		if (messageCase_ == MessageOneofCase.CombatDataMaxResponse)
		{
			output.WriteRawTag((byte)162, (byte)6);
			output.WriteMessage((IMessage)(object)CombatDataMaxResponse);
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
		if (messageCase_ == MessageOneofCase.CreateBulletResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CreateBulletResponse);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DestroyBulletResponse);
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageExecuteResponse);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyGameplayEffectResponse);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveGameplayEffectResponse);
		}
		if (messageCase_ == MessageOneofCase.HitResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitResponse);
		}
		if (messageCase_ == MessageOneofCase.HitEndResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitEndResponse);
		}
		if (messageCase_ == MessageOneofCase.SkillResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillResponse);
		}
		if (messageCase_ == MessageOneofCase.UseSkillResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillResponse);
		}
		if (messageCase_ == MessageOneofCase.EndSkillResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndSkillResponse);
		}
		if (messageCase_ == MessageOneofCase.PartUpdateResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartUpdateResponse);
		}
		if (messageCase_ == MessageOneofCase.MaterialResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MaterialResponse);
		}
		if (messageCase_ == MessageOneofCase.GameplayCueResponse)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayCueResponse);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityIsVisibleResponse);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchCharacterStateResponse);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LogicStateInitResponse);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchLogicStateResponse);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateChangedResponse);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateInitResponse);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ModifyBulletParamsResponse);
		}
		if (messageCase_ == MessageOneofCase.DrownResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownResponse);
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderApplyBuffResponse);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderRemoveBuffResponse);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivateBuffResponse);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderRemoveBuffByTagsResponse);
		}
		if (messageCase_ == MessageOneofCase.AiInformationResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiInformationResponse);
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ToughCalcExtraRatioChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleStateChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationGameplayTagResponse);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoneVisibleChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardsResponse);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardCdResponse);
		}
		if (messageCase_ == MessageOneofCase.AiHateResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiHateResponse);
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterBoomResponse);
		}
		if (messageCase_ == MessageOneofCase.CaughtResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CaughtResponse);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityStaticHookMoveResponse);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateResponse);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateConfirmResponse);
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmConditionPassResponse);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffStackCountResponse);
		}
		if (messageCase_ == MessageOneofCase.ANStartResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ANStartResponse);
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillFailResponse);
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EnterViewDirectionResponse);
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExitViewDirectionResponse);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillAddResponse);
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InterruptSkillInDelayResponse);
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TriggerExitSkillResponse);
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActorVisibleResponse);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffEffectResponse);
		}
		if (messageCase_ == MessageOneofCase.FragileChangeResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FragileChangeResponse);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopResponse);
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownEndTeleportResponse);
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterDrownResponse);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillRemoveResponse);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopInstResponse);
		}
		if (messageCase_ == MessageOneofCase.FsmStateBehaviorResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmStateBehaviorResponse);
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontageResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmPlayMontageResponse);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopAnimResponse);
		}
		if (messageCase_ == MessageOneofCase.SwitchRoleResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchRoleResponse);
		}
		if (messageCase_ == MessageOneofCase.GameplayTagResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayTagResponse);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExecuteQteResponse);
		}
		if (messageCase_ == MessageOneofCase.CombineEntitiesResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombineEntitiesResponse);
		}
		if (messageCase_ == MessageOneofCase.DissolveCombineRelationResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DissolveCombineRelationResponse);
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientCurrentRoleReportResponse);
		}
		if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GaSwitchCommonEnemyProCampResponse);
		}
		if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeSummonEntityStateResponse);
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTrialSceneRollbackResponse);
		}
		if (messageCase_ == MessageOneofCase.CombatDataMaxResponse)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatDataMaxResponse);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatResponseData other)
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
		case MessageOneofCase.CreateBulletResponse:
			if (CreateBulletResponse == null)
			{
				CreateBulletResponse = new CreateBulletResponse();
			}
			CreateBulletResponse.MergeFrom(other.CreateBulletResponse);
			break;
		case MessageOneofCase.DestroyBulletResponse:
			if (DestroyBulletResponse == null)
			{
				DestroyBulletResponse = new DestroyBulletResponse();
			}
			DestroyBulletResponse.MergeFrom(other.DestroyBulletResponse);
			break;
		case MessageOneofCase.DamageExecuteResponse:
			if (DamageExecuteResponse == null)
			{
				DamageExecuteResponse = new DamageExecuteResponse();
			}
			DamageExecuteResponse.MergeFrom(other.DamageExecuteResponse);
			break;
		case MessageOneofCase.ApplyGameplayEffectResponse:
			if (ApplyGameplayEffectResponse == null)
			{
				ApplyGameplayEffectResponse = new ApplyGameplayEffectResponse();
			}
			ApplyGameplayEffectResponse.MergeFrom(other.ApplyGameplayEffectResponse);
			break;
		case MessageOneofCase.RemoveGameplayEffectResponse:
			if (RemoveGameplayEffectResponse == null)
			{
				RemoveGameplayEffectResponse = new RemoveGameplayEffectResponse();
			}
			RemoveGameplayEffectResponse.MergeFrom(other.RemoveGameplayEffectResponse);
			break;
		case MessageOneofCase.HitResponse:
			if (HitResponse == null)
			{
				HitResponse = new HitResponse();
			}
			HitResponse.MergeFrom(other.HitResponse);
			break;
		case MessageOneofCase.HitEndResponse:
			if (HitEndResponse == null)
			{
				HitEndResponse = new HitEndResponse();
			}
			HitEndResponse.MergeFrom(other.HitEndResponse);
			break;
		case MessageOneofCase.SkillResponse:
			if (SkillResponse == null)
			{
				SkillResponse = new SkillResponse();
			}
			SkillResponse.MergeFrom(other.SkillResponse);
			break;
		case MessageOneofCase.UseSkillResponse:
			if (UseSkillResponse == null)
			{
				UseSkillResponse = new UseSkillResponse();
			}
			UseSkillResponse.MergeFrom(other.UseSkillResponse);
			break;
		case MessageOneofCase.EndSkillResponse:
			if (EndSkillResponse == null)
			{
				EndSkillResponse = new EndSkillResponse();
			}
			EndSkillResponse.MergeFrom(other.EndSkillResponse);
			break;
		case MessageOneofCase.PartUpdateResponse:
			if (PartUpdateResponse == null)
			{
				PartUpdateResponse = new PartUpdateResponse();
			}
			PartUpdateResponse.MergeFrom(other.PartUpdateResponse);
			break;
		case MessageOneofCase.MaterialResponse:
			if (MaterialResponse == null)
			{
				MaterialResponse = new MaterialResponse();
			}
			MaterialResponse.MergeFrom(other.MaterialResponse);
			break;
		case MessageOneofCase.GameplayCueResponse:
			if (GameplayCueResponse == null)
			{
				GameplayCueResponse = new GameplayCueResponse();
			}
			GameplayCueResponse.MergeFrom(other.GameplayCueResponse);
			break;
		case MessageOneofCase.EntityIsVisibleResponse:
			if (EntityIsVisibleResponse == null)
			{
				EntityIsVisibleResponse = new EntityIsVisibleResponse();
			}
			EntityIsVisibleResponse.MergeFrom(other.EntityIsVisibleResponse);
			break;
		case MessageOneofCase.SwitchCharacterStateResponse:
			if (SwitchCharacterStateResponse == null)
			{
				SwitchCharacterStateResponse = new SwitchCharacterStateResponse();
			}
			SwitchCharacterStateResponse.MergeFrom(other.SwitchCharacterStateResponse);
			break;
		case MessageOneofCase.LogicStateInitResponse:
			if (LogicStateInitResponse == null)
			{
				LogicStateInitResponse = new LogicStateInitResponse();
			}
			LogicStateInitResponse.MergeFrom(other.LogicStateInitResponse);
			break;
		case MessageOneofCase.SwitchLogicStateResponse:
			if (SwitchLogicStateResponse == null)
			{
				SwitchLogicStateResponse = new SwitchLogicStateResponse();
			}
			SwitchLogicStateResponse.MergeFrom(other.SwitchLogicStateResponse);
			break;
		case MessageOneofCase.AnimationStateChangedResponse:
			if (AnimationStateChangedResponse == null)
			{
				AnimationStateChangedResponse = new AnimationStateChangedResponse();
			}
			AnimationStateChangedResponse.MergeFrom(other.AnimationStateChangedResponse);
			break;
		case MessageOneofCase.AnimationStateInitResponse:
			if (AnimationStateInitResponse == null)
			{
				AnimationStateInitResponse = new AnimationStateInitResponse();
			}
			AnimationStateInitResponse.MergeFrom(other.AnimationStateInitResponse);
			break;
		case MessageOneofCase.ModifyBulletParamsResponse:
			if (ModifyBulletParamsResponse == null)
			{
				ModifyBulletParamsResponse = new ModifyBulletParamsResponse();
			}
			ModifyBulletParamsResponse.MergeFrom(other.ModifyBulletParamsResponse);
			break;
		case MessageOneofCase.DrownResponse:
			if (DrownResponse == null)
			{
				DrownResponse = new DrownResponse();
			}
			DrownResponse.MergeFrom(other.DrownResponse);
			break;
		case MessageOneofCase.OrderApplyBuffResponse:
			if (OrderApplyBuffResponse == null)
			{
				OrderApplyBuffResponse = new OrderApplyBuffResponse();
			}
			OrderApplyBuffResponse.MergeFrom(other.OrderApplyBuffResponse);
			break;
		case MessageOneofCase.OrderRemoveBuffResponse:
			if (OrderRemoveBuffResponse == null)
			{
				OrderRemoveBuffResponse = new OrderRemoveBuffResponse();
			}
			OrderRemoveBuffResponse.MergeFrom(other.OrderRemoveBuffResponse);
			break;
		case MessageOneofCase.ActivateBuffResponse:
			if (ActivateBuffResponse == null)
			{
				ActivateBuffResponse = new ActivateBuffResponse();
			}
			ActivateBuffResponse.MergeFrom(other.ActivateBuffResponse);
			break;
		case MessageOneofCase.OrderRemoveBuffByTagsResponse:
			if (OrderRemoveBuffByTagsResponse == null)
			{
				OrderRemoveBuffByTagsResponse = new OrderRemoveBuffByTagsResponse();
			}
			OrderRemoveBuffByTagsResponse.MergeFrom(other.OrderRemoveBuffByTagsResponse);
			break;
		case MessageOneofCase.AiInformationResponse:
			if (AiInformationResponse == null)
			{
				AiInformationResponse = new AiInformationResponse();
			}
			AiInformationResponse.MergeFrom(other.AiInformationResponse);
			break;
		case MessageOneofCase.ToughCalcExtraRatioChangeResponse:
			if (ToughCalcExtraRatioChangeResponse == null)
			{
				ToughCalcExtraRatioChangeResponse = new ToughCalcExtraRatioChangeResponse();
			}
			ToughCalcExtraRatioChangeResponse.MergeFrom(other.ToughCalcExtraRatioChangeResponse);
			break;
		case MessageOneofCase.BattleStateChangeResponse:
			if (BattleStateChangeResponse == null)
			{
				BattleStateChangeResponse = new BattleStateChangeResponse();
			}
			BattleStateChangeResponse.MergeFrom(other.BattleStateChangeResponse);
			break;
		case MessageOneofCase.AnimationGameplayTagResponse:
			if (AnimationGameplayTagResponse == null)
			{
				AnimationGameplayTagResponse = new AnimationGameplayTagResponse();
			}
			AnimationGameplayTagResponse.MergeFrom(other.AnimationGameplayTagResponse);
			break;
		case MessageOneofCase.BoneVisibleChangeResponse:
			if (BoneVisibleChangeResponse == null)
			{
				BoneVisibleChangeResponse = new BoneVisibleChangeResponse();
			}
			BoneVisibleChangeResponse.MergeFrom(other.BoneVisibleChangeResponse);
			break;
		case MessageOneofCase.AiBlackboardsResponse:
			if (AiBlackboardsResponse == null)
			{
				AiBlackboardsResponse = new AiBlackboardsResponse();
			}
			AiBlackboardsResponse.MergeFrom(other.AiBlackboardsResponse);
			break;
		case MessageOneofCase.AiBlackboardCdResponse:
			if (AiBlackboardCdResponse == null)
			{
				AiBlackboardCdResponse = new AiBlackboardCdResponse();
			}
			AiBlackboardCdResponse.MergeFrom(other.AiBlackboardCdResponse);
			break;
		case MessageOneofCase.AiHateResponse:
			if (AiHateResponse == null)
			{
				AiHateResponse = new AiHateResponse();
			}
			AiHateResponse.MergeFrom(other.AiHateResponse);
			break;
		case MessageOneofCase.MonsterBoomResponse:
			if (MonsterBoomResponse == null)
			{
				MonsterBoomResponse = new MonsterBoomResponse();
			}
			MonsterBoomResponse.MergeFrom(other.MonsterBoomResponse);
			break;
		case MessageOneofCase.CaughtResponse:
			if (CaughtResponse == null)
			{
				CaughtResponse = new CaughtResponse();
			}
			CaughtResponse.MergeFrom(other.CaughtResponse);
			break;
		case MessageOneofCase.EntityStaticHookMoveResponse:
			if (EntityStaticHookMoveResponse == null)
			{
				EntityStaticHookMoveResponse = new EntityStaticHookMoveResponse();
			}
			EntityStaticHookMoveResponse.MergeFrom(other.EntityStaticHookMoveResponse);
			break;
		case MessageOneofCase.ChangeStateResponse:
			if (ChangeStateResponse == null)
			{
				ChangeStateResponse = new ChangeStateResponse();
			}
			ChangeStateResponse.MergeFrom(other.ChangeStateResponse);
			break;
		case MessageOneofCase.ChangeStateConfirmResponse:
			if (ChangeStateConfirmResponse == null)
			{
				ChangeStateConfirmResponse = new ChangeStateConfirmResponse();
			}
			ChangeStateConfirmResponse.MergeFrom(other.ChangeStateConfirmResponse);
			break;
		case MessageOneofCase.FsmConditionPassResponse:
			if (FsmConditionPassResponse == null)
			{
				FsmConditionPassResponse = new FsmConditionPassResponse();
			}
			FsmConditionPassResponse.MergeFrom(other.FsmConditionPassResponse);
			break;
		case MessageOneofCase.BuffStackCountResponse:
			if (BuffStackCountResponse == null)
			{
				BuffStackCountResponse = new BuffStackCountResponse();
			}
			BuffStackCountResponse.MergeFrom(other.BuffStackCountResponse);
			break;
		case MessageOneofCase.ANStartResponse:
			if (ANStartResponse == null)
			{
				ANStartResponse = new ANStartResponse();
			}
			ANStartResponse.MergeFrom(other.ANStartResponse);
			break;
		case MessageOneofCase.UseSkillFailResponse:
			if (UseSkillFailResponse == null)
			{
				UseSkillFailResponse = new UseSkillFailResponse();
			}
			UseSkillFailResponse.MergeFrom(other.UseSkillFailResponse);
			break;
		case MessageOneofCase.EnterViewDirectionResponse:
			if (EnterViewDirectionResponse == null)
			{
				EnterViewDirectionResponse = new EnterViewDirectionResponse();
			}
			EnterViewDirectionResponse.MergeFrom(other.EnterViewDirectionResponse);
			break;
		case MessageOneofCase.ExitViewDirectionResponse:
			if (ExitViewDirectionResponse == null)
			{
				ExitViewDirectionResponse = new ExitViewDirectionResponse();
			}
			ExitViewDirectionResponse.MergeFrom(other.ExitViewDirectionResponse);
			break;
		case MessageOneofCase.PassiveSkillAddResponse:
			if (PassiveSkillAddResponse == null)
			{
				PassiveSkillAddResponse = new PassiveSkillAddResponse();
			}
			PassiveSkillAddResponse.MergeFrom(other.PassiveSkillAddResponse);
			break;
		case MessageOneofCase.InterruptSkillInDelayResponse:
			if (InterruptSkillInDelayResponse == null)
			{
				InterruptSkillInDelayResponse = new InterruptSkillInDelayResponse();
			}
			InterruptSkillInDelayResponse.MergeFrom(other.InterruptSkillInDelayResponse);
			break;
		case MessageOneofCase.TriggerExitSkillResponse:
			if (TriggerExitSkillResponse == null)
			{
				TriggerExitSkillResponse = new TriggerExitSkillResponse();
			}
			TriggerExitSkillResponse.MergeFrom(other.TriggerExitSkillResponse);
			break;
		case MessageOneofCase.ActorVisibleResponse:
			if (ActorVisibleResponse == null)
			{
				ActorVisibleResponse = new ActorVisibleResponse();
			}
			ActorVisibleResponse.MergeFrom(other.ActorVisibleResponse);
			break;
		case MessageOneofCase.BuffEffectResponse:
			if (BuffEffectResponse == null)
			{
				BuffEffectResponse = new BuffEffectResponse();
			}
			BuffEffectResponse.MergeFrom(other.BuffEffectResponse);
			break;
		case MessageOneofCase.FragileChangeResponse:
			if (FragileChangeResponse == null)
			{
				FragileChangeResponse = new FragileChangeResponse();
			}
			FragileChangeResponse.MergeFrom(other.FragileChangeResponse);
			break;
		case MessageOneofCase.RTimeStopResponse:
			if (RTimeStopResponse == null)
			{
				RTimeStopResponse = new RTimeStopResponse();
			}
			RTimeStopResponse.MergeFrom(other.RTimeStopResponse);
			break;
		case MessageOneofCase.DrownEndTeleportResponse:
			if (DrownEndTeleportResponse == null)
			{
				DrownEndTeleportResponse = new DrownEndTeleportResponse();
			}
			DrownEndTeleportResponse.MergeFrom(other.DrownEndTeleportResponse);
			break;
		case MessageOneofCase.MonsterDrownResponse:
			if (MonsterDrownResponse == null)
			{
				MonsterDrownResponse = new MonsterDrownResponse();
			}
			MonsterDrownResponse.MergeFrom(other.MonsterDrownResponse);
			break;
		case MessageOneofCase.PassiveSkillRemoveResponse:
			if (PassiveSkillRemoveResponse == null)
			{
				PassiveSkillRemoveResponse = new PassiveSkillRemoveResponse();
			}
			PassiveSkillRemoveResponse.MergeFrom(other.PassiveSkillRemoveResponse);
			break;
		case MessageOneofCase.RTimeStopInstResponse:
			if (RTimeStopInstResponse == null)
			{
				RTimeStopInstResponse = new RTimeStopInstResponse();
			}
			RTimeStopInstResponse.MergeFrom(other.RTimeStopInstResponse);
			break;
		case MessageOneofCase.FsmStateBehaviorResponse:
			if (FsmStateBehaviorResponse == null)
			{
				FsmStateBehaviorResponse = new FsmStateBehaviorResponse();
			}
			FsmStateBehaviorResponse.MergeFrom(other.FsmStateBehaviorResponse);
			break;
		case MessageOneofCase.FsmPlayMontageResponse:
			if (FsmPlayMontageResponse == null)
			{
				FsmPlayMontageResponse = new FsmPlayMontageResponse();
			}
			FsmPlayMontageResponse.MergeFrom(other.FsmPlayMontageResponse);
			break;
		case MessageOneofCase.RTimeStopAnimResponse:
			if (RTimeStopAnimResponse == null)
			{
				RTimeStopAnimResponse = new RTimeStopAnimResponse();
			}
			RTimeStopAnimResponse.MergeFrom(other.RTimeStopAnimResponse);
			break;
		case MessageOneofCase.SwitchRoleResponse:
			if (SwitchRoleResponse == null)
			{
				SwitchRoleResponse = new SwitchRoleResponse();
			}
			SwitchRoleResponse.MergeFrom(other.SwitchRoleResponse);
			break;
		case MessageOneofCase.GameplayTagResponse:
			if (GameplayTagResponse == null)
			{
				GameplayTagResponse = new GameplayTagResponse();
			}
			GameplayTagResponse.MergeFrom(other.GameplayTagResponse);
			break;
		case MessageOneofCase.ExecuteQteResponse:
			if (ExecuteQteResponse == null)
			{
				ExecuteQteResponse = new ExecuteQteResponse();
			}
			ExecuteQteResponse.MergeFrom(other.ExecuteQteResponse);
			break;
		case MessageOneofCase.CombineEntitiesResponse:
			if (CombineEntitiesResponse == null)
			{
				CombineEntitiesResponse = new CombineEntitiesResponse();
			}
			CombineEntitiesResponse.MergeFrom(other.CombineEntitiesResponse);
			break;
		case MessageOneofCase.DissolveCombineRelationResponse:
			if (DissolveCombineRelationResponse == null)
			{
				DissolveCombineRelationResponse = new DissolveCombineRelationResponse();
			}
			DissolveCombineRelationResponse.MergeFrom(other.DissolveCombineRelationResponse);
			break;
		case MessageOneofCase.ClientCurrentRoleReportResponse:
			if (ClientCurrentRoleReportResponse == null)
			{
				ClientCurrentRoleReportResponse = new ClientCurrentRoleReportResponse();
			}
			ClientCurrentRoleReportResponse.MergeFrom(other.ClientCurrentRoleReportResponse);
			break;
		case MessageOneofCase.GaSwitchCommonEnemyProCampResponse:
			if (GaSwitchCommonEnemyProCampResponse == null)
			{
				GaSwitchCommonEnemyProCampResponse = new GaSwitchCommonEnemyProCampResponse();
			}
			GaSwitchCommonEnemyProCampResponse.MergeFrom(other.GaSwitchCommonEnemyProCampResponse);
			break;
		case MessageOneofCase.ChangeSummonEntityStateResponse:
			if (ChangeSummonEntityStateResponse == null)
			{
				ChangeSummonEntityStateResponse = new ChangeSummonEntityStateResponse();
			}
			ChangeSummonEntityStateResponse.MergeFrom(other.ChangeSummonEntityStateResponse);
			break;
		case MessageOneofCase.RoleTrialSceneRollbackResponse:
			if (RoleTrialSceneRollbackResponse == null)
			{
				RoleTrialSceneRollbackResponse = new RoleTrialSceneRollbackResponse();
			}
			RoleTrialSceneRollbackResponse.MergeFrom(other.RoleTrialSceneRollbackResponse);
			break;
		case MessageOneofCase.CombatDataMaxResponse:
			if (CombatDataMaxResponse == null)
			{
				CombatDataMaxResponse = new CombatDataMaxResponse();
			}
			CombatDataMaxResponse.MergeFrom(other.CombatDataMaxResponse);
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
				CreateBulletResponse createBulletResponse = new CreateBulletResponse();
				if (messageCase_ == MessageOneofCase.CreateBulletResponse)
				{
					createBulletResponse.MergeFrom(CreateBulletResponse);
				}
				input.ReadMessage((IMessage)(object)createBulletResponse);
				CreateBulletResponse = createBulletResponse;
				break;
			}
			case 34u:
			{
				DestroyBulletResponse destroyBulletResponse = new DestroyBulletResponse();
				if (messageCase_ == MessageOneofCase.DestroyBulletResponse)
				{
					destroyBulletResponse.MergeFrom(DestroyBulletResponse);
				}
				input.ReadMessage((IMessage)(object)destroyBulletResponse);
				DestroyBulletResponse = destroyBulletResponse;
				break;
			}
			case 42u:
			{
				DamageExecuteResponse damageExecuteResponse = new DamageExecuteResponse();
				if (messageCase_ == MessageOneofCase.DamageExecuteResponse)
				{
					damageExecuteResponse.MergeFrom(DamageExecuteResponse);
				}
				input.ReadMessage((IMessage)(object)damageExecuteResponse);
				DamageExecuteResponse = damageExecuteResponse;
				break;
			}
			case 50u:
			{
				ApplyGameplayEffectResponse applyGameplayEffectResponse = new ApplyGameplayEffectResponse();
				if (messageCase_ == MessageOneofCase.ApplyGameplayEffectResponse)
				{
					applyGameplayEffectResponse.MergeFrom(ApplyGameplayEffectResponse);
				}
				input.ReadMessage((IMessage)(object)applyGameplayEffectResponse);
				ApplyGameplayEffectResponse = applyGameplayEffectResponse;
				break;
			}
			case 58u:
			{
				RemoveGameplayEffectResponse removeGameplayEffectResponse = new RemoveGameplayEffectResponse();
				if (messageCase_ == MessageOneofCase.RemoveGameplayEffectResponse)
				{
					removeGameplayEffectResponse.MergeFrom(RemoveGameplayEffectResponse);
				}
				input.ReadMessage((IMessage)(object)removeGameplayEffectResponse);
				RemoveGameplayEffectResponse = removeGameplayEffectResponse;
				break;
			}
			case 66u:
			{
				HitResponse hitResponse = new HitResponse();
				if (messageCase_ == MessageOneofCase.HitResponse)
				{
					hitResponse.MergeFrom(HitResponse);
				}
				input.ReadMessage((IMessage)(object)hitResponse);
				HitResponse = hitResponse;
				break;
			}
			case 74u:
			{
				HitEndResponse hitEndResponse = new HitEndResponse();
				if (messageCase_ == MessageOneofCase.HitEndResponse)
				{
					hitEndResponse.MergeFrom(HitEndResponse);
				}
				input.ReadMessage((IMessage)(object)hitEndResponse);
				HitEndResponse = hitEndResponse;
				break;
			}
			case 82u:
			{
				SkillResponse skillResponse = new SkillResponse();
				if (messageCase_ == MessageOneofCase.SkillResponse)
				{
					skillResponse.MergeFrom(SkillResponse);
				}
				input.ReadMessage((IMessage)(object)skillResponse);
				SkillResponse = skillResponse;
				break;
			}
			case 90u:
			{
				UseSkillResponse useSkillResponse = new UseSkillResponse();
				if (messageCase_ == MessageOneofCase.UseSkillResponse)
				{
					useSkillResponse.MergeFrom(UseSkillResponse);
				}
				input.ReadMessage((IMessage)(object)useSkillResponse);
				UseSkillResponse = useSkillResponse;
				break;
			}
			case 98u:
			{
				EndSkillResponse endSkillResponse = new EndSkillResponse();
				if (messageCase_ == MessageOneofCase.EndSkillResponse)
				{
					endSkillResponse.MergeFrom(EndSkillResponse);
				}
				input.ReadMessage((IMessage)(object)endSkillResponse);
				EndSkillResponse = endSkillResponse;
				break;
			}
			case 106u:
			{
				PartUpdateResponse partUpdateResponse = new PartUpdateResponse();
				if (messageCase_ == MessageOneofCase.PartUpdateResponse)
				{
					partUpdateResponse.MergeFrom(PartUpdateResponse);
				}
				input.ReadMessage((IMessage)(object)partUpdateResponse);
				PartUpdateResponse = partUpdateResponse;
				break;
			}
			case 114u:
			{
				MaterialResponse materialResponse = new MaterialResponse();
				if (messageCase_ == MessageOneofCase.MaterialResponse)
				{
					materialResponse.MergeFrom(MaterialResponse);
				}
				input.ReadMessage((IMessage)(object)materialResponse);
				MaterialResponse = materialResponse;
				break;
			}
			case 122u:
			{
				GameplayCueResponse gameplayCueResponse = new GameplayCueResponse();
				if (messageCase_ == MessageOneofCase.GameplayCueResponse)
				{
					gameplayCueResponse.MergeFrom(GameplayCueResponse);
				}
				input.ReadMessage((IMessage)(object)gameplayCueResponse);
				GameplayCueResponse = gameplayCueResponse;
				break;
			}
			case 130u:
			{
				EntityIsVisibleResponse entityIsVisibleResponse = new EntityIsVisibleResponse();
				if (messageCase_ == MessageOneofCase.EntityIsVisibleResponse)
				{
					entityIsVisibleResponse.MergeFrom(EntityIsVisibleResponse);
				}
				input.ReadMessage((IMessage)(object)entityIsVisibleResponse);
				EntityIsVisibleResponse = entityIsVisibleResponse;
				break;
			}
			case 138u:
			{
				SwitchCharacterStateResponse switchCharacterStateResponse = new SwitchCharacterStateResponse();
				if (messageCase_ == MessageOneofCase.SwitchCharacterStateResponse)
				{
					switchCharacterStateResponse.MergeFrom(SwitchCharacterStateResponse);
				}
				input.ReadMessage((IMessage)(object)switchCharacterStateResponse);
				SwitchCharacterStateResponse = switchCharacterStateResponse;
				break;
			}
			case 146u:
			{
				LogicStateInitResponse logicStateInitResponse = new LogicStateInitResponse();
				if (messageCase_ == MessageOneofCase.LogicStateInitResponse)
				{
					logicStateInitResponse.MergeFrom(LogicStateInitResponse);
				}
				input.ReadMessage((IMessage)(object)logicStateInitResponse);
				LogicStateInitResponse = logicStateInitResponse;
				break;
			}
			case 154u:
			{
				SwitchLogicStateResponse switchLogicStateResponse = new SwitchLogicStateResponse();
				if (messageCase_ == MessageOneofCase.SwitchLogicStateResponse)
				{
					switchLogicStateResponse.MergeFrom(SwitchLogicStateResponse);
				}
				input.ReadMessage((IMessage)(object)switchLogicStateResponse);
				SwitchLogicStateResponse = switchLogicStateResponse;
				break;
			}
			case 162u:
			{
				AnimationStateChangedResponse animationStateChangedResponse = new AnimationStateChangedResponse();
				if (messageCase_ == MessageOneofCase.AnimationStateChangedResponse)
				{
					animationStateChangedResponse.MergeFrom(AnimationStateChangedResponse);
				}
				input.ReadMessage((IMessage)(object)animationStateChangedResponse);
				AnimationStateChangedResponse = animationStateChangedResponse;
				break;
			}
			case 170u:
			{
				AnimationStateInitResponse animationStateInitResponse = new AnimationStateInitResponse();
				if (messageCase_ == MessageOneofCase.AnimationStateInitResponse)
				{
					animationStateInitResponse.MergeFrom(AnimationStateInitResponse);
				}
				input.ReadMessage((IMessage)(object)animationStateInitResponse);
				AnimationStateInitResponse = animationStateInitResponse;
				break;
			}
			case 178u:
			{
				ModifyBulletParamsResponse modifyBulletParamsResponse = new ModifyBulletParamsResponse();
				if (messageCase_ == MessageOneofCase.ModifyBulletParamsResponse)
				{
					modifyBulletParamsResponse.MergeFrom(ModifyBulletParamsResponse);
				}
				input.ReadMessage((IMessage)(object)modifyBulletParamsResponse);
				ModifyBulletParamsResponse = modifyBulletParamsResponse;
				break;
			}
			case 186u:
			{
				DrownResponse drownResponse = new DrownResponse();
				if (messageCase_ == MessageOneofCase.DrownResponse)
				{
					drownResponse.MergeFrom(DrownResponse);
				}
				input.ReadMessage((IMessage)(object)drownResponse);
				DrownResponse = drownResponse;
				break;
			}
			case 194u:
			{
				OrderApplyBuffResponse orderApplyBuffResponse = new OrderApplyBuffResponse();
				if (messageCase_ == MessageOneofCase.OrderApplyBuffResponse)
				{
					orderApplyBuffResponse.MergeFrom(OrderApplyBuffResponse);
				}
				input.ReadMessage((IMessage)(object)orderApplyBuffResponse);
				OrderApplyBuffResponse = orderApplyBuffResponse;
				break;
			}
			case 202u:
			{
				OrderRemoveBuffResponse orderRemoveBuffResponse = new OrderRemoveBuffResponse();
				if (messageCase_ == MessageOneofCase.OrderRemoveBuffResponse)
				{
					orderRemoveBuffResponse.MergeFrom(OrderRemoveBuffResponse);
				}
				input.ReadMessage((IMessage)(object)orderRemoveBuffResponse);
				OrderRemoveBuffResponse = orderRemoveBuffResponse;
				break;
			}
			case 210u:
			{
				ActivateBuffResponse activateBuffResponse = new ActivateBuffResponse();
				if (messageCase_ == MessageOneofCase.ActivateBuffResponse)
				{
					activateBuffResponse.MergeFrom(ActivateBuffResponse);
				}
				input.ReadMessage((IMessage)(object)activateBuffResponse);
				ActivateBuffResponse = activateBuffResponse;
				break;
			}
			case 218u:
			{
				OrderRemoveBuffByTagsResponse orderRemoveBuffByTagsResponse = new OrderRemoveBuffByTagsResponse();
				if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsResponse)
				{
					orderRemoveBuffByTagsResponse.MergeFrom(OrderRemoveBuffByTagsResponse);
				}
				input.ReadMessage((IMessage)(object)orderRemoveBuffByTagsResponse);
				OrderRemoveBuffByTagsResponse = orderRemoveBuffByTagsResponse;
				break;
			}
			case 226u:
			{
				AiInformationResponse aiInformationResponse = new AiInformationResponse();
				if (messageCase_ == MessageOneofCase.AiInformationResponse)
				{
					aiInformationResponse.MergeFrom(AiInformationResponse);
				}
				input.ReadMessage((IMessage)(object)aiInformationResponse);
				AiInformationResponse = aiInformationResponse;
				break;
			}
			case 234u:
			{
				ToughCalcExtraRatioChangeResponse toughCalcExtraRatioChangeResponse = new ToughCalcExtraRatioChangeResponse();
				if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangeResponse)
				{
					toughCalcExtraRatioChangeResponse.MergeFrom(ToughCalcExtraRatioChangeResponse);
				}
				input.ReadMessage((IMessage)(object)toughCalcExtraRatioChangeResponse);
				ToughCalcExtraRatioChangeResponse = toughCalcExtraRatioChangeResponse;
				break;
			}
			case 242u:
			{
				BattleStateChangeResponse battleStateChangeResponse = new BattleStateChangeResponse();
				if (messageCase_ == MessageOneofCase.BattleStateChangeResponse)
				{
					battleStateChangeResponse.MergeFrom(BattleStateChangeResponse);
				}
				input.ReadMessage((IMessage)(object)battleStateChangeResponse);
				BattleStateChangeResponse = battleStateChangeResponse;
				break;
			}
			case 250u:
			{
				AnimationGameplayTagResponse animationGameplayTagResponse = new AnimationGameplayTagResponse();
				if (messageCase_ == MessageOneofCase.AnimationGameplayTagResponse)
				{
					animationGameplayTagResponse.MergeFrom(AnimationGameplayTagResponse);
				}
				input.ReadMessage((IMessage)(object)animationGameplayTagResponse);
				AnimationGameplayTagResponse = animationGameplayTagResponse;
				break;
			}
			case 258u:
			{
				BoneVisibleChangeResponse boneVisibleChangeResponse = new BoneVisibleChangeResponse();
				if (messageCase_ == MessageOneofCase.BoneVisibleChangeResponse)
				{
					boneVisibleChangeResponse.MergeFrom(BoneVisibleChangeResponse);
				}
				input.ReadMessage((IMessage)(object)boneVisibleChangeResponse);
				BoneVisibleChangeResponse = boneVisibleChangeResponse;
				break;
			}
			case 266u:
			{
				AiBlackboardsResponse aiBlackboardsResponse = new AiBlackboardsResponse();
				if (messageCase_ == MessageOneofCase.AiBlackboardsResponse)
				{
					aiBlackboardsResponse.MergeFrom(AiBlackboardsResponse);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardsResponse);
				AiBlackboardsResponse = aiBlackboardsResponse;
				break;
			}
			case 274u:
			{
				AiBlackboardCdResponse aiBlackboardCdResponse = new AiBlackboardCdResponse();
				if (messageCase_ == MessageOneofCase.AiBlackboardCdResponse)
				{
					aiBlackboardCdResponse.MergeFrom(AiBlackboardCdResponse);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardCdResponse);
				AiBlackboardCdResponse = aiBlackboardCdResponse;
				break;
			}
			case 282u:
			{
				AiHateResponse aiHateResponse = new AiHateResponse();
				if (messageCase_ == MessageOneofCase.AiHateResponse)
				{
					aiHateResponse.MergeFrom(AiHateResponse);
				}
				input.ReadMessage((IMessage)(object)aiHateResponse);
				AiHateResponse = aiHateResponse;
				break;
			}
			case 290u:
			{
				MonsterBoomResponse monsterBoomResponse = new MonsterBoomResponse();
				if (messageCase_ == MessageOneofCase.MonsterBoomResponse)
				{
					monsterBoomResponse.MergeFrom(MonsterBoomResponse);
				}
				input.ReadMessage((IMessage)(object)monsterBoomResponse);
				MonsterBoomResponse = monsterBoomResponse;
				break;
			}
			case 298u:
			{
				CaughtResponse caughtResponse = new CaughtResponse();
				if (messageCase_ == MessageOneofCase.CaughtResponse)
				{
					caughtResponse.MergeFrom(CaughtResponse);
				}
				input.ReadMessage((IMessage)(object)caughtResponse);
				CaughtResponse = caughtResponse;
				break;
			}
			case 306u:
			{
				EntityStaticHookMoveResponse entityStaticHookMoveResponse = new EntityStaticHookMoveResponse();
				if (messageCase_ == MessageOneofCase.EntityStaticHookMoveResponse)
				{
					entityStaticHookMoveResponse.MergeFrom(EntityStaticHookMoveResponse);
				}
				input.ReadMessage((IMessage)(object)entityStaticHookMoveResponse);
				EntityStaticHookMoveResponse = entityStaticHookMoveResponse;
				break;
			}
			case 314u:
			{
				ChangeStateResponse changeStateResponse = new ChangeStateResponse();
				if (messageCase_ == MessageOneofCase.ChangeStateResponse)
				{
					changeStateResponse.MergeFrom(ChangeStateResponse);
				}
				input.ReadMessage((IMessage)(object)changeStateResponse);
				ChangeStateResponse = changeStateResponse;
				break;
			}
			case 322u:
			{
				ChangeStateConfirmResponse changeStateConfirmResponse = new ChangeStateConfirmResponse();
				if (messageCase_ == MessageOneofCase.ChangeStateConfirmResponse)
				{
					changeStateConfirmResponse.MergeFrom(ChangeStateConfirmResponse);
				}
				input.ReadMessage((IMessage)(object)changeStateConfirmResponse);
				ChangeStateConfirmResponse = changeStateConfirmResponse;
				break;
			}
			case 330u:
			{
				FsmConditionPassResponse fsmConditionPassResponse = new FsmConditionPassResponse();
				if (messageCase_ == MessageOneofCase.FsmConditionPassResponse)
				{
					fsmConditionPassResponse.MergeFrom(FsmConditionPassResponse);
				}
				input.ReadMessage((IMessage)(object)fsmConditionPassResponse);
				FsmConditionPassResponse = fsmConditionPassResponse;
				break;
			}
			case 338u:
			{
				BuffStackCountResponse buffStackCountResponse = new BuffStackCountResponse();
				if (messageCase_ == MessageOneofCase.BuffStackCountResponse)
				{
					buffStackCountResponse.MergeFrom(BuffStackCountResponse);
				}
				input.ReadMessage((IMessage)(object)buffStackCountResponse);
				BuffStackCountResponse = buffStackCountResponse;
				break;
			}
			case 346u:
			{
				ANStartResponse aNStartResponse = new ANStartResponse();
				if (messageCase_ == MessageOneofCase.ANStartResponse)
				{
					aNStartResponse.MergeFrom(ANStartResponse);
				}
				input.ReadMessage((IMessage)(object)aNStartResponse);
				ANStartResponse = aNStartResponse;
				break;
			}
			case 354u:
			{
				UseSkillFailResponse useSkillFailResponse = new UseSkillFailResponse();
				if (messageCase_ == MessageOneofCase.UseSkillFailResponse)
				{
					useSkillFailResponse.MergeFrom(UseSkillFailResponse);
				}
				input.ReadMessage((IMessage)(object)useSkillFailResponse);
				UseSkillFailResponse = useSkillFailResponse;
				break;
			}
			case 362u:
			{
				EnterViewDirectionResponse enterViewDirectionResponse = new EnterViewDirectionResponse();
				if (messageCase_ == MessageOneofCase.EnterViewDirectionResponse)
				{
					enterViewDirectionResponse.MergeFrom(EnterViewDirectionResponse);
				}
				input.ReadMessage((IMessage)(object)enterViewDirectionResponse);
				EnterViewDirectionResponse = enterViewDirectionResponse;
				break;
			}
			case 370u:
			{
				ExitViewDirectionResponse exitViewDirectionResponse = new ExitViewDirectionResponse();
				if (messageCase_ == MessageOneofCase.ExitViewDirectionResponse)
				{
					exitViewDirectionResponse.MergeFrom(ExitViewDirectionResponse);
				}
				input.ReadMessage((IMessage)(object)exitViewDirectionResponse);
				ExitViewDirectionResponse = exitViewDirectionResponse;
				break;
			}
			case 378u:
			{
				PassiveSkillAddResponse passiveSkillAddResponse = new PassiveSkillAddResponse();
				if (messageCase_ == MessageOneofCase.PassiveSkillAddResponse)
				{
					passiveSkillAddResponse.MergeFrom(PassiveSkillAddResponse);
				}
				input.ReadMessage((IMessage)(object)passiveSkillAddResponse);
				PassiveSkillAddResponse = passiveSkillAddResponse;
				break;
			}
			case 394u:
			{
				InterruptSkillInDelayResponse interruptSkillInDelayResponse = new InterruptSkillInDelayResponse();
				if (messageCase_ == MessageOneofCase.InterruptSkillInDelayResponse)
				{
					interruptSkillInDelayResponse.MergeFrom(InterruptSkillInDelayResponse);
				}
				input.ReadMessage((IMessage)(object)interruptSkillInDelayResponse);
				InterruptSkillInDelayResponse = interruptSkillInDelayResponse;
				break;
			}
			case 402u:
			{
				TriggerExitSkillResponse triggerExitSkillResponse = new TriggerExitSkillResponse();
				if (messageCase_ == MessageOneofCase.TriggerExitSkillResponse)
				{
					triggerExitSkillResponse.MergeFrom(TriggerExitSkillResponse);
				}
				input.ReadMessage((IMessage)(object)triggerExitSkillResponse);
				TriggerExitSkillResponse = triggerExitSkillResponse;
				break;
			}
			case 442u:
			{
				ActorVisibleResponse actorVisibleResponse = new ActorVisibleResponse();
				if (messageCase_ == MessageOneofCase.ActorVisibleResponse)
				{
					actorVisibleResponse.MergeFrom(ActorVisibleResponse);
				}
				input.ReadMessage((IMessage)(object)actorVisibleResponse);
				ActorVisibleResponse = actorVisibleResponse;
				break;
			}
			case 450u:
			{
				BuffEffectResponse buffEffectResponse = new BuffEffectResponse();
				if (messageCase_ == MessageOneofCase.BuffEffectResponse)
				{
					buffEffectResponse.MergeFrom(BuffEffectResponse);
				}
				input.ReadMessage((IMessage)(object)buffEffectResponse);
				BuffEffectResponse = buffEffectResponse;
				break;
			}
			case 458u:
			{
				FragileChangeResponse fragileChangeResponse = new FragileChangeResponse();
				if (messageCase_ == MessageOneofCase.FragileChangeResponse)
				{
					fragileChangeResponse.MergeFrom(FragileChangeResponse);
				}
				input.ReadMessage((IMessage)(object)fragileChangeResponse);
				FragileChangeResponse = fragileChangeResponse;
				break;
			}
			case 466u:
			{
				RTimeStopResponse rTimeStopResponse = new RTimeStopResponse();
				if (messageCase_ == MessageOneofCase.RTimeStopResponse)
				{
					rTimeStopResponse.MergeFrom(RTimeStopResponse);
				}
				input.ReadMessage((IMessage)(object)rTimeStopResponse);
				RTimeStopResponse = rTimeStopResponse;
				break;
			}
			case 474u:
			{
				DrownEndTeleportResponse drownEndTeleportResponse = new DrownEndTeleportResponse();
				if (messageCase_ == MessageOneofCase.DrownEndTeleportResponse)
				{
					drownEndTeleportResponse.MergeFrom(DrownEndTeleportResponse);
				}
				input.ReadMessage((IMessage)(object)drownEndTeleportResponse);
				DrownEndTeleportResponse = drownEndTeleportResponse;
				break;
			}
			case 482u:
			{
				MonsterDrownResponse monsterDrownResponse = new MonsterDrownResponse();
				if (messageCase_ == MessageOneofCase.MonsterDrownResponse)
				{
					monsterDrownResponse.MergeFrom(MonsterDrownResponse);
				}
				input.ReadMessage((IMessage)(object)monsterDrownResponse);
				MonsterDrownResponse = monsterDrownResponse;
				break;
			}
			case 490u:
			{
				PassiveSkillRemoveResponse passiveSkillRemoveResponse = new PassiveSkillRemoveResponse();
				if (messageCase_ == MessageOneofCase.PassiveSkillRemoveResponse)
				{
					passiveSkillRemoveResponse.MergeFrom(PassiveSkillRemoveResponse);
				}
				input.ReadMessage((IMessage)(object)passiveSkillRemoveResponse);
				PassiveSkillRemoveResponse = passiveSkillRemoveResponse;
				break;
			}
			case 498u:
			{
				RTimeStopInstResponse rTimeStopInstResponse = new RTimeStopInstResponse();
				if (messageCase_ == MessageOneofCase.RTimeStopInstResponse)
				{
					rTimeStopInstResponse.MergeFrom(RTimeStopInstResponse);
				}
				input.ReadMessage((IMessage)(object)rTimeStopInstResponse);
				RTimeStopInstResponse = rTimeStopInstResponse;
				break;
			}
			case 506u:
			{
				FsmStateBehaviorResponse fsmStateBehaviorResponse = new FsmStateBehaviorResponse();
				if (messageCase_ == MessageOneofCase.FsmStateBehaviorResponse)
				{
					fsmStateBehaviorResponse.MergeFrom(FsmStateBehaviorResponse);
				}
				input.ReadMessage((IMessage)(object)fsmStateBehaviorResponse);
				FsmStateBehaviorResponse = fsmStateBehaviorResponse;
				break;
			}
			case 514u:
			{
				FsmPlayMontageResponse fsmPlayMontageResponse = new FsmPlayMontageResponse();
				if (messageCase_ == MessageOneofCase.FsmPlayMontageResponse)
				{
					fsmPlayMontageResponse.MergeFrom(FsmPlayMontageResponse);
				}
				input.ReadMessage((IMessage)(object)fsmPlayMontageResponse);
				FsmPlayMontageResponse = fsmPlayMontageResponse;
				break;
			}
			case 522u:
			{
				RTimeStopAnimResponse rTimeStopAnimResponse = new RTimeStopAnimResponse();
				if (messageCase_ == MessageOneofCase.RTimeStopAnimResponse)
				{
					rTimeStopAnimResponse.MergeFrom(RTimeStopAnimResponse);
				}
				input.ReadMessage((IMessage)(object)rTimeStopAnimResponse);
				RTimeStopAnimResponse = rTimeStopAnimResponse;
				break;
			}
			case 530u:
			{
				SwitchRoleResponse switchRoleResponse = new SwitchRoleResponse();
				if (messageCase_ == MessageOneofCase.SwitchRoleResponse)
				{
					switchRoleResponse.MergeFrom(SwitchRoleResponse);
				}
				input.ReadMessage((IMessage)(object)switchRoleResponse);
				SwitchRoleResponse = switchRoleResponse;
				break;
			}
			case 538u:
			{
				GameplayTagResponse gameplayTagResponse = new GameplayTagResponse();
				if (messageCase_ == MessageOneofCase.GameplayTagResponse)
				{
					gameplayTagResponse.MergeFrom(GameplayTagResponse);
				}
				input.ReadMessage((IMessage)(object)gameplayTagResponse);
				GameplayTagResponse = gameplayTagResponse;
				break;
			}
			case 546u:
			{
				ExecuteQteResponse executeQteResponse = new ExecuteQteResponse();
				if (messageCase_ == MessageOneofCase.ExecuteQteResponse)
				{
					executeQteResponse.MergeFrom(ExecuteQteResponse);
				}
				input.ReadMessage((IMessage)(object)executeQteResponse);
				ExecuteQteResponse = executeQteResponse;
				break;
			}
			case 554u:
			{
				CombineEntitiesResponse combineEntitiesResponse = new CombineEntitiesResponse();
				if (messageCase_ == MessageOneofCase.CombineEntitiesResponse)
				{
					combineEntitiesResponse.MergeFrom(CombineEntitiesResponse);
				}
				input.ReadMessage((IMessage)(object)combineEntitiesResponse);
				CombineEntitiesResponse = combineEntitiesResponse;
				break;
			}
			case 562u:
			{
				DissolveCombineRelationResponse dissolveCombineRelationResponse = new DissolveCombineRelationResponse();
				if (messageCase_ == MessageOneofCase.DissolveCombineRelationResponse)
				{
					dissolveCombineRelationResponse.MergeFrom(DissolveCombineRelationResponse);
				}
				input.ReadMessage((IMessage)(object)dissolveCombineRelationResponse);
				DissolveCombineRelationResponse = dissolveCombineRelationResponse;
				break;
			}
			case 570u:
			{
				ClientCurrentRoleReportResponse clientCurrentRoleReportResponse = new ClientCurrentRoleReportResponse();
				if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportResponse)
				{
					clientCurrentRoleReportResponse.MergeFrom(ClientCurrentRoleReportResponse);
				}
				input.ReadMessage((IMessage)(object)clientCurrentRoleReportResponse);
				ClientCurrentRoleReportResponse = clientCurrentRoleReportResponse;
				break;
			}
			case 578u:
			{
				GaSwitchCommonEnemyProCampResponse gaSwitchCommonEnemyProCampResponse = new GaSwitchCommonEnemyProCampResponse();
				if (messageCase_ == MessageOneofCase.GaSwitchCommonEnemyProCampResponse)
				{
					gaSwitchCommonEnemyProCampResponse.MergeFrom(GaSwitchCommonEnemyProCampResponse);
				}
				input.ReadMessage((IMessage)(object)gaSwitchCommonEnemyProCampResponse);
				GaSwitchCommonEnemyProCampResponse = gaSwitchCommonEnemyProCampResponse;
				break;
			}
			case 586u:
			{
				ChangeSummonEntityStateResponse changeSummonEntityStateResponse = new ChangeSummonEntityStateResponse();
				if (messageCase_ == MessageOneofCase.ChangeSummonEntityStateResponse)
				{
					changeSummonEntityStateResponse.MergeFrom(ChangeSummonEntityStateResponse);
				}
				input.ReadMessage((IMessage)(object)changeSummonEntityStateResponse);
				ChangeSummonEntityStateResponse = changeSummonEntityStateResponse;
				break;
			}
			case 594u:
			{
				RoleTrialSceneRollbackResponse roleTrialSceneRollbackResponse = new RoleTrialSceneRollbackResponse();
				if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackResponse)
				{
					roleTrialSceneRollbackResponse.MergeFrom(RoleTrialSceneRollbackResponse);
				}
				input.ReadMessage((IMessage)(object)roleTrialSceneRollbackResponse);
				RoleTrialSceneRollbackResponse = roleTrialSceneRollbackResponse;
				break;
			}
			case 802u:
			{
				CombatDataMaxResponse combatDataMaxResponse = new CombatDataMaxResponse();
				if (messageCase_ == MessageOneofCase.CombatDataMaxResponse)
				{
					combatDataMaxResponse.MergeFrom(CombatDataMaxResponse);
				}
				input.ReadMessage((IMessage)(object)combatDataMaxResponse);
				CombatDataMaxResponse = combatDataMaxResponse;
				break;
			}
			}
		}
	}
}
