using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartSkillConditionType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillConditionType.RemainScoreGe;
			}
			return (EDartSkillConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartSkillConditionType GetRootAsIDartSkillConditionType(ByteBuffer _bb)
	{
		return GetRootAsIDartSkillConditionType(_bb, default);
	}

	public static IDartSkillConditionType GetRootAsIDartSkillConditionType(ByteBuffer _bb, IDartSkillConditionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartSkillConditionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartSkillConditionType> CreateIDartSkillConditionType(FlatBufferBuilder builder, EDartSkillConditionType Type = EDartSkillConditionType.RemainScoreGe)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDartSkillConditionType(builder);
	}

	public static void StartIDartSkillConditionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDartSkillConditionType> EndIDartSkillConditionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartSkillConditionType>(builder.EndTable());
	}

	public IDartSkillConditionTypeT UnPack()
	{
		IDartSkillConditionTypeT dartSkillConditionTypeT = new IDartSkillConditionTypeT();
		UnPackTo(dartSkillConditionTypeT);
		return dartSkillConditionTypeT;
	}

	public void UnPackTo(IDartSkillConditionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDartSkillConditionType> Pack(FlatBufferBuilder builder, IDartSkillConditionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartSkillConditionType(builder, _o.Type);
	}
}
