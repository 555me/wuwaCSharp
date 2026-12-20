using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.Ai;
using Aki.Protocol.Debug;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatNotifyData : IMessage<CombatNotifyData>, IMessage, IEquatable<CombatNotifyData>, IDeepCloneable<CombatNotifyData>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		CreateBulletNotify = 2,
		DestroyBulletNotify = 3,
		DamageExecuteNotify = 4,
		ApplyGameplayEffectNotify = 5,
		RemoveGameplayEffectNotify = 6,
		HitNotify = 7,
		SkillNotify = 8,
		UseSkillNotify = 9,
		EndSkillNotify = 10,
		EntityLoadCompleteNotify = 11,
		PartUpdateNotify = 12,
		PartComponentInitNotify = 14,
		MaterialNotify = 15,
		GameplayCueNotify = 16,
		EntityIsVisibleNotify = 17,
		SwitchCharacterStateNotify = 18,
		PlayerRebackSceneNotify = 19,
		LogicStateInitNotify = 20,
		SwitchLogicStateNotify = 21,
		AttributeChangedNotify = 22,
		AnimationStateChangedNotify = 23,
		AnimationStateInitNotify = 24,
		ModifyBulletParamsNotify = 25,
		DrownNotify = 26,
		OrderApplyBuffNotify = 27,
		OrderRemoveBuffNotify = 28,
		ActivateBuffNotify = 29,
		OrderRemoveBuffByTagsNotify = 30,
		AiInformationNotify = 31,
		BattleStateChangeNotify = 32,
		AnimationGameplayTagNotify = 33,
		BoneVisibleChangeNotify = 34,
		AiBlackboardCdNotify = 35,
		CaughtNotify = 36,
		EntityStaticHookMoveNotify = 37,
		ChangeStateNotify = 38,
		ChangeStateConfirmNotify = 40,
		BuffStackCountNotify = 41,
		MontagePlayNotify = 42,
		ANStartNotify = 43,
		FsmResetNotify = 44,
		DamageRecordNotify = 45,
		AiHateNotify = 46,
		FsmBlackboardNotify = 47,
		CharacterBattleStateChangeNotify = 48,
		ApplyBuffS2CRequestNotify = 53,
		RemoveBuffS2CRequestNotify = 54,
		ActorVisibleNotify = 57,
		RecoverPropChangedNotify = 58,
		RemoveBuffByIdS2CRequestNotify = 59,
		ShieldUpdateNotify = 61,
		PlayerBattleStateChangeNotify = 62,
		FsmCustomBlackboardNotify = 63,
		PassiveSkillAddNotify = 64,
		PassiveSkillRemoveNotify = 65,
		ExecuteQteNotify = 66,
		ModifyEntityCampNotify = 69,
		AddCombineEntitiesRelationNotify = 70,
		RemoveCombineRelationNotify = 71,
		TestDamageRecordNotify = 72,
		BuffDurationNotify = 73,
		EntityLivingStatusNotify = 74,
		NewLinkNotify = 75,
		ApplyBuffFailedNotify = 76,
		PackAnimChangedNotify = 77,
		VisionTriggerNotify = 78,
		RemoveBuffByServerIdS2CRequestNotify = 79,
		TransformBuffStackNotify = 80,
		MotorSummonAndRideNotify = 81,
		BulletPatternNotify = 82,
		FsmMontageDurationNotify = 83,
		CombatValNotify = 85,
		CombatValDecayBeginNotify = 86,
		SquadPropChangedNotify = 87,
		DamageShowNotify = 88,
		BuffRecordDamageInfoUpdateNotify = 89,
		BuffRecordTotalInfoNotify = 90,
		AiTakeControlNotify = 91,
		ActivateLimitResourceNotify = 92,
		BattleNetEventNotify = 93,
		CombatDataMaxNotify = 100
	}

	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 1;

	private CombatCommon combatCommon_;

	public const int CreateBulletNotifyFieldNumber = 2;

	public const int DestroyBulletNotifyFieldNumber = 3;

	public const int DamageExecuteNotifyFieldNumber = 4;

	public const int ApplyGameplayEffectNotifyFieldNumber = 5;

	public const int RemoveGameplayEffectNotifyFieldNumber = 6;

	public const int HitNotifyFieldNumber = 7;

	public const int SkillNotifyFieldNumber = 8;

	public const int UseSkillNotifyFieldNumber = 9;

	public const int EndSkillNotifyFieldNumber = 10;

	public const int EntityLoadCompleteNotifyFieldNumber = 11;

	public const int PartUpdateNotifyFieldNumber = 12;

	public const int PartComponentInitNotifyFieldNumber = 14;

	public const int MaterialNotifyFieldNumber = 15;

	public const int GameplayCueNotifyFieldNumber = 16;

	public const int EntityIsVisibleNotifyFieldNumber = 17;

	public const int SwitchCharacterStateNotifyFieldNumber = 18;

	public const int PlayerRebackSceneNotifyFieldNumber = 19;

	public const int LogicStateInitNotifyFieldNumber = 20;

	public const int SwitchLogicStateNotifyFieldNumber = 21;

	public const int AttributeChangedNotifyFieldNumber = 22;

	public const int AnimationStateChangedNotifyFieldNumber = 23;

	public const int AnimationStateInitNotifyFieldNumber = 24;

	public const int ModifyBulletParamsNotifyFieldNumber = 25;

	public const int DrownNotifyFieldNumber = 26;

	public const int OrderApplyBuffNotifyFieldNumber = 27;

	public const int OrderRemoveBuffNotifyFieldNumber = 28;

	public const int ActivateBuffNotifyFieldNumber = 29;

	public const int OrderRemoveBuffByTagsNotifyFieldNumber = 30;

	public const int AiInformationNotifyFieldNumber = 31;

	public const int BattleStateChangeNotifyFieldNumber = 32;

	public const int AnimationGameplayTagNotifyFieldNumber = 33;

	public const int BoneVisibleChangeNotifyFieldNumber = 34;

	public const int AiBlackboardCdNotifyFieldNumber = 35;

	public const int CaughtNotifyFieldNumber = 36;

	public const int EntityStaticHookMoveNotifyFieldNumber = 37;

	public const int ChangeStateNotifyFieldNumber = 38;

	public const int ChangeStateConfirmNotifyFieldNumber = 40;

	public const int BuffStackCountNotifyFieldNumber = 41;

	public const int MontagePlayNotifyFieldNumber = 42;

	public const int ANStartNotifyFieldNumber = 43;

	public const int FsmResetNotifyFieldNumber = 44;

	public const int DamageRecordNotifyFieldNumber = 45;

	public const int AiHateNotifyFieldNumber = 46;

	public const int FsmBlackboardNotifyFieldNumber = 47;

	public const int CharacterBattleStateChangeNotifyFieldNumber = 48;

	public const int ApplyBuffS2CRequestNotifyFieldNumber = 53;

	public const int RemoveBuffS2CRequestNotifyFieldNumber = 54;

	public const int ActorVisibleNotifyFieldNumber = 57;

	public const int RecoverPropChangedNotifyFieldNumber = 58;

	public const int RemoveBuffByIdS2CRequestNotifyFieldNumber = 59;

	public const int ShieldUpdateNotifyFieldNumber = 61;

	public const int PlayerBattleStateChangeNotifyFieldNumber = 62;

	public const int FsmCustomBlackboardNotifyFieldNumber = 63;

	public const int PassiveSkillAddNotifyFieldNumber = 64;

	public const int PassiveSkillRemoveNotifyFieldNumber = 65;

	public const int ExecuteQteNotifyFieldNumber = 66;

	public const int ModifyEntityCampNotifyFieldNumber = 69;

	public const int AddCombineEntitiesRelationNotifyFieldNumber = 70;

	public const int RemoveCombineRelationNotifyFieldNumber = 71;

	public const int TestDamageRecordNotifyFieldNumber = 72;

	public const int BuffDurationNotifyFieldNumber = 73;

	public const int EntityLivingStatusNotifyFieldNumber = 74;

	public const int NewLinkNotifyFieldNumber = 75;

	public const int ApplyBuffFailedNotifyFieldNumber = 76;

	public const int PackAnimChangedNotifyFieldNumber = 77;

	public const int VisionTriggerNotifyFieldNumber = 78;

	public const int RemoveBuffByServerIdS2CRequestNotifyFieldNumber = 79;

	public const int TransformBuffStackNotifyFieldNumber = 80;

	public const int MotorSummonAndRideNotifyFieldNumber = 81;

	public const int BulletPatternNotifyFieldNumber = 82;

	public const int FsmMontageDurationNotifyFieldNumber = 83;

	public const int CombatValNotifyFieldNumber = 85;

	public const int CombatValDecayBeginNotifyFieldNumber = 86;

	public const int SquadPropChangedNotifyFieldNumber = 87;

	public const int DamageShowNotifyFieldNumber = 88;

	public const int BuffRecordDamageInfoUpdateNotifyFieldNumber = 89;

	public const int BuffRecordTotalInfoNotifyFieldNumber = 90;

	public const int AiTakeControlNotifyFieldNumber = 91;

	public const int ActivateLimitResourceNotifyFieldNumber = 92;

	public const int BattleNetEventNotifyFieldNumber = 93;

	public const int CombatDataMaxNotifyFieldNumber = 100;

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
	public CreateBulletNotify CreateBulletNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CreateBulletNotify)
			{
				return null;
			}
			return (CreateBulletNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CreateBulletNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletNotify DestroyBulletNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DestroyBulletNotify)
			{
				return null;
			}
			return (DestroyBulletNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DestroyBulletNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteNotify DamageExecuteNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DamageExecuteNotify)
			{
				return null;
			}
			return (DamageExecuteNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DamageExecuteNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectNotify ApplyGameplayEffectNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyGameplayEffectNotify)
			{
				return null;
			}
			return (ApplyGameplayEffectNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyGameplayEffectNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectNotify RemoveGameplayEffectNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveGameplayEffectNotify)
			{
				return null;
			}
			return (RemoveGameplayEffectNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveGameplayEffectNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitNotify HitNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.HitNotify)
			{
				return null;
			}
			return (HitNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.HitNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillNotify SkillNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SkillNotify)
			{
				return null;
			}
			return (SkillNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SkillNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillNotify UseSkillNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.UseSkillNotify)
			{
				return null;
			}
			return (UseSkillNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.UseSkillNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillNotify EndSkillNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EndSkillNotify)
			{
				return null;
			}
			return (EndSkillNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EndSkillNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLoadCompleteNotify EntityLoadCompleteNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityLoadCompleteNotify)
			{
				return null;
			}
			return (EntityLoadCompleteNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityLoadCompleteNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartUpdateNotify PartUpdateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PartUpdateNotify)
			{
				return null;
			}
			return (PartUpdateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PartUpdateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentInitNotify PartComponentInitNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PartComponentInitNotify)
			{
				return null;
			}
			return (PartComponentInitNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PartComponentInitNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialNotify MaterialNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MaterialNotify)
			{
				return null;
			}
			return (MaterialNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MaterialNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayCueNotify GameplayCueNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayCueNotify)
			{
				return null;
			}
			return (GameplayCueNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayCueNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityIsVisibleNotify EntityIsVisibleNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityIsVisibleNotify)
			{
				return null;
			}
			return (EntityIsVisibleNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityIsVisibleNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStateNotify SwitchCharacterStateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchCharacterStateNotify)
			{
				return null;
			}
			return (SwitchCharacterStateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchCharacterStateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerRebackSceneNotify PlayerRebackSceneNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PlayerRebackSceneNotify)
			{
				return null;
			}
			return (PlayerRebackSceneNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PlayerRebackSceneNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateInitNotify LogicStateInitNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.LogicStateInitNotify)
			{
				return null;
			}
			return (LogicStateInitNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.LogicStateInitNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStateNotify SwitchLogicStateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchLogicStateNotify)
			{
				return null;
			}
			return (SwitchLogicStateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchLogicStateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeChangedNotify AttributeChangedNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AttributeChangedNotify)
			{
				return null;
			}
			return (AttributeChangedNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AttributeChangedNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedNotify AnimationStateChangedNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateChangedNotify)
			{
				return null;
			}
			return (AnimationStateChangedNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateChangedNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitNotify AnimationStateInitNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateInitNotify)
			{
				return null;
			}
			return (AnimationStateInitNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateInitNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsNotify ModifyBulletParamsNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ModifyBulletParamsNotify)
			{
				return null;
			}
			return (ModifyBulletParamsNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ModifyBulletParamsNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownNotify DrownNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownNotify)
			{
				return null;
			}
			return (DrownNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffNotify OrderApplyBuffNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderApplyBuffNotify)
			{
				return null;
			}
			return (OrderApplyBuffNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderApplyBuffNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffNotify OrderRemoveBuffNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderRemoveBuffNotify)
			{
				return null;
			}
			return (OrderRemoveBuffNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderRemoveBuffNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateBuffNotify ActivateBuffNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActivateBuffNotify)
			{
				return null;
			}
			return (ActivateBuffNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActivateBuffNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffByTagsNotify OrderRemoveBuffByTagsNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OrderRemoveBuffByTagsNotify)
			{
				return null;
			}
			return (OrderRemoveBuffByTagsNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OrderRemoveBuffByTagsNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformationNotify AiInformationNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiInformationNotify)
			{
				return null;
			}
			return (AiInformationNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiInformationNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStateChangeNotify BattleStateChangeNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BattleStateChangeNotify)
			{
				return null;
			}
			return (BattleStateChangeNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BattleStateChangeNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagNotify AnimationGameplayTagNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationGameplayTagNotify)
			{
				return null;
			}
			return (AnimationGameplayTagNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationGameplayTagNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangeNotify BoneVisibleChangeNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BoneVisibleChangeNotify)
			{
				return null;
			}
			return (BoneVisibleChangeNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BoneVisibleChangeNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdNotify AiBlackboardCdNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardCdNotify)
			{
				return null;
			}
			return (AiBlackboardCdNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardCdNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtNotify CaughtNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CaughtNotify)
			{
				return null;
			}
			return (CaughtNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CaughtNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMoveNotify EntityStaticHookMoveNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityStaticHookMoveNotify)
			{
				return null;
			}
			return (EntityStaticHookMoveNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityStaticHookMoveNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateNotify ChangeStateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateNotify)
			{
				return null;
			}
			return (ChangeStateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmNotify ChangeStateConfirmNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateConfirmNotify)
			{
				return null;
			}
			return (ChangeStateConfirmNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateConfirmNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountNotify BuffStackCountNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffStackCountNotify)
			{
				return null;
			}
			return (BuffStackCountNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffStackCountNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayNotify MontagePlayNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MontagePlayNotify)
			{
				return null;
			}
			return (MontagePlayNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MontagePlayNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartNotify ANStartNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ANStartNotify)
			{
				return null;
			}
			return (ANStartNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ANStartNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmResetNotify FsmResetNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmResetNotify)
			{
				return null;
			}
			return (FsmResetNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmResetNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordNotify DamageRecordNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DamageRecordNotify)
			{
				return null;
			}
			return (DamageRecordNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DamageRecordNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiHateNotify AiHateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiHateNotify)
			{
				return null;
			}
			return (AiHateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiHateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmBlackboardNotify FsmBlackboardNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmBlackboardNotify)
			{
				return null;
			}
			return (FsmBlackboardNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmBlackboardNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateChangeNotify CharacterBattleStateChangeNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CharacterBattleStateChangeNotify)
			{
				return null;
			}
			return (CharacterBattleStateChangeNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CharacterBattleStateChangeNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyBuffS2cRequestNotify ApplyBuffS2CRequestNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyBuffS2CRequestNotify)
			{
				return null;
			}
			return (ApplyBuffS2cRequestNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyBuffS2CRequestNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffS2cRequestNotify RemoveBuffS2CRequestNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveBuffS2CRequestNotify)
			{
				return null;
			}
			return (RemoveBuffS2cRequestNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveBuffS2CRequestNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActorVisibleNotify ActorVisibleNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActorVisibleNotify)
			{
				return null;
			}
			return (ActorVisibleNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActorVisibleNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecoverPropChangedNotify RecoverPropChangedNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RecoverPropChangedNotify)
			{
				return null;
			}
			return (RecoverPropChangedNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RecoverPropChangedNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffByIdS2cRequestNotify RemoveBuffByIdS2CRequestNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveBuffByIdS2CRequestNotify)
			{
				return null;
			}
			return (RemoveBuffByIdS2cRequestNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveBuffByIdS2CRequestNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldUpdateNotify ShieldUpdateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ShieldUpdateNotify)
			{
				return null;
			}
			return (ShieldUpdateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ShieldUpdateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerBattleStateChangeNotify PlayerBattleStateChangeNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PlayerBattleStateChangeNotify)
			{
				return null;
			}
			return (PlayerBattleStateChangeNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PlayerBattleStateChangeNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardNotify FsmCustomBlackboardNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmCustomBlackboardNotify)
			{
				return null;
			}
			return (FsmCustomBlackboardNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmCustomBlackboardNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddNotify PassiveSkillAddNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillAddNotify)
			{
				return null;
			}
			return (PassiveSkillAddNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillAddNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillRemoveNotify PassiveSkillRemoveNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillRemoveNotify)
			{
				return null;
			}
			return (PassiveSkillRemoveNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillRemoveNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQteNotify ExecuteQteNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExecuteQteNotify)
			{
				return null;
			}
			return (ExecuteQteNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExecuteQteNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyEntityCampNotify ModifyEntityCampNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ModifyEntityCampNotify)
			{
				return null;
			}
			return (ModifyEntityCampNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ModifyEntityCampNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddCombineEntitiesRelationNotify AddCombineEntitiesRelationNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AddCombineEntitiesRelationNotify)
			{
				return null;
			}
			return (AddCombineEntitiesRelationNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AddCombineEntitiesRelationNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveCombineRelationNotify RemoveCombineRelationNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveCombineRelationNotify)
			{
				return null;
			}
			return (RemoveCombineRelationNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveCombineRelationNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestDamageRecordNotify TestDamageRecordNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.TestDamageRecordNotify)
			{
				return null;
			}
			return (TestDamageRecordNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.TestDamageRecordNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffDurationNotify BuffDurationNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffDurationNotify)
			{
				return null;
			}
			return (BuffDurationNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffDurationNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLivingStatusNotify EntityLivingStatusNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityLivingStatusNotify)
			{
				return null;
			}
			return (EntityLivingStatusNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityLivingStatusNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkNotify NewLinkNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.NewLinkNotify)
			{
				return null;
			}
			return (NewLinkNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.NewLinkNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyBuffFailedNotify ApplyBuffFailedNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyBuffFailedNotify)
			{
				return null;
			}
			return (ApplyBuffFailedNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyBuffFailedNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PackAnimChangedNotify PackAnimChangedNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PackAnimChangedNotify)
			{
				return null;
			}
			return (PackAnimChangedNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PackAnimChangedNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionTriggerNotify VisionTriggerNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.VisionTriggerNotify)
			{
				return null;
			}
			return (VisionTriggerNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.VisionTriggerNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffByServerIdS2cRequestNotify RemoveBuffByServerIdS2CRequestNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify)
			{
				return null;
			}
			return (RemoveBuffByServerIdS2cRequestNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransformBuffStackNotify TransformBuffStackNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.TransformBuffStackNotify)
			{
				return null;
			}
			return (TransformBuffStackNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.TransformBuffStackNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRideNotify MotorSummonAndRideNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MotorSummonAndRideNotify)
			{
				return null;
			}
			return (MotorSummonAndRideNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MotorSummonAndRideNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletPatternNotify BulletPatternNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BulletPatternNotify)
			{
				return null;
			}
			return (BulletPatternNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BulletPatternNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmMontageDurationNotify FsmMontageDurationNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmMontageDurationNotify)
			{
				return null;
			}
			return (FsmMontageDurationNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmMontageDurationNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatValNotify CombatValNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatValNotify)
			{
				return null;
			}
			return (CombatValNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatValNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatValDecayBeginNotify CombatValDecayBeginNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatValDecayBeginNotify)
			{
				return null;
			}
			return (CombatValDecayBeginNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatValDecayBeginNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SquadPropChangedNotify SquadPropChangedNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SquadPropChangedNotify)
			{
				return null;
			}
			return (SquadPropChangedNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SquadPropChangedNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageShowNotify DamageShowNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DamageShowNotify)
			{
				return null;
			}
			return (DamageShowNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DamageShowNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordDamageInfoUpdateNotify BuffRecordDamageInfoUpdateNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffRecordDamageInfoUpdateNotify)
			{
				return null;
			}
			return (BuffRecordDamageInfoUpdateNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffRecordDamageInfoUpdateNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffRecordTotalInfoNotify BuffRecordTotalInfoNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffRecordTotalInfoNotify)
			{
				return null;
			}
			return (BuffRecordTotalInfoNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffRecordTotalInfoNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiTakeControlNotify AiTakeControlNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiTakeControlNotify)
			{
				return null;
			}
			return (AiTakeControlNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiTakeControlNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateLimitResourceNotify ActivateLimitResourceNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActivateLimitResourceNotify)
			{
				return null;
			}
			return (ActivateLimitResourceNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActivateLimitResourceNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventNotify BattleNetEventNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BattleNetEventNotify)
			{
				return null;
			}
			return (BattleNetEventNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BattleNetEventNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatDataMaxNotify CombatDataMaxNotify
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatDataMaxNotify)
			{
				return null;
			}
			return (CombatDataMaxNotify)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatDataMaxNotify : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatNotifyData Create()
	{
		return new CombatNotifyData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatNotifyData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatNotifyData(CombatNotifyData other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		switch (other.MessageCase)
		{
		case MessageOneofCase.CreateBulletNotify:
			CreateBulletNotify = other.CreateBulletNotify.Clone();
			break;
		case MessageOneofCase.DestroyBulletNotify:
			DestroyBulletNotify = other.DestroyBulletNotify.Clone();
			break;
		case MessageOneofCase.DamageExecuteNotify:
			DamageExecuteNotify = other.DamageExecuteNotify.Clone();
			break;
		case MessageOneofCase.ApplyGameplayEffectNotify:
			ApplyGameplayEffectNotify = other.ApplyGameplayEffectNotify.Clone();
			break;
		case MessageOneofCase.RemoveGameplayEffectNotify:
			RemoveGameplayEffectNotify = other.RemoveGameplayEffectNotify.Clone();
			break;
		case MessageOneofCase.HitNotify:
			HitNotify = other.HitNotify.Clone();
			break;
		case MessageOneofCase.SkillNotify:
			SkillNotify = other.SkillNotify.Clone();
			break;
		case MessageOneofCase.UseSkillNotify:
			UseSkillNotify = other.UseSkillNotify.Clone();
			break;
		case MessageOneofCase.EndSkillNotify:
			EndSkillNotify = other.EndSkillNotify.Clone();
			break;
		case MessageOneofCase.EntityLoadCompleteNotify:
			EntityLoadCompleteNotify = other.EntityLoadCompleteNotify.Clone();
			break;
		case MessageOneofCase.PartUpdateNotify:
			PartUpdateNotify = other.PartUpdateNotify.Clone();
			break;
		case MessageOneofCase.PartComponentInitNotify:
			PartComponentInitNotify = other.PartComponentInitNotify.Clone();
			break;
		case MessageOneofCase.MaterialNotify:
			MaterialNotify = other.MaterialNotify.Clone();
			break;
		case MessageOneofCase.GameplayCueNotify:
			GameplayCueNotify = other.GameplayCueNotify.Clone();
			break;
		case MessageOneofCase.EntityIsVisibleNotify:
			EntityIsVisibleNotify = other.EntityIsVisibleNotify.Clone();
			break;
		case MessageOneofCase.SwitchCharacterStateNotify:
			SwitchCharacterStateNotify = other.SwitchCharacterStateNotify.Clone();
			break;
		case MessageOneofCase.PlayerRebackSceneNotify:
			PlayerRebackSceneNotify = other.PlayerRebackSceneNotify.Clone();
			break;
		case MessageOneofCase.LogicStateInitNotify:
			LogicStateInitNotify = other.LogicStateInitNotify.Clone();
			break;
		case MessageOneofCase.SwitchLogicStateNotify:
			SwitchLogicStateNotify = other.SwitchLogicStateNotify.Clone();
			break;
		case MessageOneofCase.AttributeChangedNotify:
			AttributeChangedNotify = other.AttributeChangedNotify.Clone();
			break;
		case MessageOneofCase.AnimationStateChangedNotify:
			AnimationStateChangedNotify = other.AnimationStateChangedNotify.Clone();
			break;
		case MessageOneofCase.AnimationStateInitNotify:
			AnimationStateInitNotify = other.AnimationStateInitNotify.Clone();
			break;
		case MessageOneofCase.ModifyBulletParamsNotify:
			ModifyBulletParamsNotify = other.ModifyBulletParamsNotify.Clone();
			break;
		case MessageOneofCase.DrownNotify:
			DrownNotify = other.DrownNotify.Clone();
			break;
		case MessageOneofCase.OrderApplyBuffNotify:
			OrderApplyBuffNotify = other.OrderApplyBuffNotify.Clone();
			break;
		case MessageOneofCase.OrderRemoveBuffNotify:
			OrderRemoveBuffNotify = other.OrderRemoveBuffNotify.Clone();
			break;
		case MessageOneofCase.ActivateBuffNotify:
			ActivateBuffNotify = other.ActivateBuffNotify.Clone();
			break;
		case MessageOneofCase.OrderRemoveBuffByTagsNotify:
			OrderRemoveBuffByTagsNotify = other.OrderRemoveBuffByTagsNotify.Clone();
			break;
		case MessageOneofCase.AiInformationNotify:
			AiInformationNotify = other.AiInformationNotify.Clone();
			break;
		case MessageOneofCase.BattleStateChangeNotify:
			BattleStateChangeNotify = other.BattleStateChangeNotify.Clone();
			break;
		case MessageOneofCase.AnimationGameplayTagNotify:
			AnimationGameplayTagNotify = other.AnimationGameplayTagNotify.Clone();
			break;
		case MessageOneofCase.BoneVisibleChangeNotify:
			BoneVisibleChangeNotify = other.BoneVisibleChangeNotify.Clone();
			break;
		case MessageOneofCase.AiBlackboardCdNotify:
			AiBlackboardCdNotify = other.AiBlackboardCdNotify.Clone();
			break;
		case MessageOneofCase.CaughtNotify:
			CaughtNotify = other.CaughtNotify.Clone();
			break;
		case MessageOneofCase.EntityStaticHookMoveNotify:
			EntityStaticHookMoveNotify = other.EntityStaticHookMoveNotify.Clone();
			break;
		case MessageOneofCase.ChangeStateNotify:
			ChangeStateNotify = other.ChangeStateNotify.Clone();
			break;
		case MessageOneofCase.ChangeStateConfirmNotify:
			ChangeStateConfirmNotify = other.ChangeStateConfirmNotify.Clone();
			break;
		case MessageOneofCase.BuffStackCountNotify:
			BuffStackCountNotify = other.BuffStackCountNotify.Clone();
			break;
		case MessageOneofCase.MontagePlayNotify:
			MontagePlayNotify = other.MontagePlayNotify.Clone();
			break;
		case MessageOneofCase.ANStartNotify:
			ANStartNotify = other.ANStartNotify.Clone();
			break;
		case MessageOneofCase.FsmResetNotify:
			FsmResetNotify = other.FsmResetNotify.Clone();
			break;
		case MessageOneofCase.DamageRecordNotify:
			DamageRecordNotify = other.DamageRecordNotify.Clone();
			break;
		case MessageOneofCase.AiHateNotify:
			AiHateNotify = other.AiHateNotify.Clone();
			break;
		case MessageOneofCase.FsmBlackboardNotify:
			FsmBlackboardNotify = other.FsmBlackboardNotify.Clone();
			break;
		case MessageOneofCase.CharacterBattleStateChangeNotify:
			CharacterBattleStateChangeNotify = other.CharacterBattleStateChangeNotify.Clone();
			break;
		case MessageOneofCase.ApplyBuffS2CRequestNotify:
			ApplyBuffS2CRequestNotify = other.ApplyBuffS2CRequestNotify.Clone();
			break;
		case MessageOneofCase.RemoveBuffS2CRequestNotify:
			RemoveBuffS2CRequestNotify = other.RemoveBuffS2CRequestNotify.Clone();
			break;
		case MessageOneofCase.ActorVisibleNotify:
			ActorVisibleNotify = other.ActorVisibleNotify.Clone();
			break;
		case MessageOneofCase.RecoverPropChangedNotify:
			RecoverPropChangedNotify = other.RecoverPropChangedNotify.Clone();
			break;
		case MessageOneofCase.RemoveBuffByIdS2CRequestNotify:
			RemoveBuffByIdS2CRequestNotify = other.RemoveBuffByIdS2CRequestNotify.Clone();
			break;
		case MessageOneofCase.ShieldUpdateNotify:
			ShieldUpdateNotify = other.ShieldUpdateNotify.Clone();
			break;
		case MessageOneofCase.PlayerBattleStateChangeNotify:
			PlayerBattleStateChangeNotify = other.PlayerBattleStateChangeNotify.Clone();
			break;
		case MessageOneofCase.FsmCustomBlackboardNotify:
			FsmCustomBlackboardNotify = other.FsmCustomBlackboardNotify.Clone();
			break;
		case MessageOneofCase.PassiveSkillAddNotify:
			PassiveSkillAddNotify = other.PassiveSkillAddNotify.Clone();
			break;
		case MessageOneofCase.PassiveSkillRemoveNotify:
			PassiveSkillRemoveNotify = other.PassiveSkillRemoveNotify.Clone();
			break;
		case MessageOneofCase.ExecuteQteNotify:
			ExecuteQteNotify = other.ExecuteQteNotify.Clone();
			break;
		case MessageOneofCase.ModifyEntityCampNotify:
			ModifyEntityCampNotify = other.ModifyEntityCampNotify.Clone();
			break;
		case MessageOneofCase.AddCombineEntitiesRelationNotify:
			AddCombineEntitiesRelationNotify = other.AddCombineEntitiesRelationNotify.Clone();
			break;
		case MessageOneofCase.RemoveCombineRelationNotify:
			RemoveCombineRelationNotify = other.RemoveCombineRelationNotify.Clone();
			break;
		case MessageOneofCase.TestDamageRecordNotify:
			TestDamageRecordNotify = other.TestDamageRecordNotify.Clone();
			break;
		case MessageOneofCase.BuffDurationNotify:
			BuffDurationNotify = other.BuffDurationNotify.Clone();
			break;
		case MessageOneofCase.EntityLivingStatusNotify:
			EntityLivingStatusNotify = other.EntityLivingStatusNotify.Clone();
			break;
		case MessageOneofCase.NewLinkNotify:
			NewLinkNotify = other.NewLinkNotify.Clone();
			break;
		case MessageOneofCase.ApplyBuffFailedNotify:
			ApplyBuffFailedNotify = other.ApplyBuffFailedNotify.Clone();
			break;
		case MessageOneofCase.PackAnimChangedNotify:
			PackAnimChangedNotify = other.PackAnimChangedNotify.Clone();
			break;
		case MessageOneofCase.VisionTriggerNotify:
			VisionTriggerNotify = other.VisionTriggerNotify.Clone();
			break;
		case MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify:
			RemoveBuffByServerIdS2CRequestNotify = other.RemoveBuffByServerIdS2CRequestNotify.Clone();
			break;
		case MessageOneofCase.TransformBuffStackNotify:
			TransformBuffStackNotify = other.TransformBuffStackNotify.Clone();
			break;
		case MessageOneofCase.MotorSummonAndRideNotify:
			MotorSummonAndRideNotify = other.MotorSummonAndRideNotify.Clone();
			break;
		case MessageOneofCase.BulletPatternNotify:
			BulletPatternNotify = other.BulletPatternNotify.Clone();
			break;
		case MessageOneofCase.FsmMontageDurationNotify:
			FsmMontageDurationNotify = other.FsmMontageDurationNotify.Clone();
			break;
		case MessageOneofCase.CombatValNotify:
			CombatValNotify = other.CombatValNotify.Clone();
			break;
		case MessageOneofCase.CombatValDecayBeginNotify:
			CombatValDecayBeginNotify = other.CombatValDecayBeginNotify.Clone();
			break;
		case MessageOneofCase.SquadPropChangedNotify:
			SquadPropChangedNotify = other.SquadPropChangedNotify.Clone();
			break;
		case MessageOneofCase.DamageShowNotify:
			DamageShowNotify = other.DamageShowNotify.Clone();
			break;
		case MessageOneofCase.BuffRecordDamageInfoUpdateNotify:
			BuffRecordDamageInfoUpdateNotify = other.BuffRecordDamageInfoUpdateNotify.Clone();
			break;
		case MessageOneofCase.BuffRecordTotalInfoNotify:
			BuffRecordTotalInfoNotify = other.BuffRecordTotalInfoNotify.Clone();
			break;
		case MessageOneofCase.AiTakeControlNotify:
			AiTakeControlNotify = other.AiTakeControlNotify.Clone();
			break;
		case MessageOneofCase.ActivateLimitResourceNotify:
			ActivateLimitResourceNotify = other.ActivateLimitResourceNotify.Clone();
			break;
		case MessageOneofCase.BattleNetEventNotify:
			BattleNetEventNotify = other.BattleNetEventNotify.Clone();
			break;
		case MessageOneofCase.CombatDataMaxNotify:
			CombatDataMaxNotify = other.CombatDataMaxNotify.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatNotifyData Clone()
	{
		return new CombatNotifyData(this);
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
		return Equals(other as CombatNotifyData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatNotifyData other)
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
		if (!object.Equals(CreateBulletNotify, other.CreateBulletNotify))
		{
			return false;
		}
		if (!object.Equals(DestroyBulletNotify, other.DestroyBulletNotify))
		{
			return false;
		}
		if (!object.Equals(DamageExecuteNotify, other.DamageExecuteNotify))
		{
			return false;
		}
		if (!object.Equals(ApplyGameplayEffectNotify, other.ApplyGameplayEffectNotify))
		{
			return false;
		}
		if (!object.Equals(RemoveGameplayEffectNotify, other.RemoveGameplayEffectNotify))
		{
			return false;
		}
		if (!object.Equals(HitNotify, other.HitNotify))
		{
			return false;
		}
		if (!object.Equals(SkillNotify, other.SkillNotify))
		{
			return false;
		}
		if (!object.Equals(UseSkillNotify, other.UseSkillNotify))
		{
			return false;
		}
		if (!object.Equals(EndSkillNotify, other.EndSkillNotify))
		{
			return false;
		}
		if (!object.Equals(EntityLoadCompleteNotify, other.EntityLoadCompleteNotify))
		{
			return false;
		}
		if (!object.Equals(PartUpdateNotify, other.PartUpdateNotify))
		{
			return false;
		}
		if (!object.Equals(PartComponentInitNotify, other.PartComponentInitNotify))
		{
			return false;
		}
		if (!object.Equals(MaterialNotify, other.MaterialNotify))
		{
			return false;
		}
		if (!object.Equals(GameplayCueNotify, other.GameplayCueNotify))
		{
			return false;
		}
		if (!object.Equals(EntityIsVisibleNotify, other.EntityIsVisibleNotify))
		{
			return false;
		}
		if (!object.Equals(SwitchCharacterStateNotify, other.SwitchCharacterStateNotify))
		{
			return false;
		}
		if (!object.Equals(PlayerRebackSceneNotify, other.PlayerRebackSceneNotify))
		{
			return false;
		}
		if (!object.Equals(LogicStateInitNotify, other.LogicStateInitNotify))
		{
			return false;
		}
		if (!object.Equals(SwitchLogicStateNotify, other.SwitchLogicStateNotify))
		{
			return false;
		}
		if (!object.Equals(AttributeChangedNotify, other.AttributeChangedNotify))
		{
			return false;
		}
		if (!object.Equals(AnimationStateChangedNotify, other.AnimationStateChangedNotify))
		{
			return false;
		}
		if (!object.Equals(AnimationStateInitNotify, other.AnimationStateInitNotify))
		{
			return false;
		}
		if (!object.Equals(ModifyBulletParamsNotify, other.ModifyBulletParamsNotify))
		{
			return false;
		}
		if (!object.Equals(DrownNotify, other.DrownNotify))
		{
			return false;
		}
		if (!object.Equals(OrderApplyBuffNotify, other.OrderApplyBuffNotify))
		{
			return false;
		}
		if (!object.Equals(OrderRemoveBuffNotify, other.OrderRemoveBuffNotify))
		{
			return false;
		}
		if (!object.Equals(ActivateBuffNotify, other.ActivateBuffNotify))
		{
			return false;
		}
		if (!object.Equals(OrderRemoveBuffByTagsNotify, other.OrderRemoveBuffByTagsNotify))
		{
			return false;
		}
		if (!object.Equals(AiInformationNotify, other.AiInformationNotify))
		{
			return false;
		}
		if (!object.Equals(BattleStateChangeNotify, other.BattleStateChangeNotify))
		{
			return false;
		}
		if (!object.Equals(AnimationGameplayTagNotify, other.AnimationGameplayTagNotify))
		{
			return false;
		}
		if (!object.Equals(BoneVisibleChangeNotify, other.BoneVisibleChangeNotify))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardCdNotify, other.AiBlackboardCdNotify))
		{
			return false;
		}
		if (!object.Equals(CaughtNotify, other.CaughtNotify))
		{
			return false;
		}
		if (!object.Equals(EntityStaticHookMoveNotify, other.EntityStaticHookMoveNotify))
		{
			return false;
		}
		if (!object.Equals(ChangeStateNotify, other.ChangeStateNotify))
		{
			return false;
		}
		if (!object.Equals(ChangeStateConfirmNotify, other.ChangeStateConfirmNotify))
		{
			return false;
		}
		if (!object.Equals(BuffStackCountNotify, other.BuffStackCountNotify))
		{
			return false;
		}
		if (!object.Equals(MontagePlayNotify, other.MontagePlayNotify))
		{
			return false;
		}
		if (!object.Equals(ANStartNotify, other.ANStartNotify))
		{
			return false;
		}
		if (!object.Equals(FsmResetNotify, other.FsmResetNotify))
		{
			return false;
		}
		if (!object.Equals(DamageRecordNotify, other.DamageRecordNotify))
		{
			return false;
		}
		if (!object.Equals(AiHateNotify, other.AiHateNotify))
		{
			return false;
		}
		if (!object.Equals(FsmBlackboardNotify, other.FsmBlackboardNotify))
		{
			return false;
		}
		if (!object.Equals(CharacterBattleStateChangeNotify, other.CharacterBattleStateChangeNotify))
		{
			return false;
		}
		if (!object.Equals(ApplyBuffS2CRequestNotify, other.ApplyBuffS2CRequestNotify))
		{
			return false;
		}
		if (!object.Equals(RemoveBuffS2CRequestNotify, other.RemoveBuffS2CRequestNotify))
		{
			return false;
		}
		if (!object.Equals(ActorVisibleNotify, other.ActorVisibleNotify))
		{
			return false;
		}
		if (!object.Equals(RecoverPropChangedNotify, other.RecoverPropChangedNotify))
		{
			return false;
		}
		if (!object.Equals(RemoveBuffByIdS2CRequestNotify, other.RemoveBuffByIdS2CRequestNotify))
		{
			return false;
		}
		if (!object.Equals(ShieldUpdateNotify, other.ShieldUpdateNotify))
		{
			return false;
		}
		if (!object.Equals(PlayerBattleStateChangeNotify, other.PlayerBattleStateChangeNotify))
		{
			return false;
		}
		if (!object.Equals(FsmCustomBlackboardNotify, other.FsmCustomBlackboardNotify))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillAddNotify, other.PassiveSkillAddNotify))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillRemoveNotify, other.PassiveSkillRemoveNotify))
		{
			return false;
		}
		if (!object.Equals(ExecuteQteNotify, other.ExecuteQteNotify))
		{
			return false;
		}
		if (!object.Equals(ModifyEntityCampNotify, other.ModifyEntityCampNotify))
		{
			return false;
		}
		if (!object.Equals(AddCombineEntitiesRelationNotify, other.AddCombineEntitiesRelationNotify))
		{
			return false;
		}
		if (!object.Equals(RemoveCombineRelationNotify, other.RemoveCombineRelationNotify))
		{
			return false;
		}
		if (!object.Equals(TestDamageRecordNotify, other.TestDamageRecordNotify))
		{
			return false;
		}
		if (!object.Equals(BuffDurationNotify, other.BuffDurationNotify))
		{
			return false;
		}
		if (!object.Equals(EntityLivingStatusNotify, other.EntityLivingStatusNotify))
		{
			return false;
		}
		if (!object.Equals(NewLinkNotify, other.NewLinkNotify))
		{
			return false;
		}
		if (!object.Equals(ApplyBuffFailedNotify, other.ApplyBuffFailedNotify))
		{
			return false;
		}
		if (!object.Equals(PackAnimChangedNotify, other.PackAnimChangedNotify))
		{
			return false;
		}
		if (!object.Equals(VisionTriggerNotify, other.VisionTriggerNotify))
		{
			return false;
		}
		if (!object.Equals(RemoveBuffByServerIdS2CRequestNotify, other.RemoveBuffByServerIdS2CRequestNotify))
		{
			return false;
		}
		if (!object.Equals(TransformBuffStackNotify, other.TransformBuffStackNotify))
		{
			return false;
		}
		if (!object.Equals(MotorSummonAndRideNotify, other.MotorSummonAndRideNotify))
		{
			return false;
		}
		if (!object.Equals(BulletPatternNotify, other.BulletPatternNotify))
		{
			return false;
		}
		if (!object.Equals(FsmMontageDurationNotify, other.FsmMontageDurationNotify))
		{
			return false;
		}
		if (!object.Equals(CombatValNotify, other.CombatValNotify))
		{
			return false;
		}
		if (!object.Equals(CombatValDecayBeginNotify, other.CombatValDecayBeginNotify))
		{
			return false;
		}
		if (!object.Equals(SquadPropChangedNotify, other.SquadPropChangedNotify))
		{
			return false;
		}
		if (!object.Equals(DamageShowNotify, other.DamageShowNotify))
		{
			return false;
		}
		if (!object.Equals(BuffRecordDamageInfoUpdateNotify, other.BuffRecordDamageInfoUpdateNotify))
		{
			return false;
		}
		if (!object.Equals(BuffRecordTotalInfoNotify, other.BuffRecordTotalInfoNotify))
		{
			return false;
		}
		if (!object.Equals(AiTakeControlNotify, other.AiTakeControlNotify))
		{
			return false;
		}
		if (!object.Equals(ActivateLimitResourceNotify, other.ActivateLimitResourceNotify))
		{
			return false;
		}
		if (!object.Equals(BattleNetEventNotify, other.BattleNetEventNotify))
		{
			return false;
		}
		if (!object.Equals(CombatDataMaxNotify, other.CombatDataMaxNotify))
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
		if (messageCase_ == MessageOneofCase.CreateBulletNotify)
		{
			num ^= CreateBulletNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletNotify)
		{
			num ^= DestroyBulletNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteNotify)
		{
			num ^= DamageExecuteNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectNotify)
		{
			num ^= ApplyGameplayEffectNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectNotify)
		{
			num ^= RemoveGameplayEffectNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.HitNotify)
		{
			num ^= HitNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SkillNotify)
		{
			num ^= SkillNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.UseSkillNotify)
		{
			num ^= UseSkillNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EndSkillNotify)
		{
			num ^= EndSkillNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityLoadCompleteNotify)
		{
			num ^= EntityLoadCompleteNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PartUpdateNotify)
		{
			num ^= PartUpdateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PartComponentInitNotify)
		{
			num ^= PartComponentInitNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MaterialNotify)
		{
			num ^= MaterialNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayCueNotify)
		{
			num ^= GameplayCueNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleNotify)
		{
			num ^= EntityIsVisibleNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateNotify)
		{
			num ^= SwitchCharacterStateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PlayerRebackSceneNotify)
		{
			num ^= PlayerRebackSceneNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitNotify)
		{
			num ^= LogicStateInitNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateNotify)
		{
			num ^= SwitchLogicStateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AttributeChangedNotify)
		{
			num ^= AttributeChangedNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedNotify)
		{
			num ^= AnimationStateChangedNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitNotify)
		{
			num ^= AnimationStateInitNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsNotify)
		{
			num ^= ModifyBulletParamsNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownNotify)
		{
			num ^= DrownNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffNotify)
		{
			num ^= OrderApplyBuffNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffNotify)
		{
			num ^= OrderRemoveBuffNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffNotify)
		{
			num ^= ActivateBuffNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsNotify)
		{
			num ^= OrderRemoveBuffByTagsNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiInformationNotify)
		{
			num ^= AiInformationNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeNotify)
		{
			num ^= BattleStateChangeNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagNotify)
		{
			num ^= AnimationGameplayTagNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeNotify)
		{
			num ^= BoneVisibleChangeNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdNotify)
		{
			num ^= AiBlackboardCdNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CaughtNotify)
		{
			num ^= CaughtNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveNotify)
		{
			num ^= EntityStaticHookMoveNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateNotify)
		{
			num ^= ChangeStateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmNotify)
		{
			num ^= ChangeStateConfirmNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountNotify)
		{
			num ^= BuffStackCountNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MontagePlayNotify)
		{
			num ^= MontagePlayNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ANStartNotify)
		{
			num ^= ANStartNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmResetNotify)
		{
			num ^= FsmResetNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DamageRecordNotify)
		{
			num ^= DamageRecordNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiHateNotify)
		{
			num ^= AiHateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmBlackboardNotify)
		{
			num ^= FsmBlackboardNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CharacterBattleStateChangeNotify)
		{
			num ^= CharacterBattleStateChangeNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ApplyBuffS2CRequestNotify)
		{
			num ^= ApplyBuffS2CRequestNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffS2CRequestNotify)
		{
			num ^= RemoveBuffS2CRequestNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleNotify)
		{
			num ^= ActorVisibleNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RecoverPropChangedNotify)
		{
			num ^= RecoverPropChangedNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CRequestNotify)
		{
			num ^= RemoveBuffByIdS2CRequestNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ShieldUpdateNotify)
		{
			num ^= ShieldUpdateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PlayerBattleStateChangeNotify)
		{
			num ^= PlayerBattleStateChangeNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmCustomBlackboardNotify)
		{
			num ^= FsmCustomBlackboardNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddNotify)
		{
			num ^= PassiveSkillAddNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveNotify)
		{
			num ^= PassiveSkillRemoveNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteNotify)
		{
			num ^= ExecuteQteNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ModifyEntityCampNotify)
		{
			num ^= ModifyEntityCampNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AddCombineEntitiesRelationNotify)
		{
			num ^= AddCombineEntitiesRelationNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveCombineRelationNotify)
		{
			num ^= RemoveCombineRelationNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.TestDamageRecordNotify)
		{
			num ^= TestDamageRecordNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffDurationNotify)
		{
			num ^= BuffDurationNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityLivingStatusNotify)
		{
			num ^= EntityLivingStatusNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.NewLinkNotify)
		{
			num ^= NewLinkNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ApplyBuffFailedNotify)
		{
			num ^= ApplyBuffFailedNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PackAnimChangedNotify)
		{
			num ^= PackAnimChangedNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.VisionTriggerNotify)
		{
			num ^= VisionTriggerNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify)
		{
			num ^= RemoveBuffByServerIdS2CRequestNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.TransformBuffStackNotify)
		{
			num ^= TransformBuffStackNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MotorSummonAndRideNotify)
		{
			num ^= MotorSummonAndRideNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BulletPatternNotify)
		{
			num ^= BulletPatternNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmMontageDurationNotify)
		{
			num ^= FsmMontageDurationNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombatValNotify)
		{
			num ^= CombatValNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombatValDecayBeginNotify)
		{
			num ^= CombatValDecayBeginNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SquadPropChangedNotify)
		{
			num ^= SquadPropChangedNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DamageShowNotify)
		{
			num ^= DamageShowNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffRecordDamageInfoUpdateNotify)
		{
			num ^= BuffRecordDamageInfoUpdateNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffRecordTotalInfoNotify)
		{
			num ^= BuffRecordTotalInfoNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiTakeControlNotify)
		{
			num ^= AiTakeControlNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActivateLimitResourceNotify)
		{
			num ^= ActivateLimitResourceNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BattleNetEventNotify)
		{
			num ^= BattleNetEventNotify.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombatDataMaxNotify)
		{
			num ^= CombatDataMaxNotify.GetHashCode();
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
		if (messageCase_ == MessageOneofCase.CreateBulletNotify)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)CreateBulletNotify);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletNotify)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)DestroyBulletNotify);
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteNotify)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)DamageExecuteNotify);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectNotify)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ApplyGameplayEffectNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectNotify)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RemoveGameplayEffectNotify);
		}
		if (messageCase_ == MessageOneofCase.HitNotify)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)HitNotify);
		}
		if (messageCase_ == MessageOneofCase.SkillNotify)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)SkillNotify);
		}
		if (messageCase_ == MessageOneofCase.UseSkillNotify)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)UseSkillNotify);
		}
		if (messageCase_ == MessageOneofCase.EndSkillNotify)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)EndSkillNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityLoadCompleteNotify)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)EntityLoadCompleteNotify);
		}
		if (messageCase_ == MessageOneofCase.PartUpdateNotify)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)PartUpdateNotify);
		}
		if (messageCase_ == MessageOneofCase.PartComponentInitNotify)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)PartComponentInitNotify);
		}
		if (messageCase_ == MessageOneofCase.MaterialNotify)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)MaterialNotify);
		}
		if (messageCase_ == MessageOneofCase.GameplayCueNotify)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)GameplayCueNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleNotify)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)EntityIsVisibleNotify);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateNotify)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchCharacterStateNotify);
		}
		if (messageCase_ == MessageOneofCase.PlayerRebackSceneNotify)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)PlayerRebackSceneNotify);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitNotify)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)LogicStateInitNotify);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateNotify)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchLogicStateNotify);
		}
		if (messageCase_ == MessageOneofCase.AttributeChangedNotify)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)AttributeChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedNotify)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitNotify)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateInitNotify);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsNotify)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)ModifyBulletParamsNotify);
		}
		if (messageCase_ == MessageOneofCase.DrownNotify)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)DrownNotify);
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffNotify)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)OrderApplyBuffNotify);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffNotify)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)OrderRemoveBuffNotify);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffNotify)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)ActivateBuffNotify);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsNotify)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)OrderRemoveBuffByTagsNotify);
		}
		if (messageCase_ == MessageOneofCase.AiInformationNotify)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)AiInformationNotify);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeNotify)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)BattleStateChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagNotify)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)AnimationGameplayTagNotify);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeNotify)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)BoneVisibleChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdNotify)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)AiBlackboardCdNotify);
		}
		if (messageCase_ == MessageOneofCase.CaughtNotify)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)CaughtNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveNotify)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)EntityStaticHookMoveNotify);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateNotify)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateNotify);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmNotify)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateConfirmNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountNotify)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)BuffStackCountNotify);
		}
		if (messageCase_ == MessageOneofCase.MontagePlayNotify)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteMessage((IMessage)(object)MontagePlayNotify);
		}
		if (messageCase_ == MessageOneofCase.ANStartNotify)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)ANStartNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmResetNotify)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)FsmResetNotify);
		}
		if (messageCase_ == MessageOneofCase.DamageRecordNotify)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)DamageRecordNotify);
		}
		if (messageCase_ == MessageOneofCase.AiHateNotify)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)AiHateNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmBlackboardNotify)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)FsmBlackboardNotify);
		}
		if (messageCase_ == MessageOneofCase.CharacterBattleStateChangeNotify)
		{
			output.WriteRawTag((byte)130, (byte)3);
			output.WriteMessage((IMessage)(object)CharacterBattleStateChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.ApplyBuffS2CRequestNotify)
		{
			output.WriteRawTag((byte)170, (byte)3);
			output.WriteMessage((IMessage)(object)ApplyBuffS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffS2CRequestNotify)
		{
			output.WriteRawTag((byte)178, (byte)3);
			output.WriteMessage((IMessage)(object)RemoveBuffS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleNotify)
		{
			output.WriteRawTag((byte)202, (byte)3);
			output.WriteMessage((IMessage)(object)ActorVisibleNotify);
		}
		if (messageCase_ == MessageOneofCase.RecoverPropChangedNotify)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)RecoverPropChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CRequestNotify)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)RemoveBuffByIdS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.ShieldUpdateNotify)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)ShieldUpdateNotify);
		}
		if (messageCase_ == MessageOneofCase.PlayerBattleStateChangeNotify)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)PlayerBattleStateChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmCustomBlackboardNotify)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)FsmCustomBlackboardNotify);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddNotify)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)PassiveSkillAddNotify);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveNotify)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)PassiveSkillRemoveNotify);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteNotify)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)ExecuteQteNotify);
		}
		if (messageCase_ == MessageOneofCase.ModifyEntityCampNotify)
		{
			output.WriteRawTag((byte)170, (byte)4);
			output.WriteMessage((IMessage)(object)ModifyEntityCampNotify);
		}
		if (messageCase_ == MessageOneofCase.AddCombineEntitiesRelationNotify)
		{
			output.WriteRawTag((byte)178, (byte)4);
			output.WriteMessage((IMessage)(object)AddCombineEntitiesRelationNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveCombineRelationNotify)
		{
			output.WriteRawTag((byte)186, (byte)4);
			output.WriteMessage((IMessage)(object)RemoveCombineRelationNotify);
		}
		if (messageCase_ == MessageOneofCase.TestDamageRecordNotify)
		{
			output.WriteRawTag((byte)194, (byte)4);
			output.WriteMessage((IMessage)(object)TestDamageRecordNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffDurationNotify)
		{
			output.WriteRawTag((byte)202, (byte)4);
			output.WriteMessage((IMessage)(object)BuffDurationNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityLivingStatusNotify)
		{
			output.WriteRawTag((byte)210, (byte)4);
			output.WriteMessage((IMessage)(object)EntityLivingStatusNotify);
		}
		if (messageCase_ == MessageOneofCase.NewLinkNotify)
		{
			output.WriteRawTag((byte)218, (byte)4);
			output.WriteMessage((IMessage)(object)NewLinkNotify);
		}
		if (messageCase_ == MessageOneofCase.ApplyBuffFailedNotify)
		{
			output.WriteRawTag((byte)226, (byte)4);
			output.WriteMessage((IMessage)(object)ApplyBuffFailedNotify);
		}
		if (messageCase_ == MessageOneofCase.PackAnimChangedNotify)
		{
			output.WriteRawTag((byte)234, (byte)4);
			output.WriteMessage((IMessage)(object)PackAnimChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.VisionTriggerNotify)
		{
			output.WriteRawTag((byte)242, (byte)4);
			output.WriteMessage((IMessage)(object)VisionTriggerNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify)
		{
			output.WriteRawTag((byte)250, (byte)4);
			output.WriteMessage((IMessage)(object)RemoveBuffByServerIdS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.TransformBuffStackNotify)
		{
			output.WriteRawTag((byte)130, (byte)5);
			output.WriteMessage((IMessage)(object)TransformBuffStackNotify);
		}
		if (messageCase_ == MessageOneofCase.MotorSummonAndRideNotify)
		{
			output.WriteRawTag((byte)138, (byte)5);
			output.WriteMessage((IMessage)(object)MotorSummonAndRideNotify);
		}
		if (messageCase_ == MessageOneofCase.BulletPatternNotify)
		{
			output.WriteRawTag((byte)146, (byte)5);
			output.WriteMessage((IMessage)(object)BulletPatternNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmMontageDurationNotify)
		{
			output.WriteRawTag((byte)154, (byte)5);
			output.WriteMessage((IMessage)(object)FsmMontageDurationNotify);
		}
		if (messageCase_ == MessageOneofCase.CombatValNotify)
		{
			output.WriteRawTag((byte)170, (byte)5);
			output.WriteMessage((IMessage)(object)CombatValNotify);
		}
		if (messageCase_ == MessageOneofCase.CombatValDecayBeginNotify)
		{
			output.WriteRawTag((byte)178, (byte)5);
			output.WriteMessage((IMessage)(object)CombatValDecayBeginNotify);
		}
		if (messageCase_ == MessageOneofCase.SquadPropChangedNotify)
		{
			output.WriteRawTag((byte)186, (byte)5);
			output.WriteMessage((IMessage)(object)SquadPropChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.DamageShowNotify)
		{
			output.WriteRawTag((byte)194, (byte)5);
			output.WriteMessage((IMessage)(object)DamageShowNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffRecordDamageInfoUpdateNotify)
		{
			output.WriteRawTag((byte)202, (byte)5);
			output.WriteMessage((IMessage)(object)BuffRecordDamageInfoUpdateNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffRecordTotalInfoNotify)
		{
			output.WriteRawTag((byte)210, (byte)5);
			output.WriteMessage((IMessage)(object)BuffRecordTotalInfoNotify);
		}
		if (messageCase_ == MessageOneofCase.AiTakeControlNotify)
		{
			output.WriteRawTag((byte)218, (byte)5);
			output.WriteMessage((IMessage)(object)AiTakeControlNotify);
		}
		if (messageCase_ == MessageOneofCase.ActivateLimitResourceNotify)
		{
			output.WriteRawTag((byte)226, (byte)5);
			output.WriteMessage((IMessage)(object)ActivateLimitResourceNotify);
		}
		if (messageCase_ == MessageOneofCase.BattleNetEventNotify)
		{
			output.WriteRawTag((byte)234, (byte)5);
			output.WriteMessage((IMessage)(object)BattleNetEventNotify);
		}
		if (messageCase_ == MessageOneofCase.CombatDataMaxNotify)
		{
			output.WriteRawTag((byte)162, (byte)6);
			output.WriteMessage((IMessage)(object)CombatDataMaxNotify);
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
		if (messageCase_ == MessageOneofCase.CreateBulletNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CreateBulletNotify);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DestroyBulletNotify);
		}
		if (messageCase_ == MessageOneofCase.DamageExecuteNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageExecuteNotify);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyGameplayEffectNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveGameplayEffectNotify);
		}
		if (messageCase_ == MessageOneofCase.HitNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitNotify);
		}
		if (messageCase_ == MessageOneofCase.SkillNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillNotify);
		}
		if (messageCase_ == MessageOneofCase.UseSkillNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillNotify);
		}
		if (messageCase_ == MessageOneofCase.EndSkillNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndSkillNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityLoadCompleteNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityLoadCompleteNotify);
		}
		if (messageCase_ == MessageOneofCase.PartUpdateNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartUpdateNotify);
		}
		if (messageCase_ == MessageOneofCase.PartComponentInitNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartComponentInitNotify);
		}
		if (messageCase_ == MessageOneofCase.MaterialNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MaterialNotify);
		}
		if (messageCase_ == MessageOneofCase.GameplayCueNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayCueNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisibleNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityIsVisibleNotify);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStateNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchCharacterStateNotify);
		}
		if (messageCase_ == MessageOneofCase.PlayerRebackSceneNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerRebackSceneNotify);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LogicStateInitNotify);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStateNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchLogicStateNotify);
		}
		if (messageCase_ == MessageOneofCase.AttributeChangedNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttributeChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateInitNotify);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ModifyBulletParamsNotify);
		}
		if (messageCase_ == MessageOneofCase.DrownNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownNotify);
		}
		if (messageCase_ == MessageOneofCase.OrderApplyBuffNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderApplyBuffNotify);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderRemoveBuffNotify);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivateBuffNotify);
		}
		if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrderRemoveBuffByTagsNotify);
		}
		if (messageCase_ == MessageOneofCase.AiInformationNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiInformationNotify);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangeNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleStateChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationGameplayTagNotify);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangeNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoneVisibleChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardCdNotify);
		}
		if (messageCase_ == MessageOneofCase.CaughtNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CaughtNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMoveNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityStaticHookMoveNotify);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateNotify);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateConfirmNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffStackCountNotify);
		}
		if (messageCase_ == MessageOneofCase.MontagePlayNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MontagePlayNotify);
		}
		if (messageCase_ == MessageOneofCase.ANStartNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ANStartNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmResetNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmResetNotify);
		}
		if (messageCase_ == MessageOneofCase.DamageRecordNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageRecordNotify);
		}
		if (messageCase_ == MessageOneofCase.AiHateNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiHateNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmBlackboardNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmBlackboardNotify);
		}
		if (messageCase_ == MessageOneofCase.CharacterBattleStateChangeNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CharacterBattleStateChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.ApplyBuffS2CRequestNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyBuffS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffS2CRequestNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveBuffS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.ActorVisibleNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActorVisibleNotify);
		}
		if (messageCase_ == MessageOneofCase.RecoverPropChangedNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RecoverPropChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CRequestNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveBuffByIdS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.ShieldUpdateNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShieldUpdateNotify);
		}
		if (messageCase_ == MessageOneofCase.PlayerBattleStateChangeNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerBattleStateChangeNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmCustomBlackboardNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmCustomBlackboardNotify);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillAddNotify);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemoveNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillRemoveNotify);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQteNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExecuteQteNotify);
		}
		if (messageCase_ == MessageOneofCase.ModifyEntityCampNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ModifyEntityCampNotify);
		}
		if (messageCase_ == MessageOneofCase.AddCombineEntitiesRelationNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AddCombineEntitiesRelationNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveCombineRelationNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveCombineRelationNotify);
		}
		if (messageCase_ == MessageOneofCase.TestDamageRecordNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TestDamageRecordNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffDurationNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffDurationNotify);
		}
		if (messageCase_ == MessageOneofCase.EntityLivingStatusNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityLivingStatusNotify);
		}
		if (messageCase_ == MessageOneofCase.NewLinkNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewLinkNotify);
		}
		if (messageCase_ == MessageOneofCase.ApplyBuffFailedNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyBuffFailedNotify);
		}
		if (messageCase_ == MessageOneofCase.PackAnimChangedNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PackAnimChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.VisionTriggerNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VisionTriggerNotify);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveBuffByServerIdS2CRequestNotify);
		}
		if (messageCase_ == MessageOneofCase.TransformBuffStackNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransformBuffStackNotify);
		}
		if (messageCase_ == MessageOneofCase.MotorSummonAndRideNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorSummonAndRideNotify);
		}
		if (messageCase_ == MessageOneofCase.BulletPatternNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BulletPatternNotify);
		}
		if (messageCase_ == MessageOneofCase.FsmMontageDurationNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmMontageDurationNotify);
		}
		if (messageCase_ == MessageOneofCase.CombatValNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatValNotify);
		}
		if (messageCase_ == MessageOneofCase.CombatValDecayBeginNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatValDecayBeginNotify);
		}
		if (messageCase_ == MessageOneofCase.SquadPropChangedNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SquadPropChangedNotify);
		}
		if (messageCase_ == MessageOneofCase.DamageShowNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageShowNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffRecordDamageInfoUpdateNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffRecordDamageInfoUpdateNotify);
		}
		if (messageCase_ == MessageOneofCase.BuffRecordTotalInfoNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffRecordTotalInfoNotify);
		}
		if (messageCase_ == MessageOneofCase.AiTakeControlNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiTakeControlNotify);
		}
		if (messageCase_ == MessageOneofCase.ActivateLimitResourceNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivateLimitResourceNotify);
		}
		if (messageCase_ == MessageOneofCase.BattleNetEventNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleNetEventNotify);
		}
		if (messageCase_ == MessageOneofCase.CombatDataMaxNotify)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatDataMaxNotify);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatNotifyData other)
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
		switch (other.MessageCase)
		{
		case MessageOneofCase.CreateBulletNotify:
			if (CreateBulletNotify == null)
			{
				CreateBulletNotify = new CreateBulletNotify();
			}
			CreateBulletNotify.MergeFrom(other.CreateBulletNotify);
			break;
		case MessageOneofCase.DestroyBulletNotify:
			if (DestroyBulletNotify == null)
			{
				DestroyBulletNotify = new DestroyBulletNotify();
			}
			DestroyBulletNotify.MergeFrom(other.DestroyBulletNotify);
			break;
		case MessageOneofCase.DamageExecuteNotify:
			if (DamageExecuteNotify == null)
			{
				DamageExecuteNotify = new DamageExecuteNotify();
			}
			DamageExecuteNotify.MergeFrom(other.DamageExecuteNotify);
			break;
		case MessageOneofCase.ApplyGameplayEffectNotify:
			if (ApplyGameplayEffectNotify == null)
			{
				ApplyGameplayEffectNotify = new ApplyGameplayEffectNotify();
			}
			ApplyGameplayEffectNotify.MergeFrom(other.ApplyGameplayEffectNotify);
			break;
		case MessageOneofCase.RemoveGameplayEffectNotify:
			if (RemoveGameplayEffectNotify == null)
			{
				RemoveGameplayEffectNotify = new RemoveGameplayEffectNotify();
			}
			RemoveGameplayEffectNotify.MergeFrom(other.RemoveGameplayEffectNotify);
			break;
		case MessageOneofCase.HitNotify:
			if (HitNotify == null)
			{
				HitNotify = new HitNotify();
			}
			HitNotify.MergeFrom(other.HitNotify);
			break;
		case MessageOneofCase.SkillNotify:
			if (SkillNotify == null)
			{
				SkillNotify = new SkillNotify();
			}
			SkillNotify.MergeFrom(other.SkillNotify);
			break;
		case MessageOneofCase.UseSkillNotify:
			if (UseSkillNotify == null)
			{
				UseSkillNotify = new UseSkillNotify();
			}
			UseSkillNotify.MergeFrom(other.UseSkillNotify);
			break;
		case MessageOneofCase.EndSkillNotify:
			if (EndSkillNotify == null)
			{
				EndSkillNotify = new EndSkillNotify();
			}
			EndSkillNotify.MergeFrom(other.EndSkillNotify);
			break;
		case MessageOneofCase.EntityLoadCompleteNotify:
			if (EntityLoadCompleteNotify == null)
			{
				EntityLoadCompleteNotify = new EntityLoadCompleteNotify();
			}
			EntityLoadCompleteNotify.MergeFrom(other.EntityLoadCompleteNotify);
			break;
		case MessageOneofCase.PartUpdateNotify:
			if (PartUpdateNotify == null)
			{
				PartUpdateNotify = new PartUpdateNotify();
			}
			PartUpdateNotify.MergeFrom(other.PartUpdateNotify);
			break;
		case MessageOneofCase.PartComponentInitNotify:
			if (PartComponentInitNotify == null)
			{
				PartComponentInitNotify = new PartComponentInitNotify();
			}
			PartComponentInitNotify.MergeFrom(other.PartComponentInitNotify);
			break;
		case MessageOneofCase.MaterialNotify:
			if (MaterialNotify == null)
			{
				MaterialNotify = new MaterialNotify();
			}
			MaterialNotify.MergeFrom(other.MaterialNotify);
			break;
		case MessageOneofCase.GameplayCueNotify:
			if (GameplayCueNotify == null)
			{
				GameplayCueNotify = new GameplayCueNotify();
			}
			GameplayCueNotify.MergeFrom(other.GameplayCueNotify);
			break;
		case MessageOneofCase.EntityIsVisibleNotify:
			if (EntityIsVisibleNotify == null)
			{
				EntityIsVisibleNotify = new EntityIsVisibleNotify();
			}
			EntityIsVisibleNotify.MergeFrom(other.EntityIsVisibleNotify);
			break;
		case MessageOneofCase.SwitchCharacterStateNotify:
			if (SwitchCharacterStateNotify == null)
			{
				SwitchCharacterStateNotify = new SwitchCharacterStateNotify();
			}
			SwitchCharacterStateNotify.MergeFrom(other.SwitchCharacterStateNotify);
			break;
		case MessageOneofCase.PlayerRebackSceneNotify:
			if (PlayerRebackSceneNotify == null)
			{
				PlayerRebackSceneNotify = new PlayerRebackSceneNotify();
			}
			PlayerRebackSceneNotify.MergeFrom(other.PlayerRebackSceneNotify);
			break;
		case MessageOneofCase.LogicStateInitNotify:
			if (LogicStateInitNotify == null)
			{
				LogicStateInitNotify = new LogicStateInitNotify();
			}
			LogicStateInitNotify.MergeFrom(other.LogicStateInitNotify);
			break;
		case MessageOneofCase.SwitchLogicStateNotify:
			if (SwitchLogicStateNotify == null)
			{
				SwitchLogicStateNotify = new SwitchLogicStateNotify();
			}
			SwitchLogicStateNotify.MergeFrom(other.SwitchLogicStateNotify);
			break;
		case MessageOneofCase.AttributeChangedNotify:
			if (AttributeChangedNotify == null)
			{
				AttributeChangedNotify = new AttributeChangedNotify();
			}
			AttributeChangedNotify.MergeFrom(other.AttributeChangedNotify);
			break;
		case MessageOneofCase.AnimationStateChangedNotify:
			if (AnimationStateChangedNotify == null)
			{
				AnimationStateChangedNotify = new AnimationStateChangedNotify();
			}
			AnimationStateChangedNotify.MergeFrom(other.AnimationStateChangedNotify);
			break;
		case MessageOneofCase.AnimationStateInitNotify:
			if (AnimationStateInitNotify == null)
			{
				AnimationStateInitNotify = new AnimationStateInitNotify();
			}
			AnimationStateInitNotify.MergeFrom(other.AnimationStateInitNotify);
			break;
		case MessageOneofCase.ModifyBulletParamsNotify:
			if (ModifyBulletParamsNotify == null)
			{
				ModifyBulletParamsNotify = new ModifyBulletParamsNotify();
			}
			ModifyBulletParamsNotify.MergeFrom(other.ModifyBulletParamsNotify);
			break;
		case MessageOneofCase.DrownNotify:
			if (DrownNotify == null)
			{
				DrownNotify = new DrownNotify();
			}
			DrownNotify.MergeFrom(other.DrownNotify);
			break;
		case MessageOneofCase.OrderApplyBuffNotify:
			if (OrderApplyBuffNotify == null)
			{
				OrderApplyBuffNotify = new OrderApplyBuffNotify();
			}
			OrderApplyBuffNotify.MergeFrom(other.OrderApplyBuffNotify);
			break;
		case MessageOneofCase.OrderRemoveBuffNotify:
			if (OrderRemoveBuffNotify == null)
			{
				OrderRemoveBuffNotify = new OrderRemoveBuffNotify();
			}
			OrderRemoveBuffNotify.MergeFrom(other.OrderRemoveBuffNotify);
			break;
		case MessageOneofCase.ActivateBuffNotify:
			if (ActivateBuffNotify == null)
			{
				ActivateBuffNotify = new ActivateBuffNotify();
			}
			ActivateBuffNotify.MergeFrom(other.ActivateBuffNotify);
			break;
		case MessageOneofCase.OrderRemoveBuffByTagsNotify:
			if (OrderRemoveBuffByTagsNotify == null)
			{
				OrderRemoveBuffByTagsNotify = new OrderRemoveBuffByTagsNotify();
			}
			OrderRemoveBuffByTagsNotify.MergeFrom(other.OrderRemoveBuffByTagsNotify);
			break;
		case MessageOneofCase.AiInformationNotify:
			if (AiInformationNotify == null)
			{
				AiInformationNotify = new AiInformationNotify();
			}
			AiInformationNotify.MergeFrom(other.AiInformationNotify);
			break;
		case MessageOneofCase.BattleStateChangeNotify:
			if (BattleStateChangeNotify == null)
			{
				BattleStateChangeNotify = new BattleStateChangeNotify();
			}
			BattleStateChangeNotify.MergeFrom(other.BattleStateChangeNotify);
			break;
		case MessageOneofCase.AnimationGameplayTagNotify:
			if (AnimationGameplayTagNotify == null)
			{
				AnimationGameplayTagNotify = new AnimationGameplayTagNotify();
			}
			AnimationGameplayTagNotify.MergeFrom(other.AnimationGameplayTagNotify);
			break;
		case MessageOneofCase.BoneVisibleChangeNotify:
			if (BoneVisibleChangeNotify == null)
			{
				BoneVisibleChangeNotify = new BoneVisibleChangeNotify();
			}
			BoneVisibleChangeNotify.MergeFrom(other.BoneVisibleChangeNotify);
			break;
		case MessageOneofCase.AiBlackboardCdNotify:
			if (AiBlackboardCdNotify == null)
			{
				AiBlackboardCdNotify = new AiBlackboardCdNotify();
			}
			AiBlackboardCdNotify.MergeFrom(other.AiBlackboardCdNotify);
			break;
		case MessageOneofCase.CaughtNotify:
			if (CaughtNotify == null)
			{
				CaughtNotify = new CaughtNotify();
			}
			CaughtNotify.MergeFrom(other.CaughtNotify);
			break;
		case MessageOneofCase.EntityStaticHookMoveNotify:
			if (EntityStaticHookMoveNotify == null)
			{
				EntityStaticHookMoveNotify = new EntityStaticHookMoveNotify();
			}
			EntityStaticHookMoveNotify.MergeFrom(other.EntityStaticHookMoveNotify);
			break;
		case MessageOneofCase.ChangeStateNotify:
			if (ChangeStateNotify == null)
			{
				ChangeStateNotify = new ChangeStateNotify();
			}
			ChangeStateNotify.MergeFrom(other.ChangeStateNotify);
			break;
		case MessageOneofCase.ChangeStateConfirmNotify:
			if (ChangeStateConfirmNotify == null)
			{
				ChangeStateConfirmNotify = new ChangeStateConfirmNotify();
			}
			ChangeStateConfirmNotify.MergeFrom(other.ChangeStateConfirmNotify);
			break;
		case MessageOneofCase.BuffStackCountNotify:
			if (BuffStackCountNotify == null)
			{
				BuffStackCountNotify = new BuffStackCountNotify();
			}
			BuffStackCountNotify.MergeFrom(other.BuffStackCountNotify);
			break;
		case MessageOneofCase.MontagePlayNotify:
			if (MontagePlayNotify == null)
			{
				MontagePlayNotify = new MontagePlayNotify();
			}
			MontagePlayNotify.MergeFrom(other.MontagePlayNotify);
			break;
		case MessageOneofCase.ANStartNotify:
			if (ANStartNotify == null)
			{
				ANStartNotify = new ANStartNotify();
			}
			ANStartNotify.MergeFrom(other.ANStartNotify);
			break;
		case MessageOneofCase.FsmResetNotify:
			if (FsmResetNotify == null)
			{
				FsmResetNotify = new FsmResetNotify();
			}
			FsmResetNotify.MergeFrom(other.FsmResetNotify);
			break;
		case MessageOneofCase.DamageRecordNotify:
			if (DamageRecordNotify == null)
			{
				DamageRecordNotify = new DamageRecordNotify();
			}
			DamageRecordNotify.MergeFrom(other.DamageRecordNotify);
			break;
		case MessageOneofCase.AiHateNotify:
			if (AiHateNotify == null)
			{
				AiHateNotify = new AiHateNotify();
			}
			AiHateNotify.MergeFrom(other.AiHateNotify);
			break;
		case MessageOneofCase.FsmBlackboardNotify:
			if (FsmBlackboardNotify == null)
			{
				FsmBlackboardNotify = new FsmBlackboardNotify();
			}
			FsmBlackboardNotify.MergeFrom(other.FsmBlackboardNotify);
			break;
		case MessageOneofCase.CharacterBattleStateChangeNotify:
			if (CharacterBattleStateChangeNotify == null)
			{
				CharacterBattleStateChangeNotify = new CharacterBattleStateChangeNotify();
			}
			CharacterBattleStateChangeNotify.MergeFrom(other.CharacterBattleStateChangeNotify);
			break;
		case MessageOneofCase.ApplyBuffS2CRequestNotify:
			if (ApplyBuffS2CRequestNotify == null)
			{
				ApplyBuffS2CRequestNotify = new ApplyBuffS2cRequestNotify();
			}
			ApplyBuffS2CRequestNotify.MergeFrom(other.ApplyBuffS2CRequestNotify);
			break;
		case MessageOneofCase.RemoveBuffS2CRequestNotify:
			if (RemoveBuffS2CRequestNotify == null)
			{
				RemoveBuffS2CRequestNotify = new RemoveBuffS2cRequestNotify();
			}
			RemoveBuffS2CRequestNotify.MergeFrom(other.RemoveBuffS2CRequestNotify);
			break;
		case MessageOneofCase.ActorVisibleNotify:
			if (ActorVisibleNotify == null)
			{
				ActorVisibleNotify = new ActorVisibleNotify();
			}
			ActorVisibleNotify.MergeFrom(other.ActorVisibleNotify);
			break;
		case MessageOneofCase.RecoverPropChangedNotify:
			if (RecoverPropChangedNotify == null)
			{
				RecoverPropChangedNotify = new RecoverPropChangedNotify();
			}
			RecoverPropChangedNotify.MergeFrom(other.RecoverPropChangedNotify);
			break;
		case MessageOneofCase.RemoveBuffByIdS2CRequestNotify:
			if (RemoveBuffByIdS2CRequestNotify == null)
			{
				RemoveBuffByIdS2CRequestNotify = new RemoveBuffByIdS2cRequestNotify();
			}
			RemoveBuffByIdS2CRequestNotify.MergeFrom(other.RemoveBuffByIdS2CRequestNotify);
			break;
		case MessageOneofCase.ShieldUpdateNotify:
			if (ShieldUpdateNotify == null)
			{
				ShieldUpdateNotify = new ShieldUpdateNotify();
			}
			ShieldUpdateNotify.MergeFrom(other.ShieldUpdateNotify);
			break;
		case MessageOneofCase.PlayerBattleStateChangeNotify:
			if (PlayerBattleStateChangeNotify == null)
			{
				PlayerBattleStateChangeNotify = new PlayerBattleStateChangeNotify();
			}
			PlayerBattleStateChangeNotify.MergeFrom(other.PlayerBattleStateChangeNotify);
			break;
		case MessageOneofCase.FsmCustomBlackboardNotify:
			if (FsmCustomBlackboardNotify == null)
			{
				FsmCustomBlackboardNotify = new FsmCustomBlackboardNotify();
			}
			FsmCustomBlackboardNotify.MergeFrom(other.FsmCustomBlackboardNotify);
			break;
		case MessageOneofCase.PassiveSkillAddNotify:
			if (PassiveSkillAddNotify == null)
			{
				PassiveSkillAddNotify = new PassiveSkillAddNotify();
			}
			PassiveSkillAddNotify.MergeFrom(other.PassiveSkillAddNotify);
			break;
		case MessageOneofCase.PassiveSkillRemoveNotify:
			if (PassiveSkillRemoveNotify == null)
			{
				PassiveSkillRemoveNotify = new PassiveSkillRemoveNotify();
			}
			PassiveSkillRemoveNotify.MergeFrom(other.PassiveSkillRemoveNotify);
			break;
		case MessageOneofCase.ExecuteQteNotify:
			if (ExecuteQteNotify == null)
			{
				ExecuteQteNotify = new ExecuteQteNotify();
			}
			ExecuteQteNotify.MergeFrom(other.ExecuteQteNotify);
			break;
		case MessageOneofCase.ModifyEntityCampNotify:
			if (ModifyEntityCampNotify == null)
			{
				ModifyEntityCampNotify = new ModifyEntityCampNotify();
			}
			ModifyEntityCampNotify.MergeFrom(other.ModifyEntityCampNotify);
			break;
		case MessageOneofCase.AddCombineEntitiesRelationNotify:
			if (AddCombineEntitiesRelationNotify == null)
			{
				AddCombineEntitiesRelationNotify = new AddCombineEntitiesRelationNotify();
			}
			AddCombineEntitiesRelationNotify.MergeFrom(other.AddCombineEntitiesRelationNotify);
			break;
		case MessageOneofCase.RemoveCombineRelationNotify:
			if (RemoveCombineRelationNotify == null)
			{
				RemoveCombineRelationNotify = new RemoveCombineRelationNotify();
			}
			RemoveCombineRelationNotify.MergeFrom(other.RemoveCombineRelationNotify);
			break;
		case MessageOneofCase.TestDamageRecordNotify:
			if (TestDamageRecordNotify == null)
			{
				TestDamageRecordNotify = new TestDamageRecordNotify();
			}
			TestDamageRecordNotify.MergeFrom(other.TestDamageRecordNotify);
			break;
		case MessageOneofCase.BuffDurationNotify:
			if (BuffDurationNotify == null)
			{
				BuffDurationNotify = new BuffDurationNotify();
			}
			BuffDurationNotify.MergeFrom(other.BuffDurationNotify);
			break;
		case MessageOneofCase.EntityLivingStatusNotify:
			if (EntityLivingStatusNotify == null)
			{
				EntityLivingStatusNotify = new EntityLivingStatusNotify();
			}
			EntityLivingStatusNotify.MergeFrom(other.EntityLivingStatusNotify);
			break;
		case MessageOneofCase.NewLinkNotify:
			if (NewLinkNotify == null)
			{
				NewLinkNotify = new NewLinkNotify();
			}
			NewLinkNotify.MergeFrom(other.NewLinkNotify);
			break;
		case MessageOneofCase.ApplyBuffFailedNotify:
			if (ApplyBuffFailedNotify == null)
			{
				ApplyBuffFailedNotify = new ApplyBuffFailedNotify();
			}
			ApplyBuffFailedNotify.MergeFrom(other.ApplyBuffFailedNotify);
			break;
		case MessageOneofCase.PackAnimChangedNotify:
			if (PackAnimChangedNotify == null)
			{
				PackAnimChangedNotify = new PackAnimChangedNotify();
			}
			PackAnimChangedNotify.MergeFrom(other.PackAnimChangedNotify);
			break;
		case MessageOneofCase.VisionTriggerNotify:
			if (VisionTriggerNotify == null)
			{
				VisionTriggerNotify = new VisionTriggerNotify();
			}
			VisionTriggerNotify.MergeFrom(other.VisionTriggerNotify);
			break;
		case MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify:
			if (RemoveBuffByServerIdS2CRequestNotify == null)
			{
				RemoveBuffByServerIdS2CRequestNotify = new RemoveBuffByServerIdS2cRequestNotify();
			}
			RemoveBuffByServerIdS2CRequestNotify.MergeFrom(other.RemoveBuffByServerIdS2CRequestNotify);
			break;
		case MessageOneofCase.TransformBuffStackNotify:
			if (TransformBuffStackNotify == null)
			{
				TransformBuffStackNotify = new TransformBuffStackNotify();
			}
			TransformBuffStackNotify.MergeFrom(other.TransformBuffStackNotify);
			break;
		case MessageOneofCase.MotorSummonAndRideNotify:
			if (MotorSummonAndRideNotify == null)
			{
				MotorSummonAndRideNotify = new MotorSummonAndRideNotify();
			}
			MotorSummonAndRideNotify.MergeFrom(other.MotorSummonAndRideNotify);
			break;
		case MessageOneofCase.BulletPatternNotify:
			if (BulletPatternNotify == null)
			{
				BulletPatternNotify = new BulletPatternNotify();
			}
			BulletPatternNotify.MergeFrom(other.BulletPatternNotify);
			break;
		case MessageOneofCase.FsmMontageDurationNotify:
			if (FsmMontageDurationNotify == null)
			{
				FsmMontageDurationNotify = new FsmMontageDurationNotify();
			}
			FsmMontageDurationNotify.MergeFrom(other.FsmMontageDurationNotify);
			break;
		case MessageOneofCase.CombatValNotify:
			if (CombatValNotify == null)
			{
				CombatValNotify = new CombatValNotify();
			}
			CombatValNotify.MergeFrom(other.CombatValNotify);
			break;
		case MessageOneofCase.CombatValDecayBeginNotify:
			if (CombatValDecayBeginNotify == null)
			{
				CombatValDecayBeginNotify = new CombatValDecayBeginNotify();
			}
			CombatValDecayBeginNotify.MergeFrom(other.CombatValDecayBeginNotify);
			break;
		case MessageOneofCase.SquadPropChangedNotify:
			if (SquadPropChangedNotify == null)
			{
				SquadPropChangedNotify = new SquadPropChangedNotify();
			}
			SquadPropChangedNotify.MergeFrom(other.SquadPropChangedNotify);
			break;
		case MessageOneofCase.DamageShowNotify:
			if (DamageShowNotify == null)
			{
				DamageShowNotify = new DamageShowNotify();
			}
			DamageShowNotify.MergeFrom(other.DamageShowNotify);
			break;
		case MessageOneofCase.BuffRecordDamageInfoUpdateNotify:
			if (BuffRecordDamageInfoUpdateNotify == null)
			{
				BuffRecordDamageInfoUpdateNotify = new BuffRecordDamageInfoUpdateNotify();
			}
			BuffRecordDamageInfoUpdateNotify.MergeFrom(other.BuffRecordDamageInfoUpdateNotify);
			break;
		case MessageOneofCase.BuffRecordTotalInfoNotify:
			if (BuffRecordTotalInfoNotify == null)
			{
				BuffRecordTotalInfoNotify = new BuffRecordTotalInfoNotify();
			}
			BuffRecordTotalInfoNotify.MergeFrom(other.BuffRecordTotalInfoNotify);
			break;
		case MessageOneofCase.AiTakeControlNotify:
			if (AiTakeControlNotify == null)
			{
				AiTakeControlNotify = new AiTakeControlNotify();
			}
			AiTakeControlNotify.MergeFrom(other.AiTakeControlNotify);
			break;
		case MessageOneofCase.ActivateLimitResourceNotify:
			if (ActivateLimitResourceNotify == null)
			{
				ActivateLimitResourceNotify = new ActivateLimitResourceNotify();
			}
			ActivateLimitResourceNotify.MergeFrom(other.ActivateLimitResourceNotify);
			break;
		case MessageOneofCase.BattleNetEventNotify:
			if (BattleNetEventNotify == null)
			{
				BattleNetEventNotify = new BattleNetEventNotify();
			}
			BattleNetEventNotify.MergeFrom(other.BattleNetEventNotify);
			break;
		case MessageOneofCase.CombatDataMaxNotify:
			if (CombatDataMaxNotify == null)
			{
				CombatDataMaxNotify = new CombatDataMaxNotify();
			}
			CombatDataMaxNotify.MergeFrom(other.CombatDataMaxNotify);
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
			case 18u:
			{
				CreateBulletNotify createBulletNotify = new CreateBulletNotify();
				if (messageCase_ == MessageOneofCase.CreateBulletNotify)
				{
					createBulletNotify.MergeFrom(CreateBulletNotify);
				}
				input.ReadMessage((IMessage)(object)createBulletNotify);
				CreateBulletNotify = createBulletNotify;
				break;
			}
			case 26u:
			{
				DestroyBulletNotify destroyBulletNotify = new DestroyBulletNotify();
				if (messageCase_ == MessageOneofCase.DestroyBulletNotify)
				{
					destroyBulletNotify.MergeFrom(DestroyBulletNotify);
				}
				input.ReadMessage((IMessage)(object)destroyBulletNotify);
				DestroyBulletNotify = destroyBulletNotify;
				break;
			}
			case 34u:
			{
				DamageExecuteNotify damageExecuteNotify = new DamageExecuteNotify();
				if (messageCase_ == MessageOneofCase.DamageExecuteNotify)
				{
					damageExecuteNotify.MergeFrom(DamageExecuteNotify);
				}
				input.ReadMessage((IMessage)(object)damageExecuteNotify);
				DamageExecuteNotify = damageExecuteNotify;
				break;
			}
			case 42u:
			{
				ApplyGameplayEffectNotify applyGameplayEffectNotify = new ApplyGameplayEffectNotify();
				if (messageCase_ == MessageOneofCase.ApplyGameplayEffectNotify)
				{
					applyGameplayEffectNotify.MergeFrom(ApplyGameplayEffectNotify);
				}
				input.ReadMessage((IMessage)(object)applyGameplayEffectNotify);
				ApplyGameplayEffectNotify = applyGameplayEffectNotify;
				break;
			}
			case 50u:
			{
				RemoveGameplayEffectNotify removeGameplayEffectNotify = new RemoveGameplayEffectNotify();
				if (messageCase_ == MessageOneofCase.RemoveGameplayEffectNotify)
				{
					removeGameplayEffectNotify.MergeFrom(RemoveGameplayEffectNotify);
				}
				input.ReadMessage((IMessage)(object)removeGameplayEffectNotify);
				RemoveGameplayEffectNotify = removeGameplayEffectNotify;
				break;
			}
			case 58u:
			{
				HitNotify hitNotify = new HitNotify();
				if (messageCase_ == MessageOneofCase.HitNotify)
				{
					hitNotify.MergeFrom(HitNotify);
				}
				input.ReadMessage((IMessage)(object)hitNotify);
				HitNotify = hitNotify;
				break;
			}
			case 66u:
			{
				SkillNotify skillNotify = new SkillNotify();
				if (messageCase_ == MessageOneofCase.SkillNotify)
				{
					skillNotify.MergeFrom(SkillNotify);
				}
				input.ReadMessage((IMessage)(object)skillNotify);
				SkillNotify = skillNotify;
				break;
			}
			case 74u:
			{
				UseSkillNotify useSkillNotify = new UseSkillNotify();
				if (messageCase_ == MessageOneofCase.UseSkillNotify)
				{
					useSkillNotify.MergeFrom(UseSkillNotify);
				}
				input.ReadMessage((IMessage)(object)useSkillNotify);
				UseSkillNotify = useSkillNotify;
				break;
			}
			case 82u:
			{
				EndSkillNotify endSkillNotify = new EndSkillNotify();
				if (messageCase_ == MessageOneofCase.EndSkillNotify)
				{
					endSkillNotify.MergeFrom(EndSkillNotify);
				}
				input.ReadMessage((IMessage)(object)endSkillNotify);
				EndSkillNotify = endSkillNotify;
				break;
			}
			case 90u:
			{
				EntityLoadCompleteNotify entityLoadCompleteNotify = new EntityLoadCompleteNotify();
				if (messageCase_ == MessageOneofCase.EntityLoadCompleteNotify)
				{
					entityLoadCompleteNotify.MergeFrom(EntityLoadCompleteNotify);
				}
				input.ReadMessage((IMessage)(object)entityLoadCompleteNotify);
				EntityLoadCompleteNotify = entityLoadCompleteNotify;
				break;
			}
			case 98u:
			{
				PartUpdateNotify partUpdateNotify = new PartUpdateNotify();
				if (messageCase_ == MessageOneofCase.PartUpdateNotify)
				{
					partUpdateNotify.MergeFrom(PartUpdateNotify);
				}
				input.ReadMessage((IMessage)(object)partUpdateNotify);
				PartUpdateNotify = partUpdateNotify;
				break;
			}
			case 114u:
			{
				PartComponentInitNotify partComponentInitNotify = new PartComponentInitNotify();
				if (messageCase_ == MessageOneofCase.PartComponentInitNotify)
				{
					partComponentInitNotify.MergeFrom(PartComponentInitNotify);
				}
				input.ReadMessage((IMessage)(object)partComponentInitNotify);
				PartComponentInitNotify = partComponentInitNotify;
				break;
			}
			case 122u:
			{
				MaterialNotify materialNotify = new MaterialNotify();
				if (messageCase_ == MessageOneofCase.MaterialNotify)
				{
					materialNotify.MergeFrom(MaterialNotify);
				}
				input.ReadMessage((IMessage)(object)materialNotify);
				MaterialNotify = materialNotify;
				break;
			}
			case 130u:
			{
				GameplayCueNotify gameplayCueNotify = new GameplayCueNotify();
				if (messageCase_ == MessageOneofCase.GameplayCueNotify)
				{
					gameplayCueNotify.MergeFrom(GameplayCueNotify);
				}
				input.ReadMessage((IMessage)(object)gameplayCueNotify);
				GameplayCueNotify = gameplayCueNotify;
				break;
			}
			case 138u:
			{
				EntityIsVisibleNotify entityIsVisibleNotify = new EntityIsVisibleNotify();
				if (messageCase_ == MessageOneofCase.EntityIsVisibleNotify)
				{
					entityIsVisibleNotify.MergeFrom(EntityIsVisibleNotify);
				}
				input.ReadMessage((IMessage)(object)entityIsVisibleNotify);
				EntityIsVisibleNotify = entityIsVisibleNotify;
				break;
			}
			case 146u:
			{
				SwitchCharacterStateNotify switchCharacterStateNotify = new SwitchCharacterStateNotify();
				if (messageCase_ == MessageOneofCase.SwitchCharacterStateNotify)
				{
					switchCharacterStateNotify.MergeFrom(SwitchCharacterStateNotify);
				}
				input.ReadMessage((IMessage)(object)switchCharacterStateNotify);
				SwitchCharacterStateNotify = switchCharacterStateNotify;
				break;
			}
			case 154u:
			{
				PlayerRebackSceneNotify playerRebackSceneNotify = new PlayerRebackSceneNotify();
				if (messageCase_ == MessageOneofCase.PlayerRebackSceneNotify)
				{
					playerRebackSceneNotify.MergeFrom(PlayerRebackSceneNotify);
				}
				input.ReadMessage((IMessage)(object)playerRebackSceneNotify);
				PlayerRebackSceneNotify = playerRebackSceneNotify;
				break;
			}
			case 162u:
			{
				LogicStateInitNotify logicStateInitNotify = new LogicStateInitNotify();
				if (messageCase_ == MessageOneofCase.LogicStateInitNotify)
				{
					logicStateInitNotify.MergeFrom(LogicStateInitNotify);
				}
				input.ReadMessage((IMessage)(object)logicStateInitNotify);
				LogicStateInitNotify = logicStateInitNotify;
				break;
			}
			case 170u:
			{
				SwitchLogicStateNotify switchLogicStateNotify = new SwitchLogicStateNotify();
				if (messageCase_ == MessageOneofCase.SwitchLogicStateNotify)
				{
					switchLogicStateNotify.MergeFrom(SwitchLogicStateNotify);
				}
				input.ReadMessage((IMessage)(object)switchLogicStateNotify);
				SwitchLogicStateNotify = switchLogicStateNotify;
				break;
			}
			case 178u:
			{
				AttributeChangedNotify attributeChangedNotify = new AttributeChangedNotify();
				if (messageCase_ == MessageOneofCase.AttributeChangedNotify)
				{
					attributeChangedNotify.MergeFrom(AttributeChangedNotify);
				}
				input.ReadMessage((IMessage)(object)attributeChangedNotify);
				AttributeChangedNotify = attributeChangedNotify;
				break;
			}
			case 186u:
			{
				AnimationStateChangedNotify animationStateChangedNotify = new AnimationStateChangedNotify();
				if (messageCase_ == MessageOneofCase.AnimationStateChangedNotify)
				{
					animationStateChangedNotify.MergeFrom(AnimationStateChangedNotify);
				}
				input.ReadMessage((IMessage)(object)animationStateChangedNotify);
				AnimationStateChangedNotify = animationStateChangedNotify;
				break;
			}
			case 194u:
			{
				AnimationStateInitNotify animationStateInitNotify = new AnimationStateInitNotify();
				if (messageCase_ == MessageOneofCase.AnimationStateInitNotify)
				{
					animationStateInitNotify.MergeFrom(AnimationStateInitNotify);
				}
				input.ReadMessage((IMessage)(object)animationStateInitNotify);
				AnimationStateInitNotify = animationStateInitNotify;
				break;
			}
			case 202u:
			{
				ModifyBulletParamsNotify modifyBulletParamsNotify = new ModifyBulletParamsNotify();
				if (messageCase_ == MessageOneofCase.ModifyBulletParamsNotify)
				{
					modifyBulletParamsNotify.MergeFrom(ModifyBulletParamsNotify);
				}
				input.ReadMessage((IMessage)(object)modifyBulletParamsNotify);
				ModifyBulletParamsNotify = modifyBulletParamsNotify;
				break;
			}
			case 210u:
			{
				DrownNotify drownNotify = new DrownNotify();
				if (messageCase_ == MessageOneofCase.DrownNotify)
				{
					drownNotify.MergeFrom(DrownNotify);
				}
				input.ReadMessage((IMessage)(object)drownNotify);
				DrownNotify = drownNotify;
				break;
			}
			case 218u:
			{
				OrderApplyBuffNotify orderApplyBuffNotify = new OrderApplyBuffNotify();
				if (messageCase_ == MessageOneofCase.OrderApplyBuffNotify)
				{
					orderApplyBuffNotify.MergeFrom(OrderApplyBuffNotify);
				}
				input.ReadMessage((IMessage)(object)orderApplyBuffNotify);
				OrderApplyBuffNotify = orderApplyBuffNotify;
				break;
			}
			case 226u:
			{
				OrderRemoveBuffNotify orderRemoveBuffNotify = new OrderRemoveBuffNotify();
				if (messageCase_ == MessageOneofCase.OrderRemoveBuffNotify)
				{
					orderRemoveBuffNotify.MergeFrom(OrderRemoveBuffNotify);
				}
				input.ReadMessage((IMessage)(object)orderRemoveBuffNotify);
				OrderRemoveBuffNotify = orderRemoveBuffNotify;
				break;
			}
			case 234u:
			{
				ActivateBuffNotify activateBuffNotify = new ActivateBuffNotify();
				if (messageCase_ == MessageOneofCase.ActivateBuffNotify)
				{
					activateBuffNotify.MergeFrom(ActivateBuffNotify);
				}
				input.ReadMessage((IMessage)(object)activateBuffNotify);
				ActivateBuffNotify = activateBuffNotify;
				break;
			}
			case 242u:
			{
				OrderRemoveBuffByTagsNotify orderRemoveBuffByTagsNotify = new OrderRemoveBuffByTagsNotify();
				if (messageCase_ == MessageOneofCase.OrderRemoveBuffByTagsNotify)
				{
					orderRemoveBuffByTagsNotify.MergeFrom(OrderRemoveBuffByTagsNotify);
				}
				input.ReadMessage((IMessage)(object)orderRemoveBuffByTagsNotify);
				OrderRemoveBuffByTagsNotify = orderRemoveBuffByTagsNotify;
				break;
			}
			case 250u:
			{
				AiInformationNotify aiInformationNotify = new AiInformationNotify();
				if (messageCase_ == MessageOneofCase.AiInformationNotify)
				{
					aiInformationNotify.MergeFrom(AiInformationNotify);
				}
				input.ReadMessage((IMessage)(object)aiInformationNotify);
				AiInformationNotify = aiInformationNotify;
				break;
			}
			case 258u:
			{
				BattleStateChangeNotify battleStateChangeNotify = new BattleStateChangeNotify();
				if (messageCase_ == MessageOneofCase.BattleStateChangeNotify)
				{
					battleStateChangeNotify.MergeFrom(BattleStateChangeNotify);
				}
				input.ReadMessage((IMessage)(object)battleStateChangeNotify);
				BattleStateChangeNotify = battleStateChangeNotify;
				break;
			}
			case 266u:
			{
				AnimationGameplayTagNotify animationGameplayTagNotify = new AnimationGameplayTagNotify();
				if (messageCase_ == MessageOneofCase.AnimationGameplayTagNotify)
				{
					animationGameplayTagNotify.MergeFrom(AnimationGameplayTagNotify);
				}
				input.ReadMessage((IMessage)(object)animationGameplayTagNotify);
				AnimationGameplayTagNotify = animationGameplayTagNotify;
				break;
			}
			case 274u:
			{
				BoneVisibleChangeNotify boneVisibleChangeNotify = new BoneVisibleChangeNotify();
				if (messageCase_ == MessageOneofCase.BoneVisibleChangeNotify)
				{
					boneVisibleChangeNotify.MergeFrom(BoneVisibleChangeNotify);
				}
				input.ReadMessage((IMessage)(object)boneVisibleChangeNotify);
				BoneVisibleChangeNotify = boneVisibleChangeNotify;
				break;
			}
			case 282u:
			{
				AiBlackboardCdNotify aiBlackboardCdNotify = new AiBlackboardCdNotify();
				if (messageCase_ == MessageOneofCase.AiBlackboardCdNotify)
				{
					aiBlackboardCdNotify.MergeFrom(AiBlackboardCdNotify);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardCdNotify);
				AiBlackboardCdNotify = aiBlackboardCdNotify;
				break;
			}
			case 290u:
			{
				CaughtNotify caughtNotify = new CaughtNotify();
				if (messageCase_ == MessageOneofCase.CaughtNotify)
				{
					caughtNotify.MergeFrom(CaughtNotify);
				}
				input.ReadMessage((IMessage)(object)caughtNotify);
				CaughtNotify = caughtNotify;
				break;
			}
			case 298u:
			{
				EntityStaticHookMoveNotify entityStaticHookMoveNotify = new EntityStaticHookMoveNotify();
				if (messageCase_ == MessageOneofCase.EntityStaticHookMoveNotify)
				{
					entityStaticHookMoveNotify.MergeFrom(EntityStaticHookMoveNotify);
				}
				input.ReadMessage((IMessage)(object)entityStaticHookMoveNotify);
				EntityStaticHookMoveNotify = entityStaticHookMoveNotify;
				break;
			}
			case 306u:
			{
				ChangeStateNotify changeStateNotify = new ChangeStateNotify();
				if (messageCase_ == MessageOneofCase.ChangeStateNotify)
				{
					changeStateNotify.MergeFrom(ChangeStateNotify);
				}
				input.ReadMessage((IMessage)(object)changeStateNotify);
				ChangeStateNotify = changeStateNotify;
				break;
			}
			case 322u:
			{
				ChangeStateConfirmNotify changeStateConfirmNotify = new ChangeStateConfirmNotify();
				if (messageCase_ == MessageOneofCase.ChangeStateConfirmNotify)
				{
					changeStateConfirmNotify.MergeFrom(ChangeStateConfirmNotify);
				}
				input.ReadMessage((IMessage)(object)changeStateConfirmNotify);
				ChangeStateConfirmNotify = changeStateConfirmNotify;
				break;
			}
			case 330u:
			{
				BuffStackCountNotify buffStackCountNotify = new BuffStackCountNotify();
				if (messageCase_ == MessageOneofCase.BuffStackCountNotify)
				{
					buffStackCountNotify.MergeFrom(BuffStackCountNotify);
				}
				input.ReadMessage((IMessage)(object)buffStackCountNotify);
				BuffStackCountNotify = buffStackCountNotify;
				break;
			}
			case 338u:
			{
				MontagePlayNotify montagePlayNotify = new MontagePlayNotify();
				if (messageCase_ == MessageOneofCase.MontagePlayNotify)
				{
					montagePlayNotify.MergeFrom(MontagePlayNotify);
				}
				input.ReadMessage((IMessage)(object)montagePlayNotify);
				MontagePlayNotify = montagePlayNotify;
				break;
			}
			case 346u:
			{
				ANStartNotify aNStartNotify = new ANStartNotify();
				if (messageCase_ == MessageOneofCase.ANStartNotify)
				{
					aNStartNotify.MergeFrom(ANStartNotify);
				}
				input.ReadMessage((IMessage)(object)aNStartNotify);
				ANStartNotify = aNStartNotify;
				break;
			}
			case 354u:
			{
				FsmResetNotify fsmResetNotify = new FsmResetNotify();
				if (messageCase_ == MessageOneofCase.FsmResetNotify)
				{
					fsmResetNotify.MergeFrom(FsmResetNotify);
				}
				input.ReadMessage((IMessage)(object)fsmResetNotify);
				FsmResetNotify = fsmResetNotify;
				break;
			}
			case 362u:
			{
				DamageRecordNotify damageRecordNotify = new DamageRecordNotify();
				if (messageCase_ == MessageOneofCase.DamageRecordNotify)
				{
					damageRecordNotify.MergeFrom(DamageRecordNotify);
				}
				input.ReadMessage((IMessage)(object)damageRecordNotify);
				DamageRecordNotify = damageRecordNotify;
				break;
			}
			case 370u:
			{
				AiHateNotify aiHateNotify = new AiHateNotify();
				if (messageCase_ == MessageOneofCase.AiHateNotify)
				{
					aiHateNotify.MergeFrom(AiHateNotify);
				}
				input.ReadMessage((IMessage)(object)aiHateNotify);
				AiHateNotify = aiHateNotify;
				break;
			}
			case 378u:
			{
				FsmBlackboardNotify fsmBlackboardNotify = new FsmBlackboardNotify();
				if (messageCase_ == MessageOneofCase.FsmBlackboardNotify)
				{
					fsmBlackboardNotify.MergeFrom(FsmBlackboardNotify);
				}
				input.ReadMessage((IMessage)(object)fsmBlackboardNotify);
				FsmBlackboardNotify = fsmBlackboardNotify;
				break;
			}
			case 386u:
			{
				CharacterBattleStateChangeNotify characterBattleStateChangeNotify = new CharacterBattleStateChangeNotify();
				if (messageCase_ == MessageOneofCase.CharacterBattleStateChangeNotify)
				{
					characterBattleStateChangeNotify.MergeFrom(CharacterBattleStateChangeNotify);
				}
				input.ReadMessage((IMessage)(object)characterBattleStateChangeNotify);
				CharacterBattleStateChangeNotify = characterBattleStateChangeNotify;
				break;
			}
			case 426u:
			{
				ApplyBuffS2cRequestNotify applyBuffS2cRequestNotify = new ApplyBuffS2cRequestNotify();
				if (messageCase_ == MessageOneofCase.ApplyBuffS2CRequestNotify)
				{
					applyBuffS2cRequestNotify.MergeFrom(ApplyBuffS2CRequestNotify);
				}
				input.ReadMessage((IMessage)(object)applyBuffS2cRequestNotify);
				ApplyBuffS2CRequestNotify = applyBuffS2cRequestNotify;
				break;
			}
			case 434u:
			{
				RemoveBuffS2cRequestNotify removeBuffS2cRequestNotify = new RemoveBuffS2cRequestNotify();
				if (messageCase_ == MessageOneofCase.RemoveBuffS2CRequestNotify)
				{
					removeBuffS2cRequestNotify.MergeFrom(RemoveBuffS2CRequestNotify);
				}
				input.ReadMessage((IMessage)(object)removeBuffS2cRequestNotify);
				RemoveBuffS2CRequestNotify = removeBuffS2cRequestNotify;
				break;
			}
			case 458u:
			{
				ActorVisibleNotify actorVisibleNotify = new ActorVisibleNotify();
				if (messageCase_ == MessageOneofCase.ActorVisibleNotify)
				{
					actorVisibleNotify.MergeFrom(ActorVisibleNotify);
				}
				input.ReadMessage((IMessage)(object)actorVisibleNotify);
				ActorVisibleNotify = actorVisibleNotify;
				break;
			}
			case 466u:
			{
				RecoverPropChangedNotify recoverPropChangedNotify = new RecoverPropChangedNotify();
				if (messageCase_ == MessageOneofCase.RecoverPropChangedNotify)
				{
					recoverPropChangedNotify.MergeFrom(RecoverPropChangedNotify);
				}
				input.ReadMessage((IMessage)(object)recoverPropChangedNotify);
				RecoverPropChangedNotify = recoverPropChangedNotify;
				break;
			}
			case 474u:
			{
				RemoveBuffByIdS2cRequestNotify removeBuffByIdS2cRequestNotify = new RemoveBuffByIdS2cRequestNotify();
				if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CRequestNotify)
				{
					removeBuffByIdS2cRequestNotify.MergeFrom(RemoveBuffByIdS2CRequestNotify);
				}
				input.ReadMessage((IMessage)(object)removeBuffByIdS2cRequestNotify);
				RemoveBuffByIdS2CRequestNotify = removeBuffByIdS2cRequestNotify;
				break;
			}
			case 490u:
			{
				ShieldUpdateNotify shieldUpdateNotify = new ShieldUpdateNotify();
				if (messageCase_ == MessageOneofCase.ShieldUpdateNotify)
				{
					shieldUpdateNotify.MergeFrom(ShieldUpdateNotify);
				}
				input.ReadMessage((IMessage)(object)shieldUpdateNotify);
				ShieldUpdateNotify = shieldUpdateNotify;
				break;
			}
			case 498u:
			{
				PlayerBattleStateChangeNotify playerBattleStateChangeNotify = new PlayerBattleStateChangeNotify();
				if (messageCase_ == MessageOneofCase.PlayerBattleStateChangeNotify)
				{
					playerBattleStateChangeNotify.MergeFrom(PlayerBattleStateChangeNotify);
				}
				input.ReadMessage((IMessage)(object)playerBattleStateChangeNotify);
				PlayerBattleStateChangeNotify = playerBattleStateChangeNotify;
				break;
			}
			case 506u:
			{
				FsmCustomBlackboardNotify fsmCustomBlackboardNotify = new FsmCustomBlackboardNotify();
				if (messageCase_ == MessageOneofCase.FsmCustomBlackboardNotify)
				{
					fsmCustomBlackboardNotify.MergeFrom(FsmCustomBlackboardNotify);
				}
				input.ReadMessage((IMessage)(object)fsmCustomBlackboardNotify);
				FsmCustomBlackboardNotify = fsmCustomBlackboardNotify;
				break;
			}
			case 514u:
			{
				PassiveSkillAddNotify passiveSkillAddNotify = new PassiveSkillAddNotify();
				if (messageCase_ == MessageOneofCase.PassiveSkillAddNotify)
				{
					passiveSkillAddNotify.MergeFrom(PassiveSkillAddNotify);
				}
				input.ReadMessage((IMessage)(object)passiveSkillAddNotify);
				PassiveSkillAddNotify = passiveSkillAddNotify;
				break;
			}
			case 522u:
			{
				PassiveSkillRemoveNotify passiveSkillRemoveNotify = new PassiveSkillRemoveNotify();
				if (messageCase_ == MessageOneofCase.PassiveSkillRemoveNotify)
				{
					passiveSkillRemoveNotify.MergeFrom(PassiveSkillRemoveNotify);
				}
				input.ReadMessage((IMessage)(object)passiveSkillRemoveNotify);
				PassiveSkillRemoveNotify = passiveSkillRemoveNotify;
				break;
			}
			case 530u:
			{
				ExecuteQteNotify executeQteNotify = new ExecuteQteNotify();
				if (messageCase_ == MessageOneofCase.ExecuteQteNotify)
				{
					executeQteNotify.MergeFrom(ExecuteQteNotify);
				}
				input.ReadMessage((IMessage)(object)executeQteNotify);
				ExecuteQteNotify = executeQteNotify;
				break;
			}
			case 554u:
			{
				ModifyEntityCampNotify modifyEntityCampNotify = new ModifyEntityCampNotify();
				if (messageCase_ == MessageOneofCase.ModifyEntityCampNotify)
				{
					modifyEntityCampNotify.MergeFrom(ModifyEntityCampNotify);
				}
				input.ReadMessage((IMessage)(object)modifyEntityCampNotify);
				ModifyEntityCampNotify = modifyEntityCampNotify;
				break;
			}
			case 562u:
			{
				AddCombineEntitiesRelationNotify addCombineEntitiesRelationNotify = new AddCombineEntitiesRelationNotify();
				if (messageCase_ == MessageOneofCase.AddCombineEntitiesRelationNotify)
				{
					addCombineEntitiesRelationNotify.MergeFrom(AddCombineEntitiesRelationNotify);
				}
				input.ReadMessage((IMessage)(object)addCombineEntitiesRelationNotify);
				AddCombineEntitiesRelationNotify = addCombineEntitiesRelationNotify;
				break;
			}
			case 570u:
			{
				RemoveCombineRelationNotify removeCombineRelationNotify = new RemoveCombineRelationNotify();
				if (messageCase_ == MessageOneofCase.RemoveCombineRelationNotify)
				{
					removeCombineRelationNotify.MergeFrom(RemoveCombineRelationNotify);
				}
				input.ReadMessage((IMessage)(object)removeCombineRelationNotify);
				RemoveCombineRelationNotify = removeCombineRelationNotify;
				break;
			}
			case 578u:
			{
				TestDamageRecordNotify testDamageRecordNotify = new TestDamageRecordNotify();
				if (messageCase_ == MessageOneofCase.TestDamageRecordNotify)
				{
					testDamageRecordNotify.MergeFrom(TestDamageRecordNotify);
				}
				input.ReadMessage((IMessage)(object)testDamageRecordNotify);
				TestDamageRecordNotify = testDamageRecordNotify;
				break;
			}
			case 586u:
			{
				BuffDurationNotify buffDurationNotify = new BuffDurationNotify();
				if (messageCase_ == MessageOneofCase.BuffDurationNotify)
				{
					buffDurationNotify.MergeFrom(BuffDurationNotify);
				}
				input.ReadMessage((IMessage)(object)buffDurationNotify);
				BuffDurationNotify = buffDurationNotify;
				break;
			}
			case 594u:
			{
				EntityLivingStatusNotify entityLivingStatusNotify = new EntityLivingStatusNotify();
				if (messageCase_ == MessageOneofCase.EntityLivingStatusNotify)
				{
					entityLivingStatusNotify.MergeFrom(EntityLivingStatusNotify);
				}
				input.ReadMessage((IMessage)(object)entityLivingStatusNotify);
				EntityLivingStatusNotify = entityLivingStatusNotify;
				break;
			}
			case 602u:
			{
				NewLinkNotify newLinkNotify = new NewLinkNotify();
				if (messageCase_ == MessageOneofCase.NewLinkNotify)
				{
					newLinkNotify.MergeFrom(NewLinkNotify);
				}
				input.ReadMessage((IMessage)(object)newLinkNotify);
				NewLinkNotify = newLinkNotify;
				break;
			}
			case 610u:
			{
				ApplyBuffFailedNotify applyBuffFailedNotify = new ApplyBuffFailedNotify();
				if (messageCase_ == MessageOneofCase.ApplyBuffFailedNotify)
				{
					applyBuffFailedNotify.MergeFrom(ApplyBuffFailedNotify);
				}
				input.ReadMessage((IMessage)(object)applyBuffFailedNotify);
				ApplyBuffFailedNotify = applyBuffFailedNotify;
				break;
			}
			case 618u:
			{
				PackAnimChangedNotify packAnimChangedNotify = new PackAnimChangedNotify();
				if (messageCase_ == MessageOneofCase.PackAnimChangedNotify)
				{
					packAnimChangedNotify.MergeFrom(PackAnimChangedNotify);
				}
				input.ReadMessage((IMessage)(object)packAnimChangedNotify);
				PackAnimChangedNotify = packAnimChangedNotify;
				break;
			}
			case 626u:
			{
				VisionTriggerNotify visionTriggerNotify = new VisionTriggerNotify();
				if (messageCase_ == MessageOneofCase.VisionTriggerNotify)
				{
					visionTriggerNotify.MergeFrom(VisionTriggerNotify);
				}
				input.ReadMessage((IMessage)(object)visionTriggerNotify);
				VisionTriggerNotify = visionTriggerNotify;
				break;
			}
			case 634u:
			{
				RemoveBuffByServerIdS2cRequestNotify removeBuffByServerIdS2cRequestNotify = new RemoveBuffByServerIdS2cRequestNotify();
				if (messageCase_ == MessageOneofCase.RemoveBuffByServerIdS2CRequestNotify)
				{
					removeBuffByServerIdS2cRequestNotify.MergeFrom(RemoveBuffByServerIdS2CRequestNotify);
				}
				input.ReadMessage((IMessage)(object)removeBuffByServerIdS2cRequestNotify);
				RemoveBuffByServerIdS2CRequestNotify = removeBuffByServerIdS2cRequestNotify;
				break;
			}
			case 642u:
			{
				TransformBuffStackNotify transformBuffStackNotify = new TransformBuffStackNotify();
				if (messageCase_ == MessageOneofCase.TransformBuffStackNotify)
				{
					transformBuffStackNotify.MergeFrom(TransformBuffStackNotify);
				}
				input.ReadMessage((IMessage)(object)transformBuffStackNotify);
				TransformBuffStackNotify = transformBuffStackNotify;
				break;
			}
			case 650u:
			{
				MotorSummonAndRideNotify motorSummonAndRideNotify = new MotorSummonAndRideNotify();
				if (messageCase_ == MessageOneofCase.MotorSummonAndRideNotify)
				{
					motorSummonAndRideNotify.MergeFrom(MotorSummonAndRideNotify);
				}
				input.ReadMessage((IMessage)(object)motorSummonAndRideNotify);
				MotorSummonAndRideNotify = motorSummonAndRideNotify;
				break;
			}
			case 658u:
			{
				BulletPatternNotify bulletPatternNotify = new BulletPatternNotify();
				if (messageCase_ == MessageOneofCase.BulletPatternNotify)
				{
					bulletPatternNotify.MergeFrom(BulletPatternNotify);
				}
				input.ReadMessage((IMessage)(object)bulletPatternNotify);
				BulletPatternNotify = bulletPatternNotify;
				break;
			}
			case 666u:
			{
				FsmMontageDurationNotify fsmMontageDurationNotify = new FsmMontageDurationNotify();
				if (messageCase_ == MessageOneofCase.FsmMontageDurationNotify)
				{
					fsmMontageDurationNotify.MergeFrom(FsmMontageDurationNotify);
				}
				input.ReadMessage((IMessage)(object)fsmMontageDurationNotify);
				FsmMontageDurationNotify = fsmMontageDurationNotify;
				break;
			}
			case 682u:
			{
				CombatValNotify combatValNotify = new CombatValNotify();
				if (messageCase_ == MessageOneofCase.CombatValNotify)
				{
					combatValNotify.MergeFrom(CombatValNotify);
				}
				input.ReadMessage((IMessage)(object)combatValNotify);
				CombatValNotify = combatValNotify;
				break;
			}
			case 690u:
			{
				CombatValDecayBeginNotify combatValDecayBeginNotify = new CombatValDecayBeginNotify();
				if (messageCase_ == MessageOneofCase.CombatValDecayBeginNotify)
				{
					combatValDecayBeginNotify.MergeFrom(CombatValDecayBeginNotify);
				}
				input.ReadMessage((IMessage)(object)combatValDecayBeginNotify);
				CombatValDecayBeginNotify = combatValDecayBeginNotify;
				break;
			}
			case 698u:
			{
				SquadPropChangedNotify squadPropChangedNotify = new SquadPropChangedNotify();
				if (messageCase_ == MessageOneofCase.SquadPropChangedNotify)
				{
					squadPropChangedNotify.MergeFrom(SquadPropChangedNotify);
				}
				input.ReadMessage((IMessage)(object)squadPropChangedNotify);
				SquadPropChangedNotify = squadPropChangedNotify;
				break;
			}
			case 706u:
			{
				DamageShowNotify damageShowNotify = new DamageShowNotify();
				if (messageCase_ == MessageOneofCase.DamageShowNotify)
				{
					damageShowNotify.MergeFrom(DamageShowNotify);
				}
				input.ReadMessage((IMessage)(object)damageShowNotify);
				DamageShowNotify = damageShowNotify;
				break;
			}
			case 714u:
			{
				BuffRecordDamageInfoUpdateNotify buffRecordDamageInfoUpdateNotify = new BuffRecordDamageInfoUpdateNotify();
				if (messageCase_ == MessageOneofCase.BuffRecordDamageInfoUpdateNotify)
				{
					buffRecordDamageInfoUpdateNotify.MergeFrom(BuffRecordDamageInfoUpdateNotify);
				}
				input.ReadMessage((IMessage)(object)buffRecordDamageInfoUpdateNotify);
				BuffRecordDamageInfoUpdateNotify = buffRecordDamageInfoUpdateNotify;
				break;
			}
			case 722u:
			{
				BuffRecordTotalInfoNotify buffRecordTotalInfoNotify = new BuffRecordTotalInfoNotify();
				if (messageCase_ == MessageOneofCase.BuffRecordTotalInfoNotify)
				{
					buffRecordTotalInfoNotify.MergeFrom(BuffRecordTotalInfoNotify);
				}
				input.ReadMessage((IMessage)(object)buffRecordTotalInfoNotify);
				BuffRecordTotalInfoNotify = buffRecordTotalInfoNotify;
				break;
			}
			case 730u:
			{
				AiTakeControlNotify aiTakeControlNotify = new AiTakeControlNotify();
				if (messageCase_ == MessageOneofCase.AiTakeControlNotify)
				{
					aiTakeControlNotify.MergeFrom(AiTakeControlNotify);
				}
				input.ReadMessage((IMessage)(object)aiTakeControlNotify);
				AiTakeControlNotify = aiTakeControlNotify;
				break;
			}
			case 738u:
			{
				ActivateLimitResourceNotify activateLimitResourceNotify = new ActivateLimitResourceNotify();
				if (messageCase_ == MessageOneofCase.ActivateLimitResourceNotify)
				{
					activateLimitResourceNotify.MergeFrom(ActivateLimitResourceNotify);
				}
				input.ReadMessage((IMessage)(object)activateLimitResourceNotify);
				ActivateLimitResourceNotify = activateLimitResourceNotify;
				break;
			}
			case 746u:
			{
				BattleNetEventNotify battleNetEventNotify = new BattleNetEventNotify();
				if (messageCase_ == MessageOneofCase.BattleNetEventNotify)
				{
					battleNetEventNotify.MergeFrom(BattleNetEventNotify);
				}
				input.ReadMessage((IMessage)(object)battleNetEventNotify);
				BattleNetEventNotify = battleNetEventNotify;
				break;
			}
			case 802u:
			{
				CombatDataMaxNotify combatDataMaxNotify = new CombatDataMaxNotify();
				if (messageCase_ == MessageOneofCase.CombatDataMaxNotify)
				{
					combatDataMaxNotify.MergeFrom(CombatDataMaxNotify);
				}
				input.ReadMessage((IMessage)(object)combatDataMaxNotify);
				CombatDataMaxNotify = combatDataMaxNotify;
				break;
			}
			}
		}
	}
}
