using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartCompetitorStrategies : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Mode301Strategy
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

	public int Mode501Strategy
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

	public int Mode701Strategy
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartCompetitorStrategies GetRootAsIDartCompetitorStrategies(ByteBuffer _bb)
	{
		return GetRootAsIDartCompetitorStrategies(_bb, default);
	}

	public static IDartCompetitorStrategies GetRootAsIDartCompetitorStrategies(ByteBuffer _bb, IDartCompetitorStrategies obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartCompetitorStrategies __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartCompetitorStrategies> CreateIDartCompetitorStrategies(FlatBufferBuilder builder, int Mode301Strategy = 0, int Mode501Strategy = 0, int Mode701Strategy = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMode701Strategy(builder, Mode701Strategy);
		AddMode501Strategy(builder, Mode501Strategy);
		AddMode301Strategy(builder, Mode301Strategy);
		return EndIDartCompetitorStrategies(builder);
	}

	public static void StartIDartCompetitorStrategies(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMode301Strategy(FlatBufferBuilder builder, int mode301Strategy)
	{
		builder.AddInt(0, mode301Strategy, 0);
	}

	public static void AddMode501Strategy(FlatBufferBuilder builder, int mode501Strategy)
	{
		builder.AddInt(1, mode501Strategy, 0);
	}

	public static void AddMode701Strategy(FlatBufferBuilder builder, int mode701Strategy)
	{
		builder.AddInt(2, mode701Strategy, 0);
	}

	public static Offset<IDartCompetitorStrategies> EndIDartCompetitorStrategies(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartCompetitorStrategies>(builder.EndTable());
	}

	public IDartCompetitorStrategiesT UnPack()
	{
		IDartCompetitorStrategiesT dartCompetitorStrategiesT = new IDartCompetitorStrategiesT();
		UnPackTo(dartCompetitorStrategiesT);
		return dartCompetitorStrategiesT;
	}

	public void UnPackTo(IDartCompetitorStrategiesT _o)
	{
		_o.Mode301Strategy = Mode301Strategy;
		_o.Mode501Strategy = Mode501Strategy;
		_o.Mode701Strategy = Mode701Strategy;
	}

	public static Offset<IDartCompetitorStrategies> Pack(FlatBufferBuilder builder, IDartCompetitorStrategiesT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartCompetitorStrategies(builder, _o.Mode301Strategy, _o.Mode501Strategy, _o.Mode701Strategy);
	}
}
