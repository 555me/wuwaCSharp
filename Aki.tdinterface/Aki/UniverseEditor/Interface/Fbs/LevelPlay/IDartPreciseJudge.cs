using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartPreciseJudge : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartPreciseJudge GetRootAsIDartPreciseJudge(ByteBuffer _bb)
	{
		return GetRootAsIDartPreciseJudge(_bb, default);
	}

	public static IDartPreciseJudge GetRootAsIDartPreciseJudge(ByteBuffer _bb, IDartPreciseJudge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartPreciseJudge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartPreciseJudge> CreateIDartPreciseJudge(FlatBufferBuilder builder, int Probability = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddProbability(builder, Probability);
		return EndIDartPreciseJudge(builder);
	}

	public static void StartIDartPreciseJudge(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddProbability(FlatBufferBuilder builder, int probability)
	{
		builder.AddInt(0, probability, 0);
	}

	public static Offset<IDartPreciseJudge> EndIDartPreciseJudge(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartPreciseJudge>(builder.EndTable());
	}

	public IDartPreciseJudgeT UnPack()
	{
		IDartPreciseJudgeT dartPreciseJudgeT = new IDartPreciseJudgeT();
		UnPackTo(dartPreciseJudgeT);
		return dartPreciseJudgeT;
	}

	public void UnPackTo(IDartPreciseJudgeT _o)
	{
		_o.Probability = Probability;
	}

	public static Offset<IDartPreciseJudge> Pack(FlatBufferBuilder builder, IDartPreciseJudgeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartPreciseJudge(builder, _o.Probability);
	}
}
