using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerMotorSkill : IFlatbufferObject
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

	public int MotorSkillId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITriggerMotorSkill GetRootAsITriggerMotorSkill(ByteBuffer _bb)
	{
		return GetRootAsITriggerMotorSkill(_bb, default);
	}

	public static ITriggerMotorSkill GetRootAsITriggerMotorSkill(ByteBuffer _bb, ITriggerMotorSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerMotorSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerMotorSkill> CreateITriggerMotorSkill(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int MotorSkillId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMotorSkillId(builder, MotorSkillId);
		AddType(builder, Type);
		return EndITriggerMotorSkill(builder);
	}

	public static void StartITriggerMotorSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMotorSkillId(FlatBufferBuilder builder, int motorSkillId)
	{
		builder.AddInt(1, motorSkillId, 0);
	}

	public static Offset<ITriggerMotorSkill> EndITriggerMotorSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerMotorSkill>(builder.EndTable());
	}

	public ITriggerMotorSkillT UnPack()
	{
		ITriggerMotorSkillT triggerMotorSkillT = new ITriggerMotorSkillT();
		UnPackTo(triggerMotorSkillT);
		return triggerMotorSkillT;
	}

	public void UnPackTo(ITriggerMotorSkillT _o)
	{
		_o.Type = Type;
		_o.MotorSkillId = MotorSkillId;
	}

	public static Offset<ITriggerMotorSkill> Pack(FlatBufferBuilder builder, ITriggerMotorSkillT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITriggerMotorSkill(builder, _o.Type, _o.MotorSkillId);
	}
}
