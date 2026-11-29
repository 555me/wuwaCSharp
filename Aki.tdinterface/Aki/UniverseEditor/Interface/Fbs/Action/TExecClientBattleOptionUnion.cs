using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TExecClientBattleOptionUnion
{
	public TExecClientBattleOption Type { get; set; }

	public object Value { get; set; }

	public TExecClientBattleOptionUnion()
	{
		Type = TExecClientBattleOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterMoveToPointT AsIAssistCharacterMoveToPoint()
	{
		return As<IAssistCharacterMoveToPointT>();
	}

	public static TExecClientBattleOptionUnion FromIAssistCharacterMoveToPoint(IAssistCharacterMoveToPointT _iassistcharactermovetopoint)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IAssistCharacterMoveToPoint,
			Value = _iassistcharactermovetopoint
		};
	}

	public IAssistCharacterStopMoveToPointT AsIAssistCharacterStopMoveToPoint()
	{
		return As<IAssistCharacterStopMoveToPointT>();
	}

	public static TExecClientBattleOptionUnion FromIAssistCharacterStopMoveToPoint(IAssistCharacterStopMoveToPointT _iassistcharacterstopmovetopoint)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IAssistCharacterStopMoveToPoint,
			Value = _iassistcharacterstopmovetopoint
		};
	}

	public IChangeAnimalEmotionBubbleT AsIChangeAnimalEmotionBubble()
	{
		return As<IChangeAnimalEmotionBubbleT>();
	}

	public static TExecClientBattleOptionUnion FromIChangeAnimalEmotionBubble(IChangeAnimalEmotionBubbleT _ichangeanimalemotionbubble)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IChangeAnimalEmotionBubble,
			Value = _ichangeanimalemotionbubble
		};
	}

	public IClientGroupAiCommunicateT AsIClientGroupAiCommunicate()
	{
		return As<IClientGroupAiCommunicateT>();
	}

	public static TExecClientBattleOptionUnion FromIClientGroupAiCommunicate(IClientGroupAiCommunicateT _iclientgroupaicommunicate)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IClientGroupAiCommunicate,
			Value = _iclientgroupaicommunicate
		};
	}

	public IClientSendTagEventToControlCharacterT AsIClientSendTagEventToControlCharacter()
	{
		return As<IClientSendTagEventToControlCharacterT>();
	}

	public static TExecClientBattleOptionUnion FromIClientSendTagEventToControlCharacter(IClientSendTagEventToControlCharacterT _iclientsendtageventtocontrolcharacter)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IClientSendTagEventToControlCharacter,
			Value = _iclientsendtageventtocontrolcharacter
		};
	}

	public IFollowShooterSkillSkillT AsIFollowShooterSkillSkill()
	{
		return As<IFollowShooterSkillSkillT>();
	}

	public static TExecClientBattleOptionUnion FromIFollowShooterSkillSkill(IFollowShooterSkillSkillT _ifollowshooterskillskill)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IFollowShooterSkillSkill,
			Value = _ifollowshooterskillskill
		};
	}

	public IMechExecuteT AsIMechExecute()
	{
		return As<IMechExecuteT>();
	}

	public static TExecClientBattleOptionUnion FromIMechExecute(IMechExecuteT _imechexecute)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IMechExecute,
			Value = _imechexecute
		};
	}

	public IMonsterNpcInteractT AsIMonsterNpcInteract()
	{
		return As<IMonsterNpcInteractT>();
	}

	public static TExecClientBattleOptionUnion FromIMonsterNpcInteract(IMonsterNpcInteractT _imonsternpcinteract)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IMonsterNpcInteract,
			Value = _imonsternpcinteract
		};
	}

	public IRoboSoldierSpecialTriggerHookSkillT AsIRoboSoldierSpecialTriggerHookSkill()
	{
		return As<IRoboSoldierSpecialTriggerHookSkillT>();
	}

	public static TExecClientBattleOptionUnion FromIRoboSoldierSpecialTriggerHookSkill(IRoboSoldierSpecialTriggerHookSkillT _irobosoldierspecialtriggerhookskill)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.IRoboSoldierSpecialTriggerHookSkill,
			Value = _irobosoldierspecialtriggerhookskill
		};
	}

	public ITriggerHookPointSkillT AsITriggerHookPointSkill()
	{
		return As<ITriggerHookPointSkillT>();
	}

	public static TExecClientBattleOptionUnion FromITriggerHookPointSkill(ITriggerHookPointSkillT _itriggerhookpointskill)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.ITriggerHookPointSkill,
			Value = _itriggerhookpointskill
		};
	}

	public ITriggerMotorSkillT AsITriggerMotorSkill()
	{
		return As<ITriggerMotorSkillT>();
	}

	public static TExecClientBattleOptionUnion FromITriggerMotorSkill(ITriggerMotorSkillT _itriggermotorskill)
	{
		return new TExecClientBattleOptionUnion
		{
			Type = TExecClientBattleOption.ITriggerMotorSkill,
			Value = _itriggermotorskill
		};
	}

	public static int Pack(FlatBufferBuilder builder, TExecClientBattleOptionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TExecClientBattleOption.IAssistCharacterMoveToPoint => IAssistCharacterMoveToPoint.Pack(builder, _o.AsIAssistCharacterMoveToPoint()).Value, 
			TExecClientBattleOption.IAssistCharacterStopMoveToPoint => IAssistCharacterStopMoveToPoint.Pack(builder, _o.AsIAssistCharacterStopMoveToPoint()).Value, 
			TExecClientBattleOption.IChangeAnimalEmotionBubble => IChangeAnimalEmotionBubble.Pack(builder, _o.AsIChangeAnimalEmotionBubble()).Value, 
			TExecClientBattleOption.IClientGroupAiCommunicate => IClientGroupAiCommunicate.Pack(builder, _o.AsIClientGroupAiCommunicate()).Value, 
			TExecClientBattleOption.IClientSendTagEventToControlCharacter => IClientSendTagEventToControlCharacter.Pack(builder, _o.AsIClientSendTagEventToControlCharacter()).Value, 
			TExecClientBattleOption.IFollowShooterSkillSkill => IFollowShooterSkillSkill.Pack(builder, _o.AsIFollowShooterSkillSkill()).Value, 
			TExecClientBattleOption.IMechExecute => IMechExecute.Pack(builder, _o.AsIMechExecute()).Value, 
			TExecClientBattleOption.IMonsterNpcInteract => IMonsterNpcInteract.Pack(builder, _o.AsIMonsterNpcInteract()).Value, 
			TExecClientBattleOption.IRoboSoldierSpecialTriggerHookSkill => IRoboSoldierSpecialTriggerHookSkill.Pack(builder, _o.AsIRoboSoldierSpecialTriggerHookSkill()).Value, 
			TExecClientBattleOption.ITriggerHookPointSkill => ITriggerHookPointSkill.Pack(builder, _o.AsITriggerHookPointSkill()).Value, 
			TExecClientBattleOption.ITriggerMotorSkill => ITriggerMotorSkill.Pack(builder, _o.AsITriggerMotorSkill()).Value, 
			_ => 0, 
		};
	}
}
