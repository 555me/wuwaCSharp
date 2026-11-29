using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecClientBattleAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TExecClientBattleOption ClientBattleOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TExecClientBattleOption.NONE;
			}
			return (TExecClientBattleOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExecClientBattleAction GetRootAsIExecClientBattleAction(ByteBuffer _bb)
	{
		return GetRootAsIExecClientBattleAction(_bb, default);
	}

	public static IExecClientBattleAction GetRootAsIExecClientBattleAction(ByteBuffer _bb, IExecClientBattleAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecClientBattleAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ClientBattleOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterMoveToPoint ClientBattleOptionAsIAssistCharacterMoveToPoint()
	{
		return this.ClientBattleOption<IAssistCharacterMoveToPoint>().Value;
	}

	public IAssistCharacterStopMoveToPoint ClientBattleOptionAsIAssistCharacterStopMoveToPoint()
	{
		return this.ClientBattleOption<IAssistCharacterStopMoveToPoint>().Value;
	}

	public IChangeAnimalEmotionBubble ClientBattleOptionAsIChangeAnimalEmotionBubble()
	{
		return this.ClientBattleOption<IChangeAnimalEmotionBubble>().Value;
	}

	public IClientGroupAiCommunicate ClientBattleOptionAsIClientGroupAiCommunicate()
	{
		return this.ClientBattleOption<IClientGroupAiCommunicate>().Value;
	}

	public IClientSendTagEventToControlCharacter ClientBattleOptionAsIClientSendTagEventToControlCharacter()
	{
		return this.ClientBattleOption<IClientSendTagEventToControlCharacter>().Value;
	}

	public IFollowShooterSkillSkill ClientBattleOptionAsIFollowShooterSkillSkill()
	{
		return this.ClientBattleOption<IFollowShooterSkillSkill>().Value;
	}

	public IMechExecute ClientBattleOptionAsIMechExecute()
	{
		return this.ClientBattleOption<IMechExecute>().Value;
	}

	public IMonsterNpcInteract ClientBattleOptionAsIMonsterNpcInteract()
	{
		return this.ClientBattleOption<IMonsterNpcInteract>().Value;
	}

	public IRoboSoldierSpecialTriggerHookSkill ClientBattleOptionAsIRoboSoldierSpecialTriggerHookSkill()
	{
		return this.ClientBattleOption<IRoboSoldierSpecialTriggerHookSkill>().Value;
	}

	public ITriggerHookPointSkill ClientBattleOptionAsITriggerHookPointSkill()
	{
		return this.ClientBattleOption<ITriggerHookPointSkill>().Value;
	}

	public ITriggerMotorSkill ClientBattleOptionAsITriggerMotorSkill()
	{
		return this.ClientBattleOption<ITriggerMotorSkill>().Value;
	}

	public static Offset<IExecClientBattleAction> CreateIExecClientBattleAction(FlatBufferBuilder builder, TExecClientBattleOption ClientBattleOption_type = TExecClientBattleOption.NONE, int ClientBattleOptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddClientBattleOption(builder, ClientBattleOptionOffset);
		AddClientBattleOptionType(builder, ClientBattleOption_type);
		return EndIExecClientBattleAction(builder);
	}

	public static void StartIExecClientBattleAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddClientBattleOptionType(FlatBufferBuilder builder, TExecClientBattleOption clientBattleOptionType)
	{
		builder.AddByte(0, (byte)clientBattleOptionType, (byte)0);
	}

	public static void AddClientBattleOption(FlatBufferBuilder builder, int clientBattleOptionOffset)
	{
		builder.AddOffset(1, clientBattleOptionOffset, 0);
	}

	public static Offset<IExecClientBattleAction> EndIExecClientBattleAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecClientBattleAction>(builder.EndTable());
	}

	public IExecClientBattleActionT UnPack()
	{
		IExecClientBattleActionT execClientBattleActionT = new IExecClientBattleActionT();
		UnPackTo(execClientBattleActionT);
		return execClientBattleActionT;
	}

	public void UnPackTo(IExecClientBattleActionT _o)
	{
		_o.ClientBattleOption = new TExecClientBattleOptionUnion();
		_o.ClientBattleOption.Type = ClientBattleOptionType;
		switch (ClientBattleOptionType)
		{
		case TExecClientBattleOption.IAssistCharacterMoveToPoint:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IAssistCharacterMoveToPoint>().HasValue ? this.ClientBattleOption<IAssistCharacterMoveToPoint>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IAssistCharacterStopMoveToPoint:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IAssistCharacterStopMoveToPoint>().HasValue ? this.ClientBattleOption<IAssistCharacterStopMoveToPoint>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IChangeAnimalEmotionBubble:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IChangeAnimalEmotionBubble>().HasValue ? this.ClientBattleOption<IChangeAnimalEmotionBubble>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IClientGroupAiCommunicate:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IClientGroupAiCommunicate>().HasValue ? this.ClientBattleOption<IClientGroupAiCommunicate>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IClientSendTagEventToControlCharacter:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IClientSendTagEventToControlCharacter>().HasValue ? this.ClientBattleOption<IClientSendTagEventToControlCharacter>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IFollowShooterSkillSkill:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IFollowShooterSkillSkill>().HasValue ? this.ClientBattleOption<IFollowShooterSkillSkill>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IMechExecute:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IMechExecute>().HasValue ? this.ClientBattleOption<IMechExecute>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IMonsterNpcInteract:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IMonsterNpcInteract>().HasValue ? this.ClientBattleOption<IMonsterNpcInteract>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.IRoboSoldierSpecialTriggerHookSkill:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<IRoboSoldierSpecialTriggerHookSkill>().HasValue ? this.ClientBattleOption<IRoboSoldierSpecialTriggerHookSkill>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.ITriggerHookPointSkill:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<ITriggerHookPointSkill>().HasValue ? this.ClientBattleOption<ITriggerHookPointSkill>().Value.UnPack() : null);
			break;
		case TExecClientBattleOption.ITriggerMotorSkill:
			_o.ClientBattleOption.Value = (this.ClientBattleOption<ITriggerMotorSkill>().HasValue ? this.ClientBattleOption<ITriggerMotorSkill>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IExecClientBattleAction> Pack(FlatBufferBuilder builder, IExecClientBattleActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TExecClientBattleOption clientBattleOption_type = ((_o.ClientBattleOption != null) ? _o.ClientBattleOption.Type : TExecClientBattleOption.NONE);
		int clientBattleOptionOffset = ((_o.ClientBattleOption != null) ? TExecClientBattleOptionUnion.Pack(builder, _o.ClientBattleOption) : 0);
		return CreateIExecClientBattleAction(builder, clientBattleOption_type, clientBattleOptionOffset);
	}
}
