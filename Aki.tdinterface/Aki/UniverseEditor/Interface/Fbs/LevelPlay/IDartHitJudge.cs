using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartHitJudge : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDartPreciseJudge? Precise
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDartPreciseJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDartScatterJudge? Scatter
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDartScatterJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDartMissJudge? Miss
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDartMissJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartHitJudge GetRootAsIDartHitJudge(ByteBuffer _bb)
	{
		return GetRootAsIDartHitJudge(_bb, default);
	}

	public static IDartHitJudge GetRootAsIDartHitJudge(ByteBuffer _bb, IDartHitJudge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartHitJudge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartHitJudge> CreateIDartHitJudge(FlatBufferBuilder builder, Offset<IDartPreciseJudge> PreciseOffset = default(Offset<IDartPreciseJudge>), Offset<IDartScatterJudge> ScatterOffset = default(Offset<IDartScatterJudge>), Offset<IDartMissJudge> MissOffset = default(Offset<IDartMissJudge>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMiss(builder, MissOffset);
		AddScatter(builder, ScatterOffset);
		AddPrecise(builder, PreciseOffset);
		return EndIDartHitJudge(builder);
	}

	public static void StartIDartHitJudge(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPrecise(FlatBufferBuilder builder, Offset<IDartPreciseJudge> preciseOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, preciseOffset.Value, 0);
	}

	public static void AddScatter(FlatBufferBuilder builder, Offset<IDartScatterJudge> scatterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, scatterOffset.Value, 0);
	}

	public static void AddMiss(FlatBufferBuilder builder, Offset<IDartMissJudge> missOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, missOffset.Value, 0);
	}

	public static Offset<IDartHitJudge> EndIDartHitJudge(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartHitJudge>(builder.EndTable());
	}

	public IDartHitJudgeT UnPack()
	{
		IDartHitJudgeT dartHitJudgeT = new IDartHitJudgeT();
		UnPackTo(dartHitJudgeT);
		return dartHitJudgeT;
	}

	public void UnPackTo(IDartHitJudgeT _o)
	{
		_o.Precise = (Precise.HasValue ? Precise.Value.UnPack() : null);
		_o.Scatter = (Scatter.HasValue ? Scatter.Value.UnPack() : null);
		_o.Miss = (Miss.HasValue ? Miss.Value.UnPack() : null);
	}

	public static Offset<IDartHitJudge> Pack(FlatBufferBuilder builder, IDartHitJudgeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDartPreciseJudge> preciseOffset = ((_o.Precise == null) ? default(Offset<IDartPreciseJudge>) : IDartPreciseJudge.Pack(builder, _o.Precise));
		Offset<IDartScatterJudge> scatterOffset = ((_o.Scatter == null) ? default(Offset<IDartScatterJudge>) : IDartScatterJudge.Pack(builder, _o.Scatter));
		Offset<IDartMissJudge> missOffset = ((_o.Miss == null) ? default(Offset<IDartMissJudge>) : IDartMissJudge.Pack(builder, _o.Miss));
		return CreateIDartHitJudge(builder, preciseOffset, scatterOffset, missOffset);
	}
}
