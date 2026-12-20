using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.Ai;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatPushData : IMessage<CombatPushData>, IMessage, IEquatable<CombatPushData>, IDeepCloneable<CombatPushData>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		ApplyBuffS2CResponsePush = 4,
		RemoveBuffS2CResponsePush = 5,
		RemoveBuffByIdS2CResponsePush = 6,
		CreateBulletPush = 7,
		DestroyBulletPush = 8,
		ApplyGameplayEffectPush = 9,
		RemoveGameplayEffectPush = 10,
		HitEndPush = 11,
		EndSkillPush = 12,
		PartUpdatePush = 13,
		MaterialPush = 14,
		GameplayCuePush = 15,
		EntityIsVisiblePush = 16,
		SwitchCharacterStatePush = 17,
		LogicStateInitPush = 18,
		SwitchLogicStatePush = 19,
		AnimationStateChangedPush = 20,
		AnimationStateInitPush = 21,
		ModifyBulletParamsPush = 22,
		DrownPush = 23,
		ActivateBuffPush = 24,
		AiInformationPush = 25,
		ToughCalcExtraRatioChangePush = 26,
		BattleStateChangePush = 27,
		AnimationGameplayTagPush = 28,
		BoneVisibleChangePush = 29,
		AiBlackboardsPush = 30,
		AiBlackboardCdPush = 31,
		AiHatePush = 32,
		MonsterBoomPush = 33,
		CaughtPush = 34,
		EntityStaticHookMovePush = 35,
		ChangeStateConfirmPush = 36,
		BuffStackCountPush = 37,
		ANStartPush = 38,
		UseSkillFailPush = 39,
		EnterViewDirectionPush = 40,
		ExitViewDirectionPush = 41,
		PassiveSkillAddPush = 42,
		InterruptSkillInDelayPush = 43,
		TriggerExitSkillPush = 44,
		ActorVisiblePush = 45,
		BuffEffectPush = 46,
		RTimeStopPush = 47,
		DrownEndTeleportPush = 48,
		MonsterDrownPush = 49,
		PassiveSkillRemovePush = 50,
		RTimeStopInstPush = 51,
		FsmPlayMontagePush = 52,
		RTimeStopAnimPush = 53,
		GameplayTagPush = 54,
		ExecuteQtePush = 55,
		ClientCurrentRoleReportPush = 56,
		PlayEntityMontagePush = 57,
		BeforeHitPush = 58,
		NewLinkBurstPush = 59,
		RefreshBuffDurationPush = 60,
		RoleGoDownPush = 61,
		FsmConditionPassPush = 62,
		BuffEffectExecutePush = 63,
		VisionTriggerPush = 64,
		MotorIsEnablePush = 65,
		MotorSummonAndRidePush = 66,
		BulletPatternPush = 67,
		QuickHackRamVerifyPush = 68,
		QuickHackOpenPush = 69,
		DodgeInfoPush = 70,
		RoleTrialSceneRollbackPush = 72,
		AiTakeControlPush = 73,
		ActivateLimitResourcePush = 74,
		SwitchMechaModePush = 76,
		BattleNetEventPush = 77
	}

	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 1;

	private CombatCommon combatCommon_;

	public const int ApplyBuffS2CResponsePushFieldNumber = 4;

	public const int RemoveBuffS2CResponsePushFieldNumber = 5;

	public const int RemoveBuffByIdS2CResponsePushFieldNumber = 6;

	public const int CreateBulletPushFieldNumber = 7;

	public const int DestroyBulletPushFieldNumber = 8;

	public const int ApplyGameplayEffectPushFieldNumber = 9;

	public const int RemoveGameplayEffectPushFieldNumber = 10;

	public const int HitEndPushFieldNumber = 11;

	public const int EndSkillPushFieldNumber = 12;

	public const int PartUpdatePushFieldNumber = 13;

	public const int MaterialPushFieldNumber = 14;

	public const int GameplayCuePushFieldNumber = 15;

	public const int EntityIsVisiblePushFieldNumber = 16;

	public const int SwitchCharacterStatePushFieldNumber = 17;

	public const int LogicStateInitPushFieldNumber = 18;

	public const int SwitchLogicStatePushFieldNumber = 19;

	public const int AnimationStateChangedPushFieldNumber = 20;

	public const int AnimationStateInitPushFieldNumber = 21;

	public const int ModifyBulletParamsPushFieldNumber = 22;

	public const int DrownPushFieldNumber = 23;

	public const int ActivateBuffPushFieldNumber = 24;

	public const int AiInformationPushFieldNumber = 25;

	public const int ToughCalcExtraRatioChangePushFieldNumber = 26;

	public const int BattleStateChangePushFieldNumber = 27;

	public const int AnimationGameplayTagPushFieldNumber = 28;

	public const int BoneVisibleChangePushFieldNumber = 29;

	public const int AiBlackboardsPushFieldNumber = 30;

	public const int AiBlackboardCdPushFieldNumber = 31;

	public const int AiHatePushFieldNumber = 32;

	public const int MonsterBoomPushFieldNumber = 33;

	public const int CaughtPushFieldNumber = 34;

	public const int EntityStaticHookMovePushFieldNumber = 35;

	public const int ChangeStateConfirmPushFieldNumber = 36;

	public const int BuffStackCountPushFieldNumber = 37;

	public const int ANStartPushFieldNumber = 38;

	public const int UseSkillFailPushFieldNumber = 39;

	public const int EnterViewDirectionPushFieldNumber = 40;

	public const int ExitViewDirectionPushFieldNumber = 41;

	public const int PassiveSkillAddPushFieldNumber = 42;

	public const int InterruptSkillInDelayPushFieldNumber = 43;

	public const int TriggerExitSkillPushFieldNumber = 44;

	public const int ActorVisiblePushFieldNumber = 45;

	public const int BuffEffectPushFieldNumber = 46;

	public const int RTimeStopPushFieldNumber = 47;

	public const int DrownEndTeleportPushFieldNumber = 48;

	public const int MonsterDrownPushFieldNumber = 49;

	public const int PassiveSkillRemovePushFieldNumber = 50;

	public const int RTimeStopInstPushFieldNumber = 51;

	public const int FsmPlayMontagePushFieldNumber = 52;

	public const int RTimeStopAnimPushFieldNumber = 53;

	public const int GameplayTagPushFieldNumber = 54;

	public const int ExecuteQtePushFieldNumber = 55;

	public const int ClientCurrentRoleReportPushFieldNumber = 56;

	public const int PlayEntityMontagePushFieldNumber = 57;

	public const int BeforeHitPushFieldNumber = 58;

	public const int NewLinkBurstPushFieldNumber = 59;

	public const int RefreshBuffDurationPushFieldNumber = 60;

	public const int RoleGoDownPushFieldNumber = 61;

	public const int FsmConditionPassPushFieldNumber = 62;

	public const int BuffEffectExecutePushFieldNumber = 63;

	public const int VisionTriggerPushFieldNumber = 64;

	public const int MotorIsEnablePushFieldNumber = 65;

	public const int MotorSummonAndRidePushFieldNumber = 66;

	public const int BulletPatternPushFieldNumber = 67;

	public const int QuickHackRamVerifyPushFieldNumber = 68;

	public const int QuickHackOpenPushFieldNumber = 69;

	public const int DodgeInfoPushFieldNumber = 70;

	public const int RoleTrialSceneRollbackPushFieldNumber = 72;

	public const int AiTakeControlPushFieldNumber = 73;

	public const int ActivateLimitResourcePushFieldNumber = 74;

	public const int SwitchMechaModePushFieldNumber = 76;

	public const int BattleNetEventPushFieldNumber = 77;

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
	public ApplyBuffS2cResponsePush ApplyBuffS2CResponsePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyBuffS2CResponsePush)
			{
				return null;
			}
			return (ApplyBuffS2cResponsePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyBuffS2CResponsePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffS2cResponsePush RemoveBuffS2CResponsePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveBuffS2CResponsePush)
			{
				return null;
			}
			return (RemoveBuffS2cResponsePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveBuffS2CResponsePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffByIdS2cResponsePush RemoveBuffByIdS2CResponsePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveBuffByIdS2CResponsePush)
			{
				return null;
			}
			return (RemoveBuffByIdS2cResponsePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveBuffByIdS2CResponsePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletPush CreateBulletPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CreateBulletPush)
			{
				return null;
			}
			return (CreateBulletPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CreateBulletPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletPush DestroyBulletPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DestroyBulletPush)
			{
				return null;
			}
			return (DestroyBulletPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DestroyBulletPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectPush ApplyGameplayEffectPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ApplyGameplayEffectPush)
			{
				return null;
			}
			return (ApplyGameplayEffectPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ApplyGameplayEffectPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveGameplayEffectPush RemoveGameplayEffectPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RemoveGameplayEffectPush)
			{
				return null;
			}
			return (RemoveGameplayEffectPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RemoveGameplayEffectPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitEndPush HitEndPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.HitEndPush)
			{
				return null;
			}
			return (HitEndPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.HitEndPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillPush EndSkillPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EndSkillPush)
			{
				return null;
			}
			return (EndSkillPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EndSkillPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartUpdatePush PartUpdatePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PartUpdatePush)
			{
				return null;
			}
			return (PartUpdatePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PartUpdatePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialPush MaterialPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MaterialPush)
			{
				return null;
			}
			return (MaterialPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MaterialPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayCuePush GameplayCuePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayCuePush)
			{
				return null;
			}
			return (GameplayCuePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayCuePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityIsVisiblePush EntityIsVisiblePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityIsVisiblePush)
			{
				return null;
			}
			return (EntityIsVisiblePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityIsVisiblePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStatePush SwitchCharacterStatePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchCharacterStatePush)
			{
				return null;
			}
			return (SwitchCharacterStatePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchCharacterStatePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateInitPush LogicStateInitPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.LogicStateInitPush)
			{
				return null;
			}
			return (LogicStateInitPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.LogicStateInitPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStatePush SwitchLogicStatePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchLogicStatePush)
			{
				return null;
			}
			return (SwitchLogicStatePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchLogicStatePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedPush AnimationStateChangedPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateChangedPush)
			{
				return null;
			}
			return (AnimationStateChangedPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateChangedPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitPush AnimationStateInitPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationStateInitPush)
			{
				return null;
			}
			return (AnimationStateInitPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationStateInitPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsPush ModifyBulletParamsPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ModifyBulletParamsPush)
			{
				return null;
			}
			return (ModifyBulletParamsPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ModifyBulletParamsPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownPush DrownPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownPush)
			{
				return null;
			}
			return (DrownPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateBuffPush ActivateBuffPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActivateBuffPush)
			{
				return null;
			}
			return (ActivateBuffPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActivateBuffPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiInformationPush AiInformationPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiInformationPush)
			{
				return null;
			}
			return (AiInformationPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiInformationPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToughCalcExtraRatioChangePush ToughCalcExtraRatioChangePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ToughCalcExtraRatioChangePush)
			{
				return null;
			}
			return (ToughCalcExtraRatioChangePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ToughCalcExtraRatioChangePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStateChangePush BattleStateChangePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BattleStateChangePush)
			{
				return null;
			}
			return (BattleStateChangePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BattleStateChangePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationGameplayTagPush AnimationGameplayTagPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AnimationGameplayTagPush)
			{
				return null;
			}
			return (AnimationGameplayTagPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AnimationGameplayTagPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangePush BoneVisibleChangePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BoneVisibleChangePush)
			{
				return null;
			}
			return (BoneVisibleChangePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BoneVisibleChangePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardsPush AiBlackboardsPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardsPush)
			{
				return null;
			}
			return (AiBlackboardsPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardsPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdPush AiBlackboardCdPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiBlackboardCdPush)
			{
				return null;
			}
			return (AiBlackboardCdPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiBlackboardCdPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiHatePush AiHatePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiHatePush)
			{
				return null;
			}
			return (AiHatePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiHatePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterBoomPush MonsterBoomPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MonsterBoomPush)
			{
				return null;
			}
			return (MonsterBoomPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MonsterBoomPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtPush CaughtPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CaughtPush)
			{
				return null;
			}
			return (CaughtPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CaughtPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMovePush EntityStaticHookMovePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EntityStaticHookMovePush)
			{
				return null;
			}
			return (EntityStaticHookMovePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EntityStaticHookMovePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmPush ChangeStateConfirmPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ChangeStateConfirmPush)
			{
				return null;
			}
			return (ChangeStateConfirmPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ChangeStateConfirmPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountPush BuffStackCountPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffStackCountPush)
			{
				return null;
			}
			return (BuffStackCountPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffStackCountPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANStartPush ANStartPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ANStartPush)
			{
				return null;
			}
			return (ANStartPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ANStartPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillFailPush UseSkillFailPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.UseSkillFailPush)
			{
				return null;
			}
			return (UseSkillFailPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.UseSkillFailPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterViewDirectionPush EnterViewDirectionPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.EnterViewDirectionPush)
			{
				return null;
			}
			return (EnterViewDirectionPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.EnterViewDirectionPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExitViewDirectionPush ExitViewDirectionPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExitViewDirectionPush)
			{
				return null;
			}
			return (ExitViewDirectionPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExitViewDirectionPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddPush PassiveSkillAddPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillAddPush)
			{
				return null;
			}
			return (PassiveSkillAddPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillAddPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InterruptSkillInDelayPush InterruptSkillInDelayPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.InterruptSkillInDelayPush)
			{
				return null;
			}
			return (InterruptSkillInDelayPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.InterruptSkillInDelayPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerExitSkillPush TriggerExitSkillPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.TriggerExitSkillPush)
			{
				return null;
			}
			return (TriggerExitSkillPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.TriggerExitSkillPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActorVisiblePush ActorVisiblePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActorVisiblePush)
			{
				return null;
			}
			return (ActorVisiblePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActorVisiblePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectPush BuffEffectPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffEffectPush)
			{
				return null;
			}
			return (BuffEffectPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffEffectPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopPush RTimeStopPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopPush)
			{
				return null;
			}
			return (RTimeStopPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownEndTeleportPush DrownEndTeleportPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DrownEndTeleportPush)
			{
				return null;
			}
			return (DrownEndTeleportPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DrownEndTeleportPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterDrownPush MonsterDrownPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MonsterDrownPush)
			{
				return null;
			}
			return (MonsterDrownPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MonsterDrownPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillRemovePush PassiveSkillRemovePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PassiveSkillRemovePush)
			{
				return null;
			}
			return (PassiveSkillRemovePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PassiveSkillRemovePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopInstPush RTimeStopInstPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopInstPush)
			{
				return null;
			}
			return (RTimeStopInstPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopInstPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmPlayMontagePush FsmPlayMontagePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmPlayMontagePush)
			{
				return null;
			}
			return (FsmPlayMontagePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmPlayMontagePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopAnimPush RTimeStopAnimPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RTimeStopAnimPush)
			{
				return null;
			}
			return (RTimeStopAnimPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RTimeStopAnimPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagPush GameplayTagPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GameplayTagPush)
			{
				return null;
			}
			return (GameplayTagPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GameplayTagPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExecuteQtePush ExecuteQtePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ExecuteQtePush)
			{
				return null;
			}
			return (ExecuteQtePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ExecuteQtePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientCurrentRoleReportPush ClientCurrentRoleReportPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ClientCurrentRoleReportPush)
			{
				return null;
			}
			return (ClientCurrentRoleReportPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ClientCurrentRoleReportPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayEntityMontagePush PlayEntityMontagePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.PlayEntityMontagePush)
			{
				return null;
			}
			return (PlayEntityMontagePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.PlayEntityMontagePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitPush BeforeHitPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BeforeHitPush)
			{
				return null;
			}
			return (BeforeHitPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BeforeHitPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkBurstPush NewLinkBurstPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.NewLinkBurstPush)
			{
				return null;
			}
			return (NewLinkBurstPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.NewLinkBurstPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RefreshBuffDurationPush RefreshBuffDurationPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RefreshBuffDurationPush)
			{
				return null;
			}
			return (RefreshBuffDurationPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RefreshBuffDurationPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleGoDownPush RoleGoDownPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RoleGoDownPush)
			{
				return null;
			}
			return (RoleGoDownPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RoleGoDownPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmConditionPassPush FsmConditionPassPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FsmConditionPassPush)
			{
				return null;
			}
			return (FsmConditionPassPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FsmConditionPassPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectExecutePush BuffEffectExecutePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BuffEffectExecutePush)
			{
				return null;
			}
			return (BuffEffectExecutePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BuffEffectExecutePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionTriggerPush VisionTriggerPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.VisionTriggerPush)
			{
				return null;
			}
			return (VisionTriggerPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.VisionTriggerPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorIsEnablePush MotorIsEnablePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MotorIsEnablePush)
			{
				return null;
			}
			return (MotorIsEnablePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MotorIsEnablePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRidePush MotorSummonAndRidePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MotorSummonAndRidePush)
			{
				return null;
			}
			return (MotorSummonAndRidePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MotorSummonAndRidePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletPatternPush BulletPatternPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BulletPatternPush)
			{
				return null;
			}
			return (BulletPatternPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BulletPatternPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackRamVerifyPush QuickHackRamVerifyPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.QuickHackRamVerifyPush)
			{
				return null;
			}
			return (QuickHackRamVerifyPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.QuickHackRamVerifyPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackOpenPush QuickHackOpenPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.QuickHackOpenPush)
			{
				return null;
			}
			return (QuickHackOpenPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.QuickHackOpenPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DodgeInfoPush DodgeInfoPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.DodgeInfoPush)
			{
				return null;
			}
			return (DodgeInfoPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.DodgeInfoPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialSceneRollbackPush RoleTrialSceneRollbackPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.RoleTrialSceneRollbackPush)
			{
				return null;
			}
			return (RoleTrialSceneRollbackPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.RoleTrialSceneRollbackPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiTakeControlPush AiTakeControlPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.AiTakeControlPush)
			{
				return null;
			}
			return (AiTakeControlPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.AiTakeControlPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivateLimitResourcePush ActivateLimitResourcePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.ActivateLimitResourcePush)
			{
				return null;
			}
			return (ActivateLimitResourcePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.ActivateLimitResourcePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchMechaModePush SwitchMechaModePush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SwitchMechaModePush)
			{
				return null;
			}
			return (SwitchMechaModePush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SwitchMechaModePush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventPush BattleNetEventPush
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BattleNetEventPush)
			{
				return null;
			}
			return (BattleNetEventPush)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BattleNetEventPush : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatPushData Create()
	{
		return new CombatPushData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatPushData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatPushData(CombatPushData other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		switch (other.MessageCase)
		{
		case MessageOneofCase.ApplyBuffS2CResponsePush:
			ApplyBuffS2CResponsePush = other.ApplyBuffS2CResponsePush.Clone();
			break;
		case MessageOneofCase.RemoveBuffS2CResponsePush:
			RemoveBuffS2CResponsePush = other.RemoveBuffS2CResponsePush.Clone();
			break;
		case MessageOneofCase.RemoveBuffByIdS2CResponsePush:
			RemoveBuffByIdS2CResponsePush = other.RemoveBuffByIdS2CResponsePush.Clone();
			break;
		case MessageOneofCase.CreateBulletPush:
			CreateBulletPush = other.CreateBulletPush.Clone();
			break;
		case MessageOneofCase.DestroyBulletPush:
			DestroyBulletPush = other.DestroyBulletPush.Clone();
			break;
		case MessageOneofCase.ApplyGameplayEffectPush:
			ApplyGameplayEffectPush = other.ApplyGameplayEffectPush.Clone();
			break;
		case MessageOneofCase.RemoveGameplayEffectPush:
			RemoveGameplayEffectPush = other.RemoveGameplayEffectPush.Clone();
			break;
		case MessageOneofCase.HitEndPush:
			HitEndPush = other.HitEndPush.Clone();
			break;
		case MessageOneofCase.EndSkillPush:
			EndSkillPush = other.EndSkillPush.Clone();
			break;
		case MessageOneofCase.PartUpdatePush:
			PartUpdatePush = other.PartUpdatePush.Clone();
			break;
		case MessageOneofCase.MaterialPush:
			MaterialPush = other.MaterialPush.Clone();
			break;
		case MessageOneofCase.GameplayCuePush:
			GameplayCuePush = other.GameplayCuePush.Clone();
			break;
		case MessageOneofCase.EntityIsVisiblePush:
			EntityIsVisiblePush = other.EntityIsVisiblePush.Clone();
			break;
		case MessageOneofCase.SwitchCharacterStatePush:
			SwitchCharacterStatePush = other.SwitchCharacterStatePush.Clone();
			break;
		case MessageOneofCase.LogicStateInitPush:
			LogicStateInitPush = other.LogicStateInitPush.Clone();
			break;
		case MessageOneofCase.SwitchLogicStatePush:
			SwitchLogicStatePush = other.SwitchLogicStatePush.Clone();
			break;
		case MessageOneofCase.AnimationStateChangedPush:
			AnimationStateChangedPush = other.AnimationStateChangedPush.Clone();
			break;
		case MessageOneofCase.AnimationStateInitPush:
			AnimationStateInitPush = other.AnimationStateInitPush.Clone();
			break;
		case MessageOneofCase.ModifyBulletParamsPush:
			ModifyBulletParamsPush = other.ModifyBulletParamsPush.Clone();
			break;
		case MessageOneofCase.DrownPush:
			DrownPush = other.DrownPush.Clone();
			break;
		case MessageOneofCase.ActivateBuffPush:
			ActivateBuffPush = other.ActivateBuffPush.Clone();
			break;
		case MessageOneofCase.AiInformationPush:
			AiInformationPush = other.AiInformationPush.Clone();
			break;
		case MessageOneofCase.ToughCalcExtraRatioChangePush:
			ToughCalcExtraRatioChangePush = other.ToughCalcExtraRatioChangePush.Clone();
			break;
		case MessageOneofCase.BattleStateChangePush:
			BattleStateChangePush = other.BattleStateChangePush.Clone();
			break;
		case MessageOneofCase.AnimationGameplayTagPush:
			AnimationGameplayTagPush = other.AnimationGameplayTagPush.Clone();
			break;
		case MessageOneofCase.BoneVisibleChangePush:
			BoneVisibleChangePush = other.BoneVisibleChangePush.Clone();
			break;
		case MessageOneofCase.AiBlackboardsPush:
			AiBlackboardsPush = other.AiBlackboardsPush.Clone();
			break;
		case MessageOneofCase.AiBlackboardCdPush:
			AiBlackboardCdPush = other.AiBlackboardCdPush.Clone();
			break;
		case MessageOneofCase.AiHatePush:
			AiHatePush = other.AiHatePush.Clone();
			break;
		case MessageOneofCase.MonsterBoomPush:
			MonsterBoomPush = other.MonsterBoomPush.Clone();
			break;
		case MessageOneofCase.CaughtPush:
			CaughtPush = other.CaughtPush.Clone();
			break;
		case MessageOneofCase.EntityStaticHookMovePush:
			EntityStaticHookMovePush = other.EntityStaticHookMovePush.Clone();
			break;
		case MessageOneofCase.ChangeStateConfirmPush:
			ChangeStateConfirmPush = other.ChangeStateConfirmPush.Clone();
			break;
		case MessageOneofCase.BuffStackCountPush:
			BuffStackCountPush = other.BuffStackCountPush.Clone();
			break;
		case MessageOneofCase.ANStartPush:
			ANStartPush = other.ANStartPush.Clone();
			break;
		case MessageOneofCase.UseSkillFailPush:
			UseSkillFailPush = other.UseSkillFailPush.Clone();
			break;
		case MessageOneofCase.EnterViewDirectionPush:
			EnterViewDirectionPush = other.EnterViewDirectionPush.Clone();
			break;
		case MessageOneofCase.ExitViewDirectionPush:
			ExitViewDirectionPush = other.ExitViewDirectionPush.Clone();
			break;
		case MessageOneofCase.PassiveSkillAddPush:
			PassiveSkillAddPush = other.PassiveSkillAddPush.Clone();
			break;
		case MessageOneofCase.InterruptSkillInDelayPush:
			InterruptSkillInDelayPush = other.InterruptSkillInDelayPush.Clone();
			break;
		case MessageOneofCase.TriggerExitSkillPush:
			TriggerExitSkillPush = other.TriggerExitSkillPush.Clone();
			break;
		case MessageOneofCase.ActorVisiblePush:
			ActorVisiblePush = other.ActorVisiblePush.Clone();
			break;
		case MessageOneofCase.BuffEffectPush:
			BuffEffectPush = other.BuffEffectPush.Clone();
			break;
		case MessageOneofCase.RTimeStopPush:
			RTimeStopPush = other.RTimeStopPush.Clone();
			break;
		case MessageOneofCase.DrownEndTeleportPush:
			DrownEndTeleportPush = other.DrownEndTeleportPush.Clone();
			break;
		case MessageOneofCase.MonsterDrownPush:
			MonsterDrownPush = other.MonsterDrownPush.Clone();
			break;
		case MessageOneofCase.PassiveSkillRemovePush:
			PassiveSkillRemovePush = other.PassiveSkillRemovePush.Clone();
			break;
		case MessageOneofCase.RTimeStopInstPush:
			RTimeStopInstPush = other.RTimeStopInstPush.Clone();
			break;
		case MessageOneofCase.FsmPlayMontagePush:
			FsmPlayMontagePush = other.FsmPlayMontagePush.Clone();
			break;
		case MessageOneofCase.RTimeStopAnimPush:
			RTimeStopAnimPush = other.RTimeStopAnimPush.Clone();
			break;
		case MessageOneofCase.GameplayTagPush:
			GameplayTagPush = other.GameplayTagPush.Clone();
			break;
		case MessageOneofCase.ExecuteQtePush:
			ExecuteQtePush = other.ExecuteQtePush.Clone();
			break;
		case MessageOneofCase.ClientCurrentRoleReportPush:
			ClientCurrentRoleReportPush = other.ClientCurrentRoleReportPush.Clone();
			break;
		case MessageOneofCase.PlayEntityMontagePush:
			PlayEntityMontagePush = other.PlayEntityMontagePush.Clone();
			break;
		case MessageOneofCase.BeforeHitPush:
			BeforeHitPush = other.BeforeHitPush.Clone();
			break;
		case MessageOneofCase.NewLinkBurstPush:
			NewLinkBurstPush = other.NewLinkBurstPush.Clone();
			break;
		case MessageOneofCase.RefreshBuffDurationPush:
			RefreshBuffDurationPush = other.RefreshBuffDurationPush.Clone();
			break;
		case MessageOneofCase.RoleGoDownPush:
			RoleGoDownPush = other.RoleGoDownPush.Clone();
			break;
		case MessageOneofCase.FsmConditionPassPush:
			FsmConditionPassPush = other.FsmConditionPassPush.Clone();
			break;
		case MessageOneofCase.BuffEffectExecutePush:
			BuffEffectExecutePush = other.BuffEffectExecutePush.Clone();
			break;
		case MessageOneofCase.VisionTriggerPush:
			VisionTriggerPush = other.VisionTriggerPush.Clone();
			break;
		case MessageOneofCase.MotorIsEnablePush:
			MotorIsEnablePush = other.MotorIsEnablePush.Clone();
			break;
		case MessageOneofCase.MotorSummonAndRidePush:
			MotorSummonAndRidePush = other.MotorSummonAndRidePush.Clone();
			break;
		case MessageOneofCase.BulletPatternPush:
			BulletPatternPush = other.BulletPatternPush.Clone();
			break;
		case MessageOneofCase.QuickHackRamVerifyPush:
			QuickHackRamVerifyPush = other.QuickHackRamVerifyPush.Clone();
			break;
		case MessageOneofCase.QuickHackOpenPush:
			QuickHackOpenPush = other.QuickHackOpenPush.Clone();
			break;
		case MessageOneofCase.DodgeInfoPush:
			DodgeInfoPush = other.DodgeInfoPush.Clone();
			break;
		case MessageOneofCase.RoleTrialSceneRollbackPush:
			RoleTrialSceneRollbackPush = other.RoleTrialSceneRollbackPush.Clone();
			break;
		case MessageOneofCase.AiTakeControlPush:
			AiTakeControlPush = other.AiTakeControlPush.Clone();
			break;
		case MessageOneofCase.ActivateLimitResourcePush:
			ActivateLimitResourcePush = other.ActivateLimitResourcePush.Clone();
			break;
		case MessageOneofCase.SwitchMechaModePush:
			SwitchMechaModePush = other.SwitchMechaModePush.Clone();
			break;
		case MessageOneofCase.BattleNetEventPush:
			BattleNetEventPush = other.BattleNetEventPush.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatPushData Clone()
	{
		return new CombatPushData(this);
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
		return Equals(other as CombatPushData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatPushData other)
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
		if (!object.Equals(ApplyBuffS2CResponsePush, other.ApplyBuffS2CResponsePush))
		{
			return false;
		}
		if (!object.Equals(RemoveBuffS2CResponsePush, other.RemoveBuffS2CResponsePush))
		{
			return false;
		}
		if (!object.Equals(RemoveBuffByIdS2CResponsePush, other.RemoveBuffByIdS2CResponsePush))
		{
			return false;
		}
		if (!object.Equals(CreateBulletPush, other.CreateBulletPush))
		{
			return false;
		}
		if (!object.Equals(DestroyBulletPush, other.DestroyBulletPush))
		{
			return false;
		}
		if (!object.Equals(ApplyGameplayEffectPush, other.ApplyGameplayEffectPush))
		{
			return false;
		}
		if (!object.Equals(RemoveGameplayEffectPush, other.RemoveGameplayEffectPush))
		{
			return false;
		}
		if (!object.Equals(HitEndPush, other.HitEndPush))
		{
			return false;
		}
		if (!object.Equals(EndSkillPush, other.EndSkillPush))
		{
			return false;
		}
		if (!object.Equals(PartUpdatePush, other.PartUpdatePush))
		{
			return false;
		}
		if (!object.Equals(MaterialPush, other.MaterialPush))
		{
			return false;
		}
		if (!object.Equals(GameplayCuePush, other.GameplayCuePush))
		{
			return false;
		}
		if (!object.Equals(EntityIsVisiblePush, other.EntityIsVisiblePush))
		{
			return false;
		}
		if (!object.Equals(SwitchCharacterStatePush, other.SwitchCharacterStatePush))
		{
			return false;
		}
		if (!object.Equals(LogicStateInitPush, other.LogicStateInitPush))
		{
			return false;
		}
		if (!object.Equals(SwitchLogicStatePush, other.SwitchLogicStatePush))
		{
			return false;
		}
		if (!object.Equals(AnimationStateChangedPush, other.AnimationStateChangedPush))
		{
			return false;
		}
		if (!object.Equals(AnimationStateInitPush, other.AnimationStateInitPush))
		{
			return false;
		}
		if (!object.Equals(ModifyBulletParamsPush, other.ModifyBulletParamsPush))
		{
			return false;
		}
		if (!object.Equals(DrownPush, other.DrownPush))
		{
			return false;
		}
		if (!object.Equals(ActivateBuffPush, other.ActivateBuffPush))
		{
			return false;
		}
		if (!object.Equals(AiInformationPush, other.AiInformationPush))
		{
			return false;
		}
		if (!object.Equals(ToughCalcExtraRatioChangePush, other.ToughCalcExtraRatioChangePush))
		{
			return false;
		}
		if (!object.Equals(BattleStateChangePush, other.BattleStateChangePush))
		{
			return false;
		}
		if (!object.Equals(AnimationGameplayTagPush, other.AnimationGameplayTagPush))
		{
			return false;
		}
		if (!object.Equals(BoneVisibleChangePush, other.BoneVisibleChangePush))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardsPush, other.AiBlackboardsPush))
		{
			return false;
		}
		if (!object.Equals(AiBlackboardCdPush, other.AiBlackboardCdPush))
		{
			return false;
		}
		if (!object.Equals(AiHatePush, other.AiHatePush))
		{
			return false;
		}
		if (!object.Equals(MonsterBoomPush, other.MonsterBoomPush))
		{
			return false;
		}
		if (!object.Equals(CaughtPush, other.CaughtPush))
		{
			return false;
		}
		if (!object.Equals(EntityStaticHookMovePush, other.EntityStaticHookMovePush))
		{
			return false;
		}
		if (!object.Equals(ChangeStateConfirmPush, other.ChangeStateConfirmPush))
		{
			return false;
		}
		if (!object.Equals(BuffStackCountPush, other.BuffStackCountPush))
		{
			return false;
		}
		if (!object.Equals(ANStartPush, other.ANStartPush))
		{
			return false;
		}
		if (!object.Equals(UseSkillFailPush, other.UseSkillFailPush))
		{
			return false;
		}
		if (!object.Equals(EnterViewDirectionPush, other.EnterViewDirectionPush))
		{
			return false;
		}
		if (!object.Equals(ExitViewDirectionPush, other.ExitViewDirectionPush))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillAddPush, other.PassiveSkillAddPush))
		{
			return false;
		}
		if (!object.Equals(InterruptSkillInDelayPush, other.InterruptSkillInDelayPush))
		{
			return false;
		}
		if (!object.Equals(TriggerExitSkillPush, other.TriggerExitSkillPush))
		{
			return false;
		}
		if (!object.Equals(ActorVisiblePush, other.ActorVisiblePush))
		{
			return false;
		}
		if (!object.Equals(BuffEffectPush, other.BuffEffectPush))
		{
			return false;
		}
		if (!object.Equals(RTimeStopPush, other.RTimeStopPush))
		{
			return false;
		}
		if (!object.Equals(DrownEndTeleportPush, other.DrownEndTeleportPush))
		{
			return false;
		}
		if (!object.Equals(MonsterDrownPush, other.MonsterDrownPush))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillRemovePush, other.PassiveSkillRemovePush))
		{
			return false;
		}
		if (!object.Equals(RTimeStopInstPush, other.RTimeStopInstPush))
		{
			return false;
		}
		if (!object.Equals(FsmPlayMontagePush, other.FsmPlayMontagePush))
		{
			return false;
		}
		if (!object.Equals(RTimeStopAnimPush, other.RTimeStopAnimPush))
		{
			return false;
		}
		if (!object.Equals(GameplayTagPush, other.GameplayTagPush))
		{
			return false;
		}
		if (!object.Equals(ExecuteQtePush, other.ExecuteQtePush))
		{
			return false;
		}
		if (!object.Equals(ClientCurrentRoleReportPush, other.ClientCurrentRoleReportPush))
		{
			return false;
		}
		if (!object.Equals(PlayEntityMontagePush, other.PlayEntityMontagePush))
		{
			return false;
		}
		if (!object.Equals(BeforeHitPush, other.BeforeHitPush))
		{
			return false;
		}
		if (!object.Equals(NewLinkBurstPush, other.NewLinkBurstPush))
		{
			return false;
		}
		if (!object.Equals(RefreshBuffDurationPush, other.RefreshBuffDurationPush))
		{
			return false;
		}
		if (!object.Equals(RoleGoDownPush, other.RoleGoDownPush))
		{
			return false;
		}
		if (!object.Equals(FsmConditionPassPush, other.FsmConditionPassPush))
		{
			return false;
		}
		if (!object.Equals(BuffEffectExecutePush, other.BuffEffectExecutePush))
		{
			return false;
		}
		if (!object.Equals(VisionTriggerPush, other.VisionTriggerPush))
		{
			return false;
		}
		if (!object.Equals(MotorIsEnablePush, other.MotorIsEnablePush))
		{
			return false;
		}
		if (!object.Equals(MotorSummonAndRidePush, other.MotorSummonAndRidePush))
		{
			return false;
		}
		if (!object.Equals(BulletPatternPush, other.BulletPatternPush))
		{
			return false;
		}
		if (!object.Equals(QuickHackRamVerifyPush, other.QuickHackRamVerifyPush))
		{
			return false;
		}
		if (!object.Equals(QuickHackOpenPush, other.QuickHackOpenPush))
		{
			return false;
		}
		if (!object.Equals(DodgeInfoPush, other.DodgeInfoPush))
		{
			return false;
		}
		if (!object.Equals(RoleTrialSceneRollbackPush, other.RoleTrialSceneRollbackPush))
		{
			return false;
		}
		if (!object.Equals(AiTakeControlPush, other.AiTakeControlPush))
		{
			return false;
		}
		if (!object.Equals(ActivateLimitResourcePush, other.ActivateLimitResourcePush))
		{
			return false;
		}
		if (!object.Equals(SwitchMechaModePush, other.SwitchMechaModePush))
		{
			return false;
		}
		if (!object.Equals(BattleNetEventPush, other.BattleNetEventPush))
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
		if (messageCase_ == MessageOneofCase.ApplyBuffS2CResponsePush)
		{
			num ^= ApplyBuffS2CResponsePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffS2CResponsePush)
		{
			num ^= RemoveBuffS2CResponsePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CResponsePush)
		{
			num ^= RemoveBuffByIdS2CResponsePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CreateBulletPush)
		{
			num ^= CreateBulletPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletPush)
		{
			num ^= DestroyBulletPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectPush)
		{
			num ^= ApplyGameplayEffectPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectPush)
		{
			num ^= RemoveGameplayEffectPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.HitEndPush)
		{
			num ^= HitEndPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EndSkillPush)
		{
			num ^= EndSkillPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PartUpdatePush)
		{
			num ^= PartUpdatePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MaterialPush)
		{
			num ^= MaterialPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayCuePush)
		{
			num ^= GameplayCuePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisiblePush)
		{
			num ^= EntityIsVisiblePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStatePush)
		{
			num ^= SwitchCharacterStatePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitPush)
		{
			num ^= LogicStateInitPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStatePush)
		{
			num ^= SwitchLogicStatePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedPush)
		{
			num ^= AnimationStateChangedPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitPush)
		{
			num ^= AnimationStateInitPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsPush)
		{
			num ^= ModifyBulletParamsPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownPush)
		{
			num ^= DrownPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffPush)
		{
			num ^= ActivateBuffPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiInformationPush)
		{
			num ^= AiInformationPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangePush)
		{
			num ^= ToughCalcExtraRatioChangePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangePush)
		{
			num ^= BattleStateChangePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagPush)
		{
			num ^= AnimationGameplayTagPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangePush)
		{
			num ^= BoneVisibleChangePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsPush)
		{
			num ^= AiBlackboardsPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdPush)
		{
			num ^= AiBlackboardCdPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiHatePush)
		{
			num ^= AiHatePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomPush)
		{
			num ^= MonsterBoomPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CaughtPush)
		{
			num ^= CaughtPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMovePush)
		{
			num ^= EntityStaticHookMovePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmPush)
		{
			num ^= ChangeStateConfirmPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountPush)
		{
			num ^= BuffStackCountPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ANStartPush)
		{
			num ^= ANStartPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailPush)
		{
			num ^= UseSkillFailPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionPush)
		{
			num ^= EnterViewDirectionPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionPush)
		{
			num ^= ExitViewDirectionPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddPush)
		{
			num ^= PassiveSkillAddPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayPush)
		{
			num ^= InterruptSkillInDelayPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillPush)
		{
			num ^= TriggerExitSkillPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActorVisiblePush)
		{
			num ^= ActorVisiblePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffEffectPush)
		{
			num ^= BuffEffectPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopPush)
		{
			num ^= RTimeStopPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportPush)
		{
			num ^= DrownEndTeleportPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownPush)
		{
			num ^= MonsterDrownPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemovePush)
		{
			num ^= PassiveSkillRemovePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstPush)
		{
			num ^= RTimeStopInstPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontagePush)
		{
			num ^= FsmPlayMontagePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimPush)
		{
			num ^= RTimeStopAnimPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GameplayTagPush)
		{
			num ^= GameplayTagPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ExecuteQtePush)
		{
			num ^= ExecuteQtePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportPush)
		{
			num ^= ClientCurrentRoleReportPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.PlayEntityMontagePush)
		{
			num ^= PlayEntityMontagePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BeforeHitPush)
		{
			num ^= BeforeHitPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.NewLinkBurstPush)
		{
			num ^= NewLinkBurstPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RefreshBuffDurationPush)
		{
			num ^= RefreshBuffDurationPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RoleGoDownPush)
		{
			num ^= RoleGoDownPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassPush)
		{
			num ^= FsmConditionPassPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BuffEffectExecutePush)
		{
			num ^= BuffEffectExecutePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.VisionTriggerPush)
		{
			num ^= VisionTriggerPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MotorIsEnablePush)
		{
			num ^= MotorIsEnablePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MotorSummonAndRidePush)
		{
			num ^= MotorSummonAndRidePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BulletPatternPush)
		{
			num ^= BulletPatternPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.QuickHackRamVerifyPush)
		{
			num ^= QuickHackRamVerifyPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.QuickHackOpenPush)
		{
			num ^= QuickHackOpenPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.DodgeInfoPush)
		{
			num ^= DodgeInfoPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackPush)
		{
			num ^= RoleTrialSceneRollbackPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.AiTakeControlPush)
		{
			num ^= AiTakeControlPush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.ActivateLimitResourcePush)
		{
			num ^= ActivateLimitResourcePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SwitchMechaModePush)
		{
			num ^= SwitchMechaModePush.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.BattleNetEventPush)
		{
			num ^= BattleNetEventPush.GetHashCode();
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
		if (messageCase_ == MessageOneofCase.ApplyBuffS2CResponsePush)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ApplyBuffS2CResponsePush);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffS2CResponsePush)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)RemoveBuffS2CResponsePush);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CResponsePush)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RemoveBuffByIdS2CResponsePush);
		}
		if (messageCase_ == MessageOneofCase.CreateBulletPush)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)CreateBulletPush);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletPush)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)DestroyBulletPush);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectPush)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)ApplyGameplayEffectPush);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectPush)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)RemoveGameplayEffectPush);
		}
		if (messageCase_ == MessageOneofCase.HitEndPush)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)HitEndPush);
		}
		if (messageCase_ == MessageOneofCase.EndSkillPush)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)EndSkillPush);
		}
		if (messageCase_ == MessageOneofCase.PartUpdatePush)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PartUpdatePush);
		}
		if (messageCase_ == MessageOneofCase.MaterialPush)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)MaterialPush);
		}
		if (messageCase_ == MessageOneofCase.GameplayCuePush)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)GameplayCuePush);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisiblePush)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)EntityIsVisiblePush);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStatePush)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchCharacterStatePush);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitPush)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)LogicStateInitPush);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStatePush)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)SwitchLogicStatePush);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedPush)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateChangedPush);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitPush)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationStateInitPush);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsPush)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)ModifyBulletParamsPush);
		}
		if (messageCase_ == MessageOneofCase.DrownPush)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)DrownPush);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffPush)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)ActivateBuffPush);
		}
		if (messageCase_ == MessageOneofCase.AiInformationPush)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)AiInformationPush);
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangePush)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)ToughCalcExtraRatioChangePush);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangePush)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)BattleStateChangePush);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagPush)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)AnimationGameplayTagPush);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangePush)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)BoneVisibleChangePush);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsPush)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)AiBlackboardsPush);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdPush)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)AiBlackboardCdPush);
		}
		if (messageCase_ == MessageOneofCase.AiHatePush)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)AiHatePush);
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomPush)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)MonsterBoomPush);
		}
		if (messageCase_ == MessageOneofCase.CaughtPush)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)CaughtPush);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMovePush)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)EntityStaticHookMovePush);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmPush)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)ChangeStateConfirmPush);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountPush)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)BuffStackCountPush);
		}
		if (messageCase_ == MessageOneofCase.ANStartPush)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)ANStartPush);
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailPush)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)UseSkillFailPush);
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionPush)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)EnterViewDirectionPush);
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionPush)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)ExitViewDirectionPush);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddPush)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteMessage((IMessage)(object)PassiveSkillAddPush);
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayPush)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)InterruptSkillInDelayPush);
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillPush)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)TriggerExitSkillPush);
		}
		if (messageCase_ == MessageOneofCase.ActorVisiblePush)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)ActorVisiblePush);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectPush)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)BuffEffectPush);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopPush)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)RTimeStopPush);
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportPush)
		{
			output.WriteRawTag((byte)130, (byte)3);
			output.WriteMessage((IMessage)(object)DrownEndTeleportPush);
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownPush)
		{
			output.WriteRawTag((byte)138, (byte)3);
			output.WriteMessage((IMessage)(object)MonsterDrownPush);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemovePush)
		{
			output.WriteRawTag((byte)146, (byte)3);
			output.WriteMessage((IMessage)(object)PassiveSkillRemovePush);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstPush)
		{
			output.WriteRawTag((byte)154, (byte)3);
			output.WriteMessage((IMessage)(object)RTimeStopInstPush);
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontagePush)
		{
			output.WriteRawTag((byte)162, (byte)3);
			output.WriteMessage((IMessage)(object)FsmPlayMontagePush);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimPush)
		{
			output.WriteRawTag((byte)170, (byte)3);
			output.WriteMessage((IMessage)(object)RTimeStopAnimPush);
		}
		if (messageCase_ == MessageOneofCase.GameplayTagPush)
		{
			output.WriteRawTag((byte)178, (byte)3);
			output.WriteMessage((IMessage)(object)GameplayTagPush);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQtePush)
		{
			output.WriteRawTag((byte)186, (byte)3);
			output.WriteMessage((IMessage)(object)ExecuteQtePush);
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportPush)
		{
			output.WriteRawTag((byte)194, (byte)3);
			output.WriteMessage((IMessage)(object)ClientCurrentRoleReportPush);
		}
		if (messageCase_ == MessageOneofCase.PlayEntityMontagePush)
		{
			output.WriteRawTag((byte)202, (byte)3);
			output.WriteMessage((IMessage)(object)PlayEntityMontagePush);
		}
		if (messageCase_ == MessageOneofCase.BeforeHitPush)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)BeforeHitPush);
		}
		if (messageCase_ == MessageOneofCase.NewLinkBurstPush)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)NewLinkBurstPush);
		}
		if (messageCase_ == MessageOneofCase.RefreshBuffDurationPush)
		{
			output.WriteRawTag((byte)226, (byte)3);
			output.WriteMessage((IMessage)(object)RefreshBuffDurationPush);
		}
		if (messageCase_ == MessageOneofCase.RoleGoDownPush)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)RoleGoDownPush);
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassPush)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)FsmConditionPassPush);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectExecutePush)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)BuffEffectExecutePush);
		}
		if (messageCase_ == MessageOneofCase.VisionTriggerPush)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)VisionTriggerPush);
		}
		if (messageCase_ == MessageOneofCase.MotorIsEnablePush)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)MotorIsEnablePush);
		}
		if (messageCase_ == MessageOneofCase.MotorSummonAndRidePush)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)MotorSummonAndRidePush);
		}
		if (messageCase_ == MessageOneofCase.BulletPatternPush)
		{
			output.WriteRawTag((byte)154, (byte)4);
			output.WriteMessage((IMessage)(object)BulletPatternPush);
		}
		if (messageCase_ == MessageOneofCase.QuickHackRamVerifyPush)
		{
			output.WriteRawTag((byte)162, (byte)4);
			output.WriteMessage((IMessage)(object)QuickHackRamVerifyPush);
		}
		if (messageCase_ == MessageOneofCase.QuickHackOpenPush)
		{
			output.WriteRawTag((byte)170, (byte)4);
			output.WriteMessage((IMessage)(object)QuickHackOpenPush);
		}
		if (messageCase_ == MessageOneofCase.DodgeInfoPush)
		{
			output.WriteRawTag((byte)178, (byte)4);
			output.WriteMessage((IMessage)(object)DodgeInfoPush);
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackPush)
		{
			output.WriteRawTag((byte)194, (byte)4);
			output.WriteMessage((IMessage)(object)RoleTrialSceneRollbackPush);
		}
		if (messageCase_ == MessageOneofCase.AiTakeControlPush)
		{
			output.WriteRawTag((byte)202, (byte)4);
			output.WriteMessage((IMessage)(object)AiTakeControlPush);
		}
		if (messageCase_ == MessageOneofCase.ActivateLimitResourcePush)
		{
			output.WriteRawTag((byte)210, (byte)4);
			output.WriteMessage((IMessage)(object)ActivateLimitResourcePush);
		}
		if (messageCase_ == MessageOneofCase.SwitchMechaModePush)
		{
			output.WriteRawTag((byte)226, (byte)4);
			output.WriteMessage((IMessage)(object)SwitchMechaModePush);
		}
		if (messageCase_ == MessageOneofCase.BattleNetEventPush)
		{
			output.WriteRawTag((byte)234, (byte)4);
			output.WriteMessage((IMessage)(object)BattleNetEventPush);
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
		if (messageCase_ == MessageOneofCase.ApplyBuffS2CResponsePush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyBuffS2CResponsePush);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffS2CResponsePush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveBuffS2CResponsePush);
		}
		if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CResponsePush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveBuffByIdS2CResponsePush);
		}
		if (messageCase_ == MessageOneofCase.CreateBulletPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CreateBulletPush);
		}
		if (messageCase_ == MessageOneofCase.DestroyBulletPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DestroyBulletPush);
		}
		if (messageCase_ == MessageOneofCase.ApplyGameplayEffectPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ApplyGameplayEffectPush);
		}
		if (messageCase_ == MessageOneofCase.RemoveGameplayEffectPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveGameplayEffectPush);
		}
		if (messageCase_ == MessageOneofCase.HitEndPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitEndPush);
		}
		if (messageCase_ == MessageOneofCase.EndSkillPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndSkillPush);
		}
		if (messageCase_ == MessageOneofCase.PartUpdatePush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartUpdatePush);
		}
		if (messageCase_ == MessageOneofCase.MaterialPush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MaterialPush);
		}
		if (messageCase_ == MessageOneofCase.GameplayCuePush)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayCuePush);
		}
		if (messageCase_ == MessageOneofCase.EntityIsVisiblePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityIsVisiblePush);
		}
		if (messageCase_ == MessageOneofCase.SwitchCharacterStatePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchCharacterStatePush);
		}
		if (messageCase_ == MessageOneofCase.LogicStateInitPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LogicStateInitPush);
		}
		if (messageCase_ == MessageOneofCase.SwitchLogicStatePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchLogicStatePush);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateChangedPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateChangedPush);
		}
		if (messageCase_ == MessageOneofCase.AnimationStateInitPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateInitPush);
		}
		if (messageCase_ == MessageOneofCase.ModifyBulletParamsPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ModifyBulletParamsPush);
		}
		if (messageCase_ == MessageOneofCase.DrownPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownPush);
		}
		if (messageCase_ == MessageOneofCase.ActivateBuffPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivateBuffPush);
		}
		if (messageCase_ == MessageOneofCase.AiInformationPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiInformationPush);
		}
		if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ToughCalcExtraRatioChangePush);
		}
		if (messageCase_ == MessageOneofCase.BattleStateChangePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleStateChangePush);
		}
		if (messageCase_ == MessageOneofCase.AnimationGameplayTagPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationGameplayTagPush);
		}
		if (messageCase_ == MessageOneofCase.BoneVisibleChangePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoneVisibleChangePush);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardsPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardsPush);
		}
		if (messageCase_ == MessageOneofCase.AiBlackboardCdPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiBlackboardCdPush);
		}
		if (messageCase_ == MessageOneofCase.AiHatePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiHatePush);
		}
		if (messageCase_ == MessageOneofCase.MonsterBoomPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterBoomPush);
		}
		if (messageCase_ == MessageOneofCase.CaughtPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CaughtPush);
		}
		if (messageCase_ == MessageOneofCase.EntityStaticHookMovePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityStaticHookMovePush);
		}
		if (messageCase_ == MessageOneofCase.ChangeStateConfirmPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeStateConfirmPush);
		}
		if (messageCase_ == MessageOneofCase.BuffStackCountPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffStackCountPush);
		}
		if (messageCase_ == MessageOneofCase.ANStartPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ANStartPush);
		}
		if (messageCase_ == MessageOneofCase.UseSkillFailPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillFailPush);
		}
		if (messageCase_ == MessageOneofCase.EnterViewDirectionPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EnterViewDirectionPush);
		}
		if (messageCase_ == MessageOneofCase.ExitViewDirectionPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExitViewDirectionPush);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillAddPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillAddPush);
		}
		if (messageCase_ == MessageOneofCase.InterruptSkillInDelayPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InterruptSkillInDelayPush);
		}
		if (messageCase_ == MessageOneofCase.TriggerExitSkillPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TriggerExitSkillPush);
		}
		if (messageCase_ == MessageOneofCase.ActorVisiblePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActorVisiblePush);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffEffectPush);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopPush);
		}
		if (messageCase_ == MessageOneofCase.DrownEndTeleportPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrownEndTeleportPush);
		}
		if (messageCase_ == MessageOneofCase.MonsterDrownPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterDrownPush);
		}
		if (messageCase_ == MessageOneofCase.PassiveSkillRemovePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillRemovePush);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopInstPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopInstPush);
		}
		if (messageCase_ == MessageOneofCase.FsmPlayMontagePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmPlayMontagePush);
		}
		if (messageCase_ == MessageOneofCase.RTimeStopAnimPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RTimeStopAnimPush);
		}
		if (messageCase_ == MessageOneofCase.GameplayTagPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameplayTagPush);
		}
		if (messageCase_ == MessageOneofCase.ExecuteQtePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExecuteQtePush);
		}
		if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientCurrentRoleReportPush);
		}
		if (messageCase_ == MessageOneofCase.PlayEntityMontagePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayEntityMontagePush);
		}
		if (messageCase_ == MessageOneofCase.BeforeHitPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BeforeHitPush);
		}
		if (messageCase_ == MessageOneofCase.NewLinkBurstPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewLinkBurstPush);
		}
		if (messageCase_ == MessageOneofCase.RefreshBuffDurationPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RefreshBuffDurationPush);
		}
		if (messageCase_ == MessageOneofCase.RoleGoDownPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleGoDownPush);
		}
		if (messageCase_ == MessageOneofCase.FsmConditionPassPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmConditionPassPush);
		}
		if (messageCase_ == MessageOneofCase.BuffEffectExecutePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffEffectExecutePush);
		}
		if (messageCase_ == MessageOneofCase.VisionTriggerPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VisionTriggerPush);
		}
		if (messageCase_ == MessageOneofCase.MotorIsEnablePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorIsEnablePush);
		}
		if (messageCase_ == MessageOneofCase.MotorSummonAndRidePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorSummonAndRidePush);
		}
		if (messageCase_ == MessageOneofCase.BulletPatternPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BulletPatternPush);
		}
		if (messageCase_ == MessageOneofCase.QuickHackRamVerifyPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuickHackRamVerifyPush);
		}
		if (messageCase_ == MessageOneofCase.QuickHackOpenPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuickHackOpenPush);
		}
		if (messageCase_ == MessageOneofCase.DodgeInfoPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DodgeInfoPush);
		}
		if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTrialSceneRollbackPush);
		}
		if (messageCase_ == MessageOneofCase.AiTakeControlPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiTakeControlPush);
		}
		if (messageCase_ == MessageOneofCase.ActivateLimitResourcePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivateLimitResourcePush);
		}
		if (messageCase_ == MessageOneofCase.SwitchMechaModePush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SwitchMechaModePush);
		}
		if (messageCase_ == MessageOneofCase.BattleNetEventPush)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleNetEventPush);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatPushData other)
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
		case MessageOneofCase.ApplyBuffS2CResponsePush:
			if (ApplyBuffS2CResponsePush == null)
			{
				ApplyBuffS2CResponsePush = new ApplyBuffS2cResponsePush();
			}
			ApplyBuffS2CResponsePush.MergeFrom(other.ApplyBuffS2CResponsePush);
			break;
		case MessageOneofCase.RemoveBuffS2CResponsePush:
			if (RemoveBuffS2CResponsePush == null)
			{
				RemoveBuffS2CResponsePush = new RemoveBuffS2cResponsePush();
			}
			RemoveBuffS2CResponsePush.MergeFrom(other.RemoveBuffS2CResponsePush);
			break;
		case MessageOneofCase.RemoveBuffByIdS2CResponsePush:
			if (RemoveBuffByIdS2CResponsePush == null)
			{
				RemoveBuffByIdS2CResponsePush = new RemoveBuffByIdS2cResponsePush();
			}
			RemoveBuffByIdS2CResponsePush.MergeFrom(other.RemoveBuffByIdS2CResponsePush);
			break;
		case MessageOneofCase.CreateBulletPush:
			if (CreateBulletPush == null)
			{
				CreateBulletPush = new CreateBulletPush();
			}
			CreateBulletPush.MergeFrom(other.CreateBulletPush);
			break;
		case MessageOneofCase.DestroyBulletPush:
			if (DestroyBulletPush == null)
			{
				DestroyBulletPush = new DestroyBulletPush();
			}
			DestroyBulletPush.MergeFrom(other.DestroyBulletPush);
			break;
		case MessageOneofCase.ApplyGameplayEffectPush:
			if (ApplyGameplayEffectPush == null)
			{
				ApplyGameplayEffectPush = new ApplyGameplayEffectPush();
			}
			ApplyGameplayEffectPush.MergeFrom(other.ApplyGameplayEffectPush);
			break;
		case MessageOneofCase.RemoveGameplayEffectPush:
			if (RemoveGameplayEffectPush == null)
			{
				RemoveGameplayEffectPush = new RemoveGameplayEffectPush();
			}
			RemoveGameplayEffectPush.MergeFrom(other.RemoveGameplayEffectPush);
			break;
		case MessageOneofCase.HitEndPush:
			if (HitEndPush == null)
			{
				HitEndPush = new HitEndPush();
			}
			HitEndPush.MergeFrom(other.HitEndPush);
			break;
		case MessageOneofCase.EndSkillPush:
			if (EndSkillPush == null)
			{
				EndSkillPush = new EndSkillPush();
			}
			EndSkillPush.MergeFrom(other.EndSkillPush);
			break;
		case MessageOneofCase.PartUpdatePush:
			if (PartUpdatePush == null)
			{
				PartUpdatePush = new PartUpdatePush();
			}
			PartUpdatePush.MergeFrom(other.PartUpdatePush);
			break;
		case MessageOneofCase.MaterialPush:
			if (MaterialPush == null)
			{
				MaterialPush = new MaterialPush();
			}
			MaterialPush.MergeFrom(other.MaterialPush);
			break;
		case MessageOneofCase.GameplayCuePush:
			if (GameplayCuePush == null)
			{
				GameplayCuePush = new GameplayCuePush();
			}
			GameplayCuePush.MergeFrom(other.GameplayCuePush);
			break;
		case MessageOneofCase.EntityIsVisiblePush:
			if (EntityIsVisiblePush == null)
			{
				EntityIsVisiblePush = new EntityIsVisiblePush();
			}
			EntityIsVisiblePush.MergeFrom(other.EntityIsVisiblePush);
			break;
		case MessageOneofCase.SwitchCharacterStatePush:
			if (SwitchCharacterStatePush == null)
			{
				SwitchCharacterStatePush = new SwitchCharacterStatePush();
			}
			SwitchCharacterStatePush.MergeFrom(other.SwitchCharacterStatePush);
			break;
		case MessageOneofCase.LogicStateInitPush:
			if (LogicStateInitPush == null)
			{
				LogicStateInitPush = new LogicStateInitPush();
			}
			LogicStateInitPush.MergeFrom(other.LogicStateInitPush);
			break;
		case MessageOneofCase.SwitchLogicStatePush:
			if (SwitchLogicStatePush == null)
			{
				SwitchLogicStatePush = new SwitchLogicStatePush();
			}
			SwitchLogicStatePush.MergeFrom(other.SwitchLogicStatePush);
			break;
		case MessageOneofCase.AnimationStateChangedPush:
			if (AnimationStateChangedPush == null)
			{
				AnimationStateChangedPush = new AnimationStateChangedPush();
			}
			AnimationStateChangedPush.MergeFrom(other.AnimationStateChangedPush);
			break;
		case MessageOneofCase.AnimationStateInitPush:
			if (AnimationStateInitPush == null)
			{
				AnimationStateInitPush = new AnimationStateInitPush();
			}
			AnimationStateInitPush.MergeFrom(other.AnimationStateInitPush);
			break;
		case MessageOneofCase.ModifyBulletParamsPush:
			if (ModifyBulletParamsPush == null)
			{
				ModifyBulletParamsPush = new ModifyBulletParamsPush();
			}
			ModifyBulletParamsPush.MergeFrom(other.ModifyBulletParamsPush);
			break;
		case MessageOneofCase.DrownPush:
			if (DrownPush == null)
			{
				DrownPush = new DrownPush();
			}
			DrownPush.MergeFrom(other.DrownPush);
			break;
		case MessageOneofCase.ActivateBuffPush:
			if (ActivateBuffPush == null)
			{
				ActivateBuffPush = new ActivateBuffPush();
			}
			ActivateBuffPush.MergeFrom(other.ActivateBuffPush);
			break;
		case MessageOneofCase.AiInformationPush:
			if (AiInformationPush == null)
			{
				AiInformationPush = new AiInformationPush();
			}
			AiInformationPush.MergeFrom(other.AiInformationPush);
			break;
		case MessageOneofCase.ToughCalcExtraRatioChangePush:
			if (ToughCalcExtraRatioChangePush == null)
			{
				ToughCalcExtraRatioChangePush = new ToughCalcExtraRatioChangePush();
			}
			ToughCalcExtraRatioChangePush.MergeFrom(other.ToughCalcExtraRatioChangePush);
			break;
		case MessageOneofCase.BattleStateChangePush:
			if (BattleStateChangePush == null)
			{
				BattleStateChangePush = new BattleStateChangePush();
			}
			BattleStateChangePush.MergeFrom(other.BattleStateChangePush);
			break;
		case MessageOneofCase.AnimationGameplayTagPush:
			if (AnimationGameplayTagPush == null)
			{
				AnimationGameplayTagPush = new AnimationGameplayTagPush();
			}
			AnimationGameplayTagPush.MergeFrom(other.AnimationGameplayTagPush);
			break;
		case MessageOneofCase.BoneVisibleChangePush:
			if (BoneVisibleChangePush == null)
			{
				BoneVisibleChangePush = new BoneVisibleChangePush();
			}
			BoneVisibleChangePush.MergeFrom(other.BoneVisibleChangePush);
			break;
		case MessageOneofCase.AiBlackboardsPush:
			if (AiBlackboardsPush == null)
			{
				AiBlackboardsPush = new AiBlackboardsPush();
			}
			AiBlackboardsPush.MergeFrom(other.AiBlackboardsPush);
			break;
		case MessageOneofCase.AiBlackboardCdPush:
			if (AiBlackboardCdPush == null)
			{
				AiBlackboardCdPush = new AiBlackboardCdPush();
			}
			AiBlackboardCdPush.MergeFrom(other.AiBlackboardCdPush);
			break;
		case MessageOneofCase.AiHatePush:
			if (AiHatePush == null)
			{
				AiHatePush = new AiHatePush();
			}
			AiHatePush.MergeFrom(other.AiHatePush);
			break;
		case MessageOneofCase.MonsterBoomPush:
			if (MonsterBoomPush == null)
			{
				MonsterBoomPush = new MonsterBoomPush();
			}
			MonsterBoomPush.MergeFrom(other.MonsterBoomPush);
			break;
		case MessageOneofCase.CaughtPush:
			if (CaughtPush == null)
			{
				CaughtPush = new CaughtPush();
			}
			CaughtPush.MergeFrom(other.CaughtPush);
			break;
		case MessageOneofCase.EntityStaticHookMovePush:
			if (EntityStaticHookMovePush == null)
			{
				EntityStaticHookMovePush = new EntityStaticHookMovePush();
			}
			EntityStaticHookMovePush.MergeFrom(other.EntityStaticHookMovePush);
			break;
		case MessageOneofCase.ChangeStateConfirmPush:
			if (ChangeStateConfirmPush == null)
			{
				ChangeStateConfirmPush = new ChangeStateConfirmPush();
			}
			ChangeStateConfirmPush.MergeFrom(other.ChangeStateConfirmPush);
			break;
		case MessageOneofCase.BuffStackCountPush:
			if (BuffStackCountPush == null)
			{
				BuffStackCountPush = new BuffStackCountPush();
			}
			BuffStackCountPush.MergeFrom(other.BuffStackCountPush);
			break;
		case MessageOneofCase.ANStartPush:
			if (ANStartPush == null)
			{
				ANStartPush = new ANStartPush();
			}
			ANStartPush.MergeFrom(other.ANStartPush);
			break;
		case MessageOneofCase.UseSkillFailPush:
			if (UseSkillFailPush == null)
			{
				UseSkillFailPush = new UseSkillFailPush();
			}
			UseSkillFailPush.MergeFrom(other.UseSkillFailPush);
			break;
		case MessageOneofCase.EnterViewDirectionPush:
			if (EnterViewDirectionPush == null)
			{
				EnterViewDirectionPush = new EnterViewDirectionPush();
			}
			EnterViewDirectionPush.MergeFrom(other.EnterViewDirectionPush);
			break;
		case MessageOneofCase.ExitViewDirectionPush:
			if (ExitViewDirectionPush == null)
			{
				ExitViewDirectionPush = new ExitViewDirectionPush();
			}
			ExitViewDirectionPush.MergeFrom(other.ExitViewDirectionPush);
			break;
		case MessageOneofCase.PassiveSkillAddPush:
			if (PassiveSkillAddPush == null)
			{
				PassiveSkillAddPush = new PassiveSkillAddPush();
			}
			PassiveSkillAddPush.MergeFrom(other.PassiveSkillAddPush);
			break;
		case MessageOneofCase.InterruptSkillInDelayPush:
			if (InterruptSkillInDelayPush == null)
			{
				InterruptSkillInDelayPush = new InterruptSkillInDelayPush();
			}
			InterruptSkillInDelayPush.MergeFrom(other.InterruptSkillInDelayPush);
			break;
		case MessageOneofCase.TriggerExitSkillPush:
			if (TriggerExitSkillPush == null)
			{
				TriggerExitSkillPush = new TriggerExitSkillPush();
			}
			TriggerExitSkillPush.MergeFrom(other.TriggerExitSkillPush);
			break;
		case MessageOneofCase.ActorVisiblePush:
			if (ActorVisiblePush == null)
			{
				ActorVisiblePush = new ActorVisiblePush();
			}
			ActorVisiblePush.MergeFrom(other.ActorVisiblePush);
			break;
		case MessageOneofCase.BuffEffectPush:
			if (BuffEffectPush == null)
			{
				BuffEffectPush = new BuffEffectPush();
			}
			BuffEffectPush.MergeFrom(other.BuffEffectPush);
			break;
		case MessageOneofCase.RTimeStopPush:
			if (RTimeStopPush == null)
			{
				RTimeStopPush = new RTimeStopPush();
			}
			RTimeStopPush.MergeFrom(other.RTimeStopPush);
			break;
		case MessageOneofCase.DrownEndTeleportPush:
			if (DrownEndTeleportPush == null)
			{
				DrownEndTeleportPush = new DrownEndTeleportPush();
			}
			DrownEndTeleportPush.MergeFrom(other.DrownEndTeleportPush);
			break;
		case MessageOneofCase.MonsterDrownPush:
			if (MonsterDrownPush == null)
			{
				MonsterDrownPush = new MonsterDrownPush();
			}
			MonsterDrownPush.MergeFrom(other.MonsterDrownPush);
			break;
		case MessageOneofCase.PassiveSkillRemovePush:
			if (PassiveSkillRemovePush == null)
			{
				PassiveSkillRemovePush = new PassiveSkillRemovePush();
			}
			PassiveSkillRemovePush.MergeFrom(other.PassiveSkillRemovePush);
			break;
		case MessageOneofCase.RTimeStopInstPush:
			if (RTimeStopInstPush == null)
			{
				RTimeStopInstPush = new RTimeStopInstPush();
			}
			RTimeStopInstPush.MergeFrom(other.RTimeStopInstPush);
			break;
		case MessageOneofCase.FsmPlayMontagePush:
			if (FsmPlayMontagePush == null)
			{
				FsmPlayMontagePush = new FsmPlayMontagePush();
			}
			FsmPlayMontagePush.MergeFrom(other.FsmPlayMontagePush);
			break;
		case MessageOneofCase.RTimeStopAnimPush:
			if (RTimeStopAnimPush == null)
			{
				RTimeStopAnimPush = new RTimeStopAnimPush();
			}
			RTimeStopAnimPush.MergeFrom(other.RTimeStopAnimPush);
			break;
		case MessageOneofCase.GameplayTagPush:
			if (GameplayTagPush == null)
			{
				GameplayTagPush = new GameplayTagPush();
			}
			GameplayTagPush.MergeFrom(other.GameplayTagPush);
			break;
		case MessageOneofCase.ExecuteQtePush:
			if (ExecuteQtePush == null)
			{
				ExecuteQtePush = new ExecuteQtePush();
			}
			ExecuteQtePush.MergeFrom(other.ExecuteQtePush);
			break;
		case MessageOneofCase.ClientCurrentRoleReportPush:
			if (ClientCurrentRoleReportPush == null)
			{
				ClientCurrentRoleReportPush = new ClientCurrentRoleReportPush();
			}
			ClientCurrentRoleReportPush.MergeFrom(other.ClientCurrentRoleReportPush);
			break;
		case MessageOneofCase.PlayEntityMontagePush:
			if (PlayEntityMontagePush == null)
			{
				PlayEntityMontagePush = new PlayEntityMontagePush();
			}
			PlayEntityMontagePush.MergeFrom(other.PlayEntityMontagePush);
			break;
		case MessageOneofCase.BeforeHitPush:
			if (BeforeHitPush == null)
			{
				BeforeHitPush = new BeforeHitPush();
			}
			BeforeHitPush.MergeFrom(other.BeforeHitPush);
			break;
		case MessageOneofCase.NewLinkBurstPush:
			if (NewLinkBurstPush == null)
			{
				NewLinkBurstPush = new NewLinkBurstPush();
			}
			NewLinkBurstPush.MergeFrom(other.NewLinkBurstPush);
			break;
		case MessageOneofCase.RefreshBuffDurationPush:
			if (RefreshBuffDurationPush == null)
			{
				RefreshBuffDurationPush = new RefreshBuffDurationPush();
			}
			RefreshBuffDurationPush.MergeFrom(other.RefreshBuffDurationPush);
			break;
		case MessageOneofCase.RoleGoDownPush:
			if (RoleGoDownPush == null)
			{
				RoleGoDownPush = new RoleGoDownPush();
			}
			RoleGoDownPush.MergeFrom(other.RoleGoDownPush);
			break;
		case MessageOneofCase.FsmConditionPassPush:
			if (FsmConditionPassPush == null)
			{
				FsmConditionPassPush = new FsmConditionPassPush();
			}
			FsmConditionPassPush.MergeFrom(other.FsmConditionPassPush);
			break;
		case MessageOneofCase.BuffEffectExecutePush:
			if (BuffEffectExecutePush == null)
			{
				BuffEffectExecutePush = new BuffEffectExecutePush();
			}
			BuffEffectExecutePush.MergeFrom(other.BuffEffectExecutePush);
			break;
		case MessageOneofCase.VisionTriggerPush:
			if (VisionTriggerPush == null)
			{
				VisionTriggerPush = new VisionTriggerPush();
			}
			VisionTriggerPush.MergeFrom(other.VisionTriggerPush);
			break;
		case MessageOneofCase.MotorIsEnablePush:
			if (MotorIsEnablePush == null)
			{
				MotorIsEnablePush = new MotorIsEnablePush();
			}
			MotorIsEnablePush.MergeFrom(other.MotorIsEnablePush);
			break;
		case MessageOneofCase.MotorSummonAndRidePush:
			if (MotorSummonAndRidePush == null)
			{
				MotorSummonAndRidePush = new MotorSummonAndRidePush();
			}
			MotorSummonAndRidePush.MergeFrom(other.MotorSummonAndRidePush);
			break;
		case MessageOneofCase.BulletPatternPush:
			if (BulletPatternPush == null)
			{
				BulletPatternPush = new BulletPatternPush();
			}
			BulletPatternPush.MergeFrom(other.BulletPatternPush);
			break;
		case MessageOneofCase.QuickHackRamVerifyPush:
			if (QuickHackRamVerifyPush == null)
			{
				QuickHackRamVerifyPush = new QuickHackRamVerifyPush();
			}
			QuickHackRamVerifyPush.MergeFrom(other.QuickHackRamVerifyPush);
			break;
		case MessageOneofCase.QuickHackOpenPush:
			if (QuickHackOpenPush == null)
			{
				QuickHackOpenPush = new QuickHackOpenPush();
			}
			QuickHackOpenPush.MergeFrom(other.QuickHackOpenPush);
			break;
		case MessageOneofCase.DodgeInfoPush:
			if (DodgeInfoPush == null)
			{
				DodgeInfoPush = new DodgeInfoPush();
			}
			DodgeInfoPush.MergeFrom(other.DodgeInfoPush);
			break;
		case MessageOneofCase.RoleTrialSceneRollbackPush:
			if (RoleTrialSceneRollbackPush == null)
			{
				RoleTrialSceneRollbackPush = new RoleTrialSceneRollbackPush();
			}
			RoleTrialSceneRollbackPush.MergeFrom(other.RoleTrialSceneRollbackPush);
			break;
		case MessageOneofCase.AiTakeControlPush:
			if (AiTakeControlPush == null)
			{
				AiTakeControlPush = new AiTakeControlPush();
			}
			AiTakeControlPush.MergeFrom(other.AiTakeControlPush);
			break;
		case MessageOneofCase.ActivateLimitResourcePush:
			if (ActivateLimitResourcePush == null)
			{
				ActivateLimitResourcePush = new ActivateLimitResourcePush();
			}
			ActivateLimitResourcePush.MergeFrom(other.ActivateLimitResourcePush);
			break;
		case MessageOneofCase.SwitchMechaModePush:
			if (SwitchMechaModePush == null)
			{
				SwitchMechaModePush = new SwitchMechaModePush();
			}
			SwitchMechaModePush.MergeFrom(other.SwitchMechaModePush);
			break;
		case MessageOneofCase.BattleNetEventPush:
			if (BattleNetEventPush == null)
			{
				BattleNetEventPush = new BattleNetEventPush();
			}
			BattleNetEventPush.MergeFrom(other.BattleNetEventPush);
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
			case 34u:
			{
				ApplyBuffS2cResponsePush applyBuffS2cResponsePush = new ApplyBuffS2cResponsePush();
				if (messageCase_ == MessageOneofCase.ApplyBuffS2CResponsePush)
				{
					applyBuffS2cResponsePush.MergeFrom(ApplyBuffS2CResponsePush);
				}
				input.ReadMessage((IMessage)(object)applyBuffS2cResponsePush);
				ApplyBuffS2CResponsePush = applyBuffS2cResponsePush;
				break;
			}
			case 42u:
			{
				RemoveBuffS2cResponsePush removeBuffS2cResponsePush = new RemoveBuffS2cResponsePush();
				if (messageCase_ == MessageOneofCase.RemoveBuffS2CResponsePush)
				{
					removeBuffS2cResponsePush.MergeFrom(RemoveBuffS2CResponsePush);
				}
				input.ReadMessage((IMessage)(object)removeBuffS2cResponsePush);
				RemoveBuffS2CResponsePush = removeBuffS2cResponsePush;
				break;
			}
			case 50u:
			{
				RemoveBuffByIdS2cResponsePush removeBuffByIdS2cResponsePush = new RemoveBuffByIdS2cResponsePush();
				if (messageCase_ == MessageOneofCase.RemoveBuffByIdS2CResponsePush)
				{
					removeBuffByIdS2cResponsePush.MergeFrom(RemoveBuffByIdS2CResponsePush);
				}
				input.ReadMessage((IMessage)(object)removeBuffByIdS2cResponsePush);
				RemoveBuffByIdS2CResponsePush = removeBuffByIdS2cResponsePush;
				break;
			}
			case 58u:
			{
				CreateBulletPush createBulletPush = new CreateBulletPush();
				if (messageCase_ == MessageOneofCase.CreateBulletPush)
				{
					createBulletPush.MergeFrom(CreateBulletPush);
				}
				input.ReadMessage((IMessage)(object)createBulletPush);
				CreateBulletPush = createBulletPush;
				break;
			}
			case 66u:
			{
				DestroyBulletPush destroyBulletPush = new DestroyBulletPush();
				if (messageCase_ == MessageOneofCase.DestroyBulletPush)
				{
					destroyBulletPush.MergeFrom(DestroyBulletPush);
				}
				input.ReadMessage((IMessage)(object)destroyBulletPush);
				DestroyBulletPush = destroyBulletPush;
				break;
			}
			case 74u:
			{
				ApplyGameplayEffectPush applyGameplayEffectPush = new ApplyGameplayEffectPush();
				if (messageCase_ == MessageOneofCase.ApplyGameplayEffectPush)
				{
					applyGameplayEffectPush.MergeFrom(ApplyGameplayEffectPush);
				}
				input.ReadMessage((IMessage)(object)applyGameplayEffectPush);
				ApplyGameplayEffectPush = applyGameplayEffectPush;
				break;
			}
			case 82u:
			{
				RemoveGameplayEffectPush removeGameplayEffectPush = new RemoveGameplayEffectPush();
				if (messageCase_ == MessageOneofCase.RemoveGameplayEffectPush)
				{
					removeGameplayEffectPush.MergeFrom(RemoveGameplayEffectPush);
				}
				input.ReadMessage((IMessage)(object)removeGameplayEffectPush);
				RemoveGameplayEffectPush = removeGameplayEffectPush;
				break;
			}
			case 90u:
			{
				HitEndPush hitEndPush = new HitEndPush();
				if (messageCase_ == MessageOneofCase.HitEndPush)
				{
					hitEndPush.MergeFrom(HitEndPush);
				}
				input.ReadMessage((IMessage)(object)hitEndPush);
				HitEndPush = hitEndPush;
				break;
			}
			case 98u:
			{
				EndSkillPush endSkillPush = new EndSkillPush();
				if (messageCase_ == MessageOneofCase.EndSkillPush)
				{
					endSkillPush.MergeFrom(EndSkillPush);
				}
				input.ReadMessage((IMessage)(object)endSkillPush);
				EndSkillPush = endSkillPush;
				break;
			}
			case 106u:
			{
				PartUpdatePush partUpdatePush = new PartUpdatePush();
				if (messageCase_ == MessageOneofCase.PartUpdatePush)
				{
					partUpdatePush.MergeFrom(PartUpdatePush);
				}
				input.ReadMessage((IMessage)(object)partUpdatePush);
				PartUpdatePush = partUpdatePush;
				break;
			}
			case 114u:
			{
				MaterialPush materialPush = new MaterialPush();
				if (messageCase_ == MessageOneofCase.MaterialPush)
				{
					materialPush.MergeFrom(MaterialPush);
				}
				input.ReadMessage((IMessage)(object)materialPush);
				MaterialPush = materialPush;
				break;
			}
			case 122u:
			{
				GameplayCuePush gameplayCuePush = new GameplayCuePush();
				if (messageCase_ == MessageOneofCase.GameplayCuePush)
				{
					gameplayCuePush.MergeFrom(GameplayCuePush);
				}
				input.ReadMessage((IMessage)(object)gameplayCuePush);
				GameplayCuePush = gameplayCuePush;
				break;
			}
			case 130u:
			{
				EntityIsVisiblePush entityIsVisiblePush = new EntityIsVisiblePush();
				if (messageCase_ == MessageOneofCase.EntityIsVisiblePush)
				{
					entityIsVisiblePush.MergeFrom(EntityIsVisiblePush);
				}
				input.ReadMessage((IMessage)(object)entityIsVisiblePush);
				EntityIsVisiblePush = entityIsVisiblePush;
				break;
			}
			case 138u:
			{
				SwitchCharacterStatePush switchCharacterStatePush = new SwitchCharacterStatePush();
				if (messageCase_ == MessageOneofCase.SwitchCharacterStatePush)
				{
					switchCharacterStatePush.MergeFrom(SwitchCharacterStatePush);
				}
				input.ReadMessage((IMessage)(object)switchCharacterStatePush);
				SwitchCharacterStatePush = switchCharacterStatePush;
				break;
			}
			case 146u:
			{
				LogicStateInitPush logicStateInitPush = new LogicStateInitPush();
				if (messageCase_ == MessageOneofCase.LogicStateInitPush)
				{
					logicStateInitPush.MergeFrom(LogicStateInitPush);
				}
				input.ReadMessage((IMessage)(object)logicStateInitPush);
				LogicStateInitPush = logicStateInitPush;
				break;
			}
			case 154u:
			{
				SwitchLogicStatePush switchLogicStatePush = new SwitchLogicStatePush();
				if (messageCase_ == MessageOneofCase.SwitchLogicStatePush)
				{
					switchLogicStatePush.MergeFrom(SwitchLogicStatePush);
				}
				input.ReadMessage((IMessage)(object)switchLogicStatePush);
				SwitchLogicStatePush = switchLogicStatePush;
				break;
			}
			case 162u:
			{
				AnimationStateChangedPush animationStateChangedPush = new AnimationStateChangedPush();
				if (messageCase_ == MessageOneofCase.AnimationStateChangedPush)
				{
					animationStateChangedPush.MergeFrom(AnimationStateChangedPush);
				}
				input.ReadMessage((IMessage)(object)animationStateChangedPush);
				AnimationStateChangedPush = animationStateChangedPush;
				break;
			}
			case 170u:
			{
				AnimationStateInitPush animationStateInitPush = new AnimationStateInitPush();
				if (messageCase_ == MessageOneofCase.AnimationStateInitPush)
				{
					animationStateInitPush.MergeFrom(AnimationStateInitPush);
				}
				input.ReadMessage((IMessage)(object)animationStateInitPush);
				AnimationStateInitPush = animationStateInitPush;
				break;
			}
			case 178u:
			{
				ModifyBulletParamsPush modifyBulletParamsPush = new ModifyBulletParamsPush();
				if (messageCase_ == MessageOneofCase.ModifyBulletParamsPush)
				{
					modifyBulletParamsPush.MergeFrom(ModifyBulletParamsPush);
				}
				input.ReadMessage((IMessage)(object)modifyBulletParamsPush);
				ModifyBulletParamsPush = modifyBulletParamsPush;
				break;
			}
			case 186u:
			{
				DrownPush drownPush = new DrownPush();
				if (messageCase_ == MessageOneofCase.DrownPush)
				{
					drownPush.MergeFrom(DrownPush);
				}
				input.ReadMessage((IMessage)(object)drownPush);
				DrownPush = drownPush;
				break;
			}
			case 194u:
			{
				ActivateBuffPush activateBuffPush = new ActivateBuffPush();
				if (messageCase_ == MessageOneofCase.ActivateBuffPush)
				{
					activateBuffPush.MergeFrom(ActivateBuffPush);
				}
				input.ReadMessage((IMessage)(object)activateBuffPush);
				ActivateBuffPush = activateBuffPush;
				break;
			}
			case 202u:
			{
				AiInformationPush aiInformationPush = new AiInformationPush();
				if (messageCase_ == MessageOneofCase.AiInformationPush)
				{
					aiInformationPush.MergeFrom(AiInformationPush);
				}
				input.ReadMessage((IMessage)(object)aiInformationPush);
				AiInformationPush = aiInformationPush;
				break;
			}
			case 210u:
			{
				ToughCalcExtraRatioChangePush toughCalcExtraRatioChangePush = new ToughCalcExtraRatioChangePush();
				if (messageCase_ == MessageOneofCase.ToughCalcExtraRatioChangePush)
				{
					toughCalcExtraRatioChangePush.MergeFrom(ToughCalcExtraRatioChangePush);
				}
				input.ReadMessage((IMessage)(object)toughCalcExtraRatioChangePush);
				ToughCalcExtraRatioChangePush = toughCalcExtraRatioChangePush;
				break;
			}
			case 218u:
			{
				BattleStateChangePush battleStateChangePush = new BattleStateChangePush();
				if (messageCase_ == MessageOneofCase.BattleStateChangePush)
				{
					battleStateChangePush.MergeFrom(BattleStateChangePush);
				}
				input.ReadMessage((IMessage)(object)battleStateChangePush);
				BattleStateChangePush = battleStateChangePush;
				break;
			}
			case 226u:
			{
				AnimationGameplayTagPush animationGameplayTagPush = new AnimationGameplayTagPush();
				if (messageCase_ == MessageOneofCase.AnimationGameplayTagPush)
				{
					animationGameplayTagPush.MergeFrom(AnimationGameplayTagPush);
				}
				input.ReadMessage((IMessage)(object)animationGameplayTagPush);
				AnimationGameplayTagPush = animationGameplayTagPush;
				break;
			}
			case 234u:
			{
				BoneVisibleChangePush boneVisibleChangePush = new BoneVisibleChangePush();
				if (messageCase_ == MessageOneofCase.BoneVisibleChangePush)
				{
					boneVisibleChangePush.MergeFrom(BoneVisibleChangePush);
				}
				input.ReadMessage((IMessage)(object)boneVisibleChangePush);
				BoneVisibleChangePush = boneVisibleChangePush;
				break;
			}
			case 242u:
			{
				AiBlackboardsPush aiBlackboardsPush = new AiBlackboardsPush();
				if (messageCase_ == MessageOneofCase.AiBlackboardsPush)
				{
					aiBlackboardsPush.MergeFrom(AiBlackboardsPush);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardsPush);
				AiBlackboardsPush = aiBlackboardsPush;
				break;
			}
			case 250u:
			{
				AiBlackboardCdPush aiBlackboardCdPush = new AiBlackboardCdPush();
				if (messageCase_ == MessageOneofCase.AiBlackboardCdPush)
				{
					aiBlackboardCdPush.MergeFrom(AiBlackboardCdPush);
				}
				input.ReadMessage((IMessage)(object)aiBlackboardCdPush);
				AiBlackboardCdPush = aiBlackboardCdPush;
				break;
			}
			case 258u:
			{
				AiHatePush aiHatePush = new AiHatePush();
				if (messageCase_ == MessageOneofCase.AiHatePush)
				{
					aiHatePush.MergeFrom(AiHatePush);
				}
				input.ReadMessage((IMessage)(object)aiHatePush);
				AiHatePush = aiHatePush;
				break;
			}
			case 266u:
			{
				MonsterBoomPush monsterBoomPush = new MonsterBoomPush();
				if (messageCase_ == MessageOneofCase.MonsterBoomPush)
				{
					monsterBoomPush.MergeFrom(MonsterBoomPush);
				}
				input.ReadMessage((IMessage)(object)monsterBoomPush);
				MonsterBoomPush = monsterBoomPush;
				break;
			}
			case 274u:
			{
				CaughtPush caughtPush = new CaughtPush();
				if (messageCase_ == MessageOneofCase.CaughtPush)
				{
					caughtPush.MergeFrom(CaughtPush);
				}
				input.ReadMessage((IMessage)(object)caughtPush);
				CaughtPush = caughtPush;
				break;
			}
			case 282u:
			{
				EntityStaticHookMovePush entityStaticHookMovePush = new EntityStaticHookMovePush();
				if (messageCase_ == MessageOneofCase.EntityStaticHookMovePush)
				{
					entityStaticHookMovePush.MergeFrom(EntityStaticHookMovePush);
				}
				input.ReadMessage((IMessage)(object)entityStaticHookMovePush);
				EntityStaticHookMovePush = entityStaticHookMovePush;
				break;
			}
			case 290u:
			{
				ChangeStateConfirmPush changeStateConfirmPush = new ChangeStateConfirmPush();
				if (messageCase_ == MessageOneofCase.ChangeStateConfirmPush)
				{
					changeStateConfirmPush.MergeFrom(ChangeStateConfirmPush);
				}
				input.ReadMessage((IMessage)(object)changeStateConfirmPush);
				ChangeStateConfirmPush = changeStateConfirmPush;
				break;
			}
			case 298u:
			{
				BuffStackCountPush buffStackCountPush = new BuffStackCountPush();
				if (messageCase_ == MessageOneofCase.BuffStackCountPush)
				{
					buffStackCountPush.MergeFrom(BuffStackCountPush);
				}
				input.ReadMessage((IMessage)(object)buffStackCountPush);
				BuffStackCountPush = buffStackCountPush;
				break;
			}
			case 306u:
			{
				ANStartPush aNStartPush = new ANStartPush();
				if (messageCase_ == MessageOneofCase.ANStartPush)
				{
					aNStartPush.MergeFrom(ANStartPush);
				}
				input.ReadMessage((IMessage)(object)aNStartPush);
				ANStartPush = aNStartPush;
				break;
			}
			case 314u:
			{
				UseSkillFailPush useSkillFailPush = new UseSkillFailPush();
				if (messageCase_ == MessageOneofCase.UseSkillFailPush)
				{
					useSkillFailPush.MergeFrom(UseSkillFailPush);
				}
				input.ReadMessage((IMessage)(object)useSkillFailPush);
				UseSkillFailPush = useSkillFailPush;
				break;
			}
			case 322u:
			{
				EnterViewDirectionPush enterViewDirectionPush = new EnterViewDirectionPush();
				if (messageCase_ == MessageOneofCase.EnterViewDirectionPush)
				{
					enterViewDirectionPush.MergeFrom(EnterViewDirectionPush);
				}
				input.ReadMessage((IMessage)(object)enterViewDirectionPush);
				EnterViewDirectionPush = enterViewDirectionPush;
				break;
			}
			case 330u:
			{
				ExitViewDirectionPush exitViewDirectionPush = new ExitViewDirectionPush();
				if (messageCase_ == MessageOneofCase.ExitViewDirectionPush)
				{
					exitViewDirectionPush.MergeFrom(ExitViewDirectionPush);
				}
				input.ReadMessage((IMessage)(object)exitViewDirectionPush);
				ExitViewDirectionPush = exitViewDirectionPush;
				break;
			}
			case 338u:
			{
				PassiveSkillAddPush passiveSkillAddPush = new PassiveSkillAddPush();
				if (messageCase_ == MessageOneofCase.PassiveSkillAddPush)
				{
					passiveSkillAddPush.MergeFrom(PassiveSkillAddPush);
				}
				input.ReadMessage((IMessage)(object)passiveSkillAddPush);
				PassiveSkillAddPush = passiveSkillAddPush;
				break;
			}
			case 346u:
			{
				InterruptSkillInDelayPush interruptSkillInDelayPush = new InterruptSkillInDelayPush();
				if (messageCase_ == MessageOneofCase.InterruptSkillInDelayPush)
				{
					interruptSkillInDelayPush.MergeFrom(InterruptSkillInDelayPush);
				}
				input.ReadMessage((IMessage)(object)interruptSkillInDelayPush);
				InterruptSkillInDelayPush = interruptSkillInDelayPush;
				break;
			}
			case 354u:
			{
				TriggerExitSkillPush triggerExitSkillPush = new TriggerExitSkillPush();
				if (messageCase_ == MessageOneofCase.TriggerExitSkillPush)
				{
					triggerExitSkillPush.MergeFrom(TriggerExitSkillPush);
				}
				input.ReadMessage((IMessage)(object)triggerExitSkillPush);
				TriggerExitSkillPush = triggerExitSkillPush;
				break;
			}
			case 362u:
			{
				ActorVisiblePush actorVisiblePush = new ActorVisiblePush();
				if (messageCase_ == MessageOneofCase.ActorVisiblePush)
				{
					actorVisiblePush.MergeFrom(ActorVisiblePush);
				}
				input.ReadMessage((IMessage)(object)actorVisiblePush);
				ActorVisiblePush = actorVisiblePush;
				break;
			}
			case 370u:
			{
				BuffEffectPush buffEffectPush = new BuffEffectPush();
				if (messageCase_ == MessageOneofCase.BuffEffectPush)
				{
					buffEffectPush.MergeFrom(BuffEffectPush);
				}
				input.ReadMessage((IMessage)(object)buffEffectPush);
				BuffEffectPush = buffEffectPush;
				break;
			}
			case 378u:
			{
				RTimeStopPush rTimeStopPush = new RTimeStopPush();
				if (messageCase_ == MessageOneofCase.RTimeStopPush)
				{
					rTimeStopPush.MergeFrom(RTimeStopPush);
				}
				input.ReadMessage((IMessage)(object)rTimeStopPush);
				RTimeStopPush = rTimeStopPush;
				break;
			}
			case 386u:
			{
				DrownEndTeleportPush drownEndTeleportPush = new DrownEndTeleportPush();
				if (messageCase_ == MessageOneofCase.DrownEndTeleportPush)
				{
					drownEndTeleportPush.MergeFrom(DrownEndTeleportPush);
				}
				input.ReadMessage((IMessage)(object)drownEndTeleportPush);
				DrownEndTeleportPush = drownEndTeleportPush;
				break;
			}
			case 394u:
			{
				MonsterDrownPush monsterDrownPush = new MonsterDrownPush();
				if (messageCase_ == MessageOneofCase.MonsterDrownPush)
				{
					monsterDrownPush.MergeFrom(MonsterDrownPush);
				}
				input.ReadMessage((IMessage)(object)monsterDrownPush);
				MonsterDrownPush = monsterDrownPush;
				break;
			}
			case 402u:
			{
				PassiveSkillRemovePush passiveSkillRemovePush = new PassiveSkillRemovePush();
				if (messageCase_ == MessageOneofCase.PassiveSkillRemovePush)
				{
					passiveSkillRemovePush.MergeFrom(PassiveSkillRemovePush);
				}
				input.ReadMessage((IMessage)(object)passiveSkillRemovePush);
				PassiveSkillRemovePush = passiveSkillRemovePush;
				break;
			}
			case 410u:
			{
				RTimeStopInstPush rTimeStopInstPush = new RTimeStopInstPush();
				if (messageCase_ == MessageOneofCase.RTimeStopInstPush)
				{
					rTimeStopInstPush.MergeFrom(RTimeStopInstPush);
				}
				input.ReadMessage((IMessage)(object)rTimeStopInstPush);
				RTimeStopInstPush = rTimeStopInstPush;
				break;
			}
			case 418u:
			{
				FsmPlayMontagePush fsmPlayMontagePush = new FsmPlayMontagePush();
				if (messageCase_ == MessageOneofCase.FsmPlayMontagePush)
				{
					fsmPlayMontagePush.MergeFrom(FsmPlayMontagePush);
				}
				input.ReadMessage((IMessage)(object)fsmPlayMontagePush);
				FsmPlayMontagePush = fsmPlayMontagePush;
				break;
			}
			case 426u:
			{
				RTimeStopAnimPush rTimeStopAnimPush = new RTimeStopAnimPush();
				if (messageCase_ == MessageOneofCase.RTimeStopAnimPush)
				{
					rTimeStopAnimPush.MergeFrom(RTimeStopAnimPush);
				}
				input.ReadMessage((IMessage)(object)rTimeStopAnimPush);
				RTimeStopAnimPush = rTimeStopAnimPush;
				break;
			}
			case 434u:
			{
				GameplayTagPush gameplayTagPush = new GameplayTagPush();
				if (messageCase_ == MessageOneofCase.GameplayTagPush)
				{
					gameplayTagPush.MergeFrom(GameplayTagPush);
				}
				input.ReadMessage((IMessage)(object)gameplayTagPush);
				GameplayTagPush = gameplayTagPush;
				break;
			}
			case 442u:
			{
				ExecuteQtePush executeQtePush = new ExecuteQtePush();
				if (messageCase_ == MessageOneofCase.ExecuteQtePush)
				{
					executeQtePush.MergeFrom(ExecuteQtePush);
				}
				input.ReadMessage((IMessage)(object)executeQtePush);
				ExecuteQtePush = executeQtePush;
				break;
			}
			case 450u:
			{
				ClientCurrentRoleReportPush clientCurrentRoleReportPush = new ClientCurrentRoleReportPush();
				if (messageCase_ == MessageOneofCase.ClientCurrentRoleReportPush)
				{
					clientCurrentRoleReportPush.MergeFrom(ClientCurrentRoleReportPush);
				}
				input.ReadMessage((IMessage)(object)clientCurrentRoleReportPush);
				ClientCurrentRoleReportPush = clientCurrentRoleReportPush;
				break;
			}
			case 458u:
			{
				PlayEntityMontagePush playEntityMontagePush = new PlayEntityMontagePush();
				if (messageCase_ == MessageOneofCase.PlayEntityMontagePush)
				{
					playEntityMontagePush.MergeFrom(PlayEntityMontagePush);
				}
				input.ReadMessage((IMessage)(object)playEntityMontagePush);
				PlayEntityMontagePush = playEntityMontagePush;
				break;
			}
			case 466u:
			{
				BeforeHitPush beforeHitPush = new BeforeHitPush();
				if (messageCase_ == MessageOneofCase.BeforeHitPush)
				{
					beforeHitPush.MergeFrom(BeforeHitPush);
				}
				input.ReadMessage((IMessage)(object)beforeHitPush);
				BeforeHitPush = beforeHitPush;
				break;
			}
			case 474u:
			{
				NewLinkBurstPush newLinkBurstPush = new NewLinkBurstPush();
				if (messageCase_ == MessageOneofCase.NewLinkBurstPush)
				{
					newLinkBurstPush.MergeFrom(NewLinkBurstPush);
				}
				input.ReadMessage((IMessage)(object)newLinkBurstPush);
				NewLinkBurstPush = newLinkBurstPush;
				break;
			}
			case 482u:
			{
				RefreshBuffDurationPush refreshBuffDurationPush = new RefreshBuffDurationPush();
				if (messageCase_ == MessageOneofCase.RefreshBuffDurationPush)
				{
					refreshBuffDurationPush.MergeFrom(RefreshBuffDurationPush);
				}
				input.ReadMessage((IMessage)(object)refreshBuffDurationPush);
				RefreshBuffDurationPush = refreshBuffDurationPush;
				break;
			}
			case 490u:
			{
				RoleGoDownPush roleGoDownPush = new RoleGoDownPush();
				if (messageCase_ == MessageOneofCase.RoleGoDownPush)
				{
					roleGoDownPush.MergeFrom(RoleGoDownPush);
				}
				input.ReadMessage((IMessage)(object)roleGoDownPush);
				RoleGoDownPush = roleGoDownPush;
				break;
			}
			case 498u:
			{
				FsmConditionPassPush fsmConditionPassPush = new FsmConditionPassPush();
				if (messageCase_ == MessageOneofCase.FsmConditionPassPush)
				{
					fsmConditionPassPush.MergeFrom(FsmConditionPassPush);
				}
				input.ReadMessage((IMessage)(object)fsmConditionPassPush);
				FsmConditionPassPush = fsmConditionPassPush;
				break;
			}
			case 506u:
			{
				BuffEffectExecutePush buffEffectExecutePush = new BuffEffectExecutePush();
				if (messageCase_ == MessageOneofCase.BuffEffectExecutePush)
				{
					buffEffectExecutePush.MergeFrom(BuffEffectExecutePush);
				}
				input.ReadMessage((IMessage)(object)buffEffectExecutePush);
				BuffEffectExecutePush = buffEffectExecutePush;
				break;
			}
			case 514u:
			{
				VisionTriggerPush visionTriggerPush = new VisionTriggerPush();
				if (messageCase_ == MessageOneofCase.VisionTriggerPush)
				{
					visionTriggerPush.MergeFrom(VisionTriggerPush);
				}
				input.ReadMessage((IMessage)(object)visionTriggerPush);
				VisionTriggerPush = visionTriggerPush;
				break;
			}
			case 522u:
			{
				MotorIsEnablePush motorIsEnablePush = new MotorIsEnablePush();
				if (messageCase_ == MessageOneofCase.MotorIsEnablePush)
				{
					motorIsEnablePush.MergeFrom(MotorIsEnablePush);
				}
				input.ReadMessage((IMessage)(object)motorIsEnablePush);
				MotorIsEnablePush = motorIsEnablePush;
				break;
			}
			case 530u:
			{
				MotorSummonAndRidePush motorSummonAndRidePush = new MotorSummonAndRidePush();
				if (messageCase_ == MessageOneofCase.MotorSummonAndRidePush)
				{
					motorSummonAndRidePush.MergeFrom(MotorSummonAndRidePush);
				}
				input.ReadMessage((IMessage)(object)motorSummonAndRidePush);
				MotorSummonAndRidePush = motorSummonAndRidePush;
				break;
			}
			case 538u:
			{
				BulletPatternPush bulletPatternPush = new BulletPatternPush();
				if (messageCase_ == MessageOneofCase.BulletPatternPush)
				{
					bulletPatternPush.MergeFrom(BulletPatternPush);
				}
				input.ReadMessage((IMessage)(object)bulletPatternPush);
				BulletPatternPush = bulletPatternPush;
				break;
			}
			case 546u:
			{
				QuickHackRamVerifyPush quickHackRamVerifyPush = new QuickHackRamVerifyPush();
				if (messageCase_ == MessageOneofCase.QuickHackRamVerifyPush)
				{
					quickHackRamVerifyPush.MergeFrom(QuickHackRamVerifyPush);
				}
				input.ReadMessage((IMessage)(object)quickHackRamVerifyPush);
				QuickHackRamVerifyPush = quickHackRamVerifyPush;
				break;
			}
			case 554u:
			{
				QuickHackOpenPush quickHackOpenPush = new QuickHackOpenPush();
				if (messageCase_ == MessageOneofCase.QuickHackOpenPush)
				{
					quickHackOpenPush.MergeFrom(QuickHackOpenPush);
				}
				input.ReadMessage((IMessage)(object)quickHackOpenPush);
				QuickHackOpenPush = quickHackOpenPush;
				break;
			}
			case 562u:
			{
				DodgeInfoPush dodgeInfoPush = new DodgeInfoPush();
				if (messageCase_ == MessageOneofCase.DodgeInfoPush)
				{
					dodgeInfoPush.MergeFrom(DodgeInfoPush);
				}
				input.ReadMessage((IMessage)(object)dodgeInfoPush);
				DodgeInfoPush = dodgeInfoPush;
				break;
			}
			case 578u:
			{
				RoleTrialSceneRollbackPush roleTrialSceneRollbackPush = new RoleTrialSceneRollbackPush();
				if (messageCase_ == MessageOneofCase.RoleTrialSceneRollbackPush)
				{
					roleTrialSceneRollbackPush.MergeFrom(RoleTrialSceneRollbackPush);
				}
				input.ReadMessage((IMessage)(object)roleTrialSceneRollbackPush);
				RoleTrialSceneRollbackPush = roleTrialSceneRollbackPush;
				break;
			}
			case 586u:
			{
				AiTakeControlPush aiTakeControlPush = new AiTakeControlPush();
				if (messageCase_ == MessageOneofCase.AiTakeControlPush)
				{
					aiTakeControlPush.MergeFrom(AiTakeControlPush);
				}
				input.ReadMessage((IMessage)(object)aiTakeControlPush);
				AiTakeControlPush = aiTakeControlPush;
				break;
			}
			case 594u:
			{
				ActivateLimitResourcePush activateLimitResourcePush = new ActivateLimitResourcePush();
				if (messageCase_ == MessageOneofCase.ActivateLimitResourcePush)
				{
					activateLimitResourcePush.MergeFrom(ActivateLimitResourcePush);
				}
				input.ReadMessage((IMessage)(object)activateLimitResourcePush);
				ActivateLimitResourcePush = activateLimitResourcePush;
				break;
			}
			case 610u:
			{
				SwitchMechaModePush switchMechaModePush = new SwitchMechaModePush();
				if (messageCase_ == MessageOneofCase.SwitchMechaModePush)
				{
					switchMechaModePush.MergeFrom(SwitchMechaModePush);
				}
				input.ReadMessage((IMessage)(object)switchMechaModePush);
				SwitchMechaModePush = switchMechaModePush;
				break;
			}
			case 618u:
			{
				BattleNetEventPush battleNetEventPush = new BattleNetEventPush();
				if (messageCase_ == MessageOneofCase.BattleNetEventPush)
				{
					battleNetEventPush.MergeFrom(BattleNetEventPush);
				}
				input.ReadMessage((IMessage)(object)battleNetEventPush);
				BattleNetEventPush = battleNetEventPush;
				break;
			}
			}
		}
	}
}
