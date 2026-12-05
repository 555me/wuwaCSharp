using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFirstRoundsCondition : IFlatbufferObject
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

	public int Round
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

	public static IFirstRoundsCondition GetRootAsIFirstRoundsCondition(ByteBuffer _bb)
	{
		return GetRootAsIFirstRoundsCondition(_bb, default);
	}

	public static IFirstRoundsCondition GetRootAsIFirstRoundsCondition(ByteBuffer _bb, IFirstRoundsCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFirstRoundsCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFirstRoundsCondition> CreateIFirstRoundsCondition(FlatBufferBuilder builder, EDartSkillConditionType Type = EDartSkillConditionType.RemainScoreGe, int Round = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRound(builder, Round);
		AddType(builder, Type);
		return EndIFirstRoundsCondition(builder);
	}

	public static void StartIFirstRoundsCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRound(FlatBufferBuilder builder, int round)
	{
		builder.AddInt(1, round, 0);
	}

	public static Offset<IFirstRoundsCondition> EndIFirstRoundsCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFirstRoundsCondition>(builder.EndTable());
	}

	public IFirstRoundsConditionT UnPack()
	{
		IFirstRoundsConditionT firstRoundsConditionT = new IFirstRoundsConditionT();
		UnPackTo(firstRoundsConditionT);
		return firstRoundsConditionT;
	}

	public void UnPackTo(IFirstRoundsConditionT _o)
	{
		_o.Type = Type;
		_o.Round = Round;
	}

	public static Offset<IFirstRoundsCondition> Pack(FlatBufferBuilder builder, IFirstRoundsConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFirstRoundsCondition(builder, _o.Type, _o.Round);
	}
}
