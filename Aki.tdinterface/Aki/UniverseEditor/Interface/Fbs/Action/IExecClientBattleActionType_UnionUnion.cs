using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecClientBattleActionType_UnionUnion
{
	public IExecClientBattleActionType_Union Type { get; set; }

	public object Value { get; set; }

	public IExecClientBattleActionType_UnionUnion()
	{
		Type = IExecClientBattleActionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExecClientBattleActionTypeT AsIExecClientBattleActionType()
	{
		return As<IExecClientBattleActionTypeT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIExecClientBattleActionType(IExecClientBattleActionTypeT _iexecclientbattleactiontype)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IExecClientBattleActionType,
			Value = _iexecclientbattleactiontype
		};
	}

	public IClientSendTagEventToControlCharacterT AsIClientSendTagEventToControlCharacter()
	{
		return As<IClientSendTagEventToControlCharacterT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIClientSendTagEventToControlCharacter(IClientSendTagEventToControlCharacterT _iclientsendtageventtocontrolcharacter)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IClientSendTagEventToControlCharacter,
			Value = _iclientsendtageventtocontrolcharacter
		};
	}

	public ITriggerHookPointSkillT AsITriggerHookPointSkill()
	{
		return As<ITriggerHookPointSkillT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromITriggerHookPointSkill(ITriggerHookPointSkillT _itriggerhookpointskill)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.ITriggerHookPointSkill,
			Value = _itriggerhookpointskill
		};
	}

	public ITriggerMotorSkillT AsITriggerMotorSkill()
	{
		return As<ITriggerMotorSkillT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromITriggerMotorSkill(ITriggerMotorSkillT _itriggermotorskill)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.ITriggerMotorSkill,
			Value = _itriggermotorskill
		};
	}

	public IFollowShooterSkillSkillT AsIFollowShooterSkillSkill()
	{
		return As<IFollowShooterSkillSkillT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIFollowShooterSkillSkill(IFollowShooterSkillSkillT _ifollowshooterskillskill)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IFollowShooterSkillSkill,
			Value = _ifollowshooterskillskill
		};
	}

	public IClientGroupAiCommunicateT AsIClientGroupAiCommunicate()
	{
		return As<IClientGroupAiCommunicateT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIClientGroupAiCommunicate(IClientGroupAiCommunicateT _iclientgroupaicommunicate)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IClientGroupAiCommunicate,
			Value = _iclientgroupaicommunicate
		};
	}

	public IChangeAnimalEmotionBubbleT AsIChangeAnimalEmotionBubble()
	{
		return As<IChangeAnimalEmotionBubbleT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIChangeAnimalEmotionBubble(IChangeAnimalEmotionBubbleT _ichangeanimalemotionbubble)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IChangeAnimalEmotionBubble,
			Value = _ichangeanimalemotionbubble
		};
	}

	public IMonsterNpcInteractT AsIMonsterNpcInteract()
	{
		return As<IMonsterNpcInteractT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIMonsterNpcInteract(IMonsterNpcInteractT _imonsternpcinteract)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IMonsterNpcInteract,
			Value = _imonsternpcinteract
		};
	}

	public IRoboSoldierSpecialTriggerHookSkillT AsIRoboSoldierSpecialTriggerHookSkill()
	{
		return As<IRoboSoldierSpecialTriggerHookSkillT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIRoboSoldierSpecialTriggerHookSkill(IRoboSoldierSpecialTriggerHookSkillT _irobosoldierspecialtriggerhookskill)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IRoboSoldierSpecialTriggerHookSkill,
			Value = _irobosoldierspecialtriggerhookskill
		};
	}

	public IAssistCharacterMoveToPointT AsIAssistCharacterMoveToPoint()
	{
		return As<IAssistCharacterMoveToPointT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIAssistCharacterMoveToPoint(IAssistCharacterMoveToPointT _iassistcharactermovetopoint)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IAssistCharacterMoveToPoint,
			Value = _iassistcharactermovetopoint
		};
	}

	public IAssistCharacterStopMoveToPointT AsIAssistCharacterStopMoveToPoint()
	{
		return As<IAssistCharacterStopMoveToPointT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIAssistCharacterStopMoveToPoint(IAssistCharacterStopMoveToPointT _iassistcharacterstopmovetopoint)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IAssistCharacterStopMoveToPoint,
			Value = _iassistcharacterstopmovetopoint
		};
	}

	public IMechExecuteT AsIMechExecute()
	{
		return As<IMechExecuteT>();
	}

	public static IExecClientBattleActionType_UnionUnion FromIMechExecute(IMechExecuteT _imechexecute)
	{
		return new IExecClientBattleActionType_UnionUnion
		{
			Type = IExecClientBattleActionType_Union.IMechExecute,
			Value = _imechexecute
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExecClientBattleActionType_UnionUnion _o)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExecClientBattleActionType_Union.IExecClientBattleActionType => IExecClientBattleActionType.Pack(builder, _o.AsIExecClientBattleActionType()).Value, 
			IExecClientBattleActionType_Union.IClientSendTagEventToControlCharacter => IClientSendTagEventToControlCharacter.Pack(builder, _o.AsIClientSendTagEventToControlCharacter()).Value, 
			IExecClientBattleActionType_Union.ITriggerHookPointSkill => ITriggerHookPointSkill.Pack(builder, _o.AsITriggerHookPointSkill()).Value, 
			IExecClientBattleActionType_Union.ITriggerMotorSkill => ITriggerMotorSkill.Pack(builder, _o.AsITriggerMotorSkill()).Value, 
			IExecClientBattleActionType_Union.IFollowShooterSkillSkill => IFollowShooterSkillSkill.Pack(builder, _o.AsIFollowShooterSkillSkill()).Value, 
			IExecClientBattleActionType_Union.IClientGroupAiCommunicate => IClientGroupAiCommunicate.Pack(builder, _o.AsIClientGroupAiCommunicate()).Value, 
			IExecClientBattleActionType_Union.IChangeAnimalEmotionBubble => IChangeAnimalEmotionBubble.Pack(builder, _o.AsIChangeAnimalEmotionBubble()).Value, 
			IExecClientBattleActionType_Union.IMonsterNpcInteract => IMonsterNpcInteract.Pack(builder, _o.AsIMonsterNpcInteract()).Value, 
			IExecClientBattleActionType_Union.IRoboSoldierSpecialTriggerHookSkill => IRoboSoldierSpecialTriggerHookSkill.Pack(builder, _o.AsIRoboSoldierSpecialTriggerHookSkill()).Value, 
			IExecClientBattleActionType_Union.IAssistCharacterMoveToPoint => IAssistCharacterMoveToPoint.Pack(builder, _o.AsIAssistCharacterMoveToPoint()).Value, 
			IExecClientBattleActionType_Union.IAssistCharacterStopMoveToPoint => IAssistCharacterStopMoveToPoint.Pack(builder, _o.AsIAssistCharacterStopMoveToPoint()).Value, 
			IExecClientBattleActionType_Union.IMechExecute => IMechExecute.Pack(builder, _o.AsIMechExecute()).Value, 
			_ => 0, 
		};
	}
}
