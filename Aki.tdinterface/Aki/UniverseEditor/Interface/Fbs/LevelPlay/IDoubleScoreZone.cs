using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDoubleScoreZone : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartboardZoneType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartboardZoneType.CenterBull;
			}
			return (EDartboardZoneType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Score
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDoubleScoreZone GetRootAsIDoubleScoreZone(ByteBuffer _bb)
	{
		return GetRootAsIDoubleScoreZone(_bb, default);
	}

	public static IDoubleScoreZone GetRootAsIDoubleScoreZone(ByteBuffer _bb, IDoubleScoreZone obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDoubleScoreZone __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDoubleScoreZone> CreateIDoubleScoreZone(FlatBufferBuilder builder, EDartboardZoneType Type = EDartboardZoneType.CenterBull, int Score = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddScore(builder, Score);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIDoubleScoreZone(builder);
	}

	public static void StartIDoubleScoreZone(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EDartboardZoneType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScore(FlatBufferBuilder builder, int score)
	{
		builder.AddInt(1, score, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDoubleScoreZone> EndIDoubleScoreZone(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDoubleScoreZone>(builder.EndTable());
	}

	public IDoubleScoreZoneT UnPack()
	{
		IDoubleScoreZoneT doubleScoreZoneT = new IDoubleScoreZoneT();
		UnPackTo(doubleScoreZoneT);
		return doubleScoreZoneT;
	}

	public void UnPackTo(IDoubleScoreZoneT _o)
	{
		_o.Type = Type;
		_o.Score = Score;
		_o.NullMask = NullMask;
	}

	public static Offset<IDoubleScoreZone> Pack(FlatBufferBuilder builder, IDoubleScoreZoneT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDoubleScoreZone(builder, _o.Type, _o.Score, _o.NullMask);
	}
}
