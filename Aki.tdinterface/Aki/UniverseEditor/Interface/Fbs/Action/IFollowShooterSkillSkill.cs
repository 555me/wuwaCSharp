using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFollowShooterSkillSkill : IFlatbufferObject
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

	public int SkillId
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

	public static IFollowShooterSkillSkill GetRootAsIFollowShooterSkillSkill(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterSkillSkill(_bb, default);
	}

	public static IFollowShooterSkillSkill GetRootAsIFollowShooterSkillSkill(ByteBuffer _bb, IFollowShooterSkillSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterSkillSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowShooterSkillSkill> CreateIFollowShooterSkillSkill(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int SkillId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSkillId(builder, SkillId);
		AddType(builder, Type);
		return EndIFollowShooterSkillSkill(builder);
	}

	public static void StartIFollowShooterSkillSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillId(FlatBufferBuilder builder, int skillId)
	{
		builder.AddInt(1, skillId, 0);
	}

	public static Offset<IFollowShooterSkillSkill> EndIFollowShooterSkillSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterSkillSkill>(builder.EndTable());
	}

	public IFollowShooterSkillSkillT UnPack()
	{
		IFollowShooterSkillSkillT followShooterSkillSkillT = new IFollowShooterSkillSkillT();
		UnPackTo(followShooterSkillSkillT);
		return followShooterSkillSkillT;
	}

	public void UnPackTo(IFollowShooterSkillSkillT _o)
	{
		_o.Type = Type;
		_o.SkillId = SkillId;
	}

	public static Offset<IFollowShooterSkillSkill> Pack(FlatBufferBuilder builder, IFollowShooterSkillSkillT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowShooterSkillSkill(builder, _o.Type, _o.SkillId);
	}
}
