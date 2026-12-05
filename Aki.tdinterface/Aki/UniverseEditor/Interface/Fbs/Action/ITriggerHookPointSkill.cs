using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerHookPointSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AssistCharacterId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HookEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EHookTriggerType SpecTriggerType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EHookTriggerType.Motor;
			}
			return (EHookTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITriggerHookPointSkill GetRootAsITriggerHookPointSkill(ByteBuffer _bb)
	{
		return GetRootAsITriggerHookPointSkill(_bb, default);
	}

	public static ITriggerHookPointSkill GetRootAsITriggerHookPointSkill(ByteBuffer _bb, ITriggerHookPointSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerHookPointSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerHookPointSkill> CreateITriggerHookPointSkill(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int AssistCharacterId = 0, int HookEntityId = 0, EHookTriggerType SpecTriggerType = EHookTriggerType.Motor, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHookEntityId(builder, HookEntityId);
		AddAssistCharacterId(builder, AssistCharacterId);
		AddNullMask(builder, NullMask);
		AddSpecTriggerType(builder, SpecTriggerType);
		AddType(builder, Type);
		return EndITriggerHookPointSkill(builder);
	}

	public static void StartITriggerHookPointSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssistCharacterId(FlatBufferBuilder builder, int assistCharacterId)
	{
		builder.AddInt(1, assistCharacterId, 0);
	}

	public static void AddHookEntityId(FlatBufferBuilder builder, int hookEntityId)
	{
		builder.AddInt(2, hookEntityId, 0);
	}

	public static void AddSpecTriggerType(FlatBufferBuilder builder, EHookTriggerType specTriggerType)
	{
		builder.AddByte(3, (byte)specTriggerType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITriggerHookPointSkill> EndITriggerHookPointSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerHookPointSkill>(builder.EndTable());
	}

	public ITriggerHookPointSkillT UnPack()
	{
		ITriggerHookPointSkillT triggerHookPointSkillT = new ITriggerHookPointSkillT();
		UnPackTo(triggerHookPointSkillT);
		return triggerHookPointSkillT;
	}

	public void UnPackTo(ITriggerHookPointSkillT _o)
	{
		_o.Type = Type;
		_o.AssistCharacterId = AssistCharacterId;
		_o.HookEntityId = HookEntityId;
		_o.SpecTriggerType = SpecTriggerType;
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerHookPointSkill> Pack(FlatBufferBuilder builder, ITriggerHookPointSkillT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITriggerHookPointSkill(builder, _o.Type, _o.AssistCharacterId, _o.HookEntityId, _o.SpecTriggerType, _o.NullMask);
	}
}
