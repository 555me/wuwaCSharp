using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartMissJudge : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Probability
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Range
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

	public static IDartMissJudge GetRootAsIDartMissJudge(ByteBuffer _bb)
	{
		return GetRootAsIDartMissJudge(_bb, default);
	}

	public static IDartMissJudge GetRootAsIDartMissJudge(ByteBuffer _bb, IDartMissJudge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartMissJudge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartMissJudge> CreateIDartMissJudge(FlatBufferBuilder builder, int Probability = 0, int Range = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRange(builder, Range);
		AddProbability(builder, Probability);
		return EndIDartMissJudge(builder);
	}

	public static void StartIDartMissJudge(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddProbability(FlatBufferBuilder builder, int probability)
	{
		builder.AddInt(0, probability, 0);
	}

	public static void AddRange(FlatBufferBuilder builder, int range)
	{
		builder.AddInt(1, range, 0);
	}

	public static Offset<IDartMissJudge> EndIDartMissJudge(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartMissJudge>(builder.EndTable());
	}

	public IDartMissJudgeT UnPack()
	{
		IDartMissJudgeT dartMissJudgeT = new IDartMissJudgeT();
		UnPackTo(dartMissJudgeT);
		return dartMissJudgeT;
	}

	public void UnPackTo(IDartMissJudgeT _o)
	{
		_o.Probability = Probability;
		_o.Range = Range;
	}

	public static Offset<IDartMissJudge> Pack(FlatBufferBuilder builder, IDartMissJudgeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartMissJudge(builder, _o.Probability, _o.Range);
	}
}
