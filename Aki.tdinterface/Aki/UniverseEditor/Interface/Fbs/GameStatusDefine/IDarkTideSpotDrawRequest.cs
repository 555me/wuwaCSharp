using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IDarkTideSpotDrawRequest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InstId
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

	public int GameTypeId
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

	public int Seed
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

	public static IDarkTideSpotDrawRequest GetRootAsIDarkTideSpotDrawRequest(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSpotDrawRequest(_bb, default);
	}

	public static IDarkTideSpotDrawRequest GetRootAsIDarkTideSpotDrawRequest(ByteBuffer _bb, IDarkTideSpotDrawRequest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSpotDrawRequest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideSpotDrawRequest> CreateIDarkTideSpotDrawRequest(FlatBufferBuilder builder, int InstId = 0, int GameTypeId = 0, int Seed = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSeed(builder, Seed);
		AddGameTypeId(builder, GameTypeId);
		AddInstId(builder, InstId);
		return EndIDarkTideSpotDrawRequest(builder);
	}

	public static void StartIDarkTideSpotDrawRequest(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddInstId(FlatBufferBuilder builder, int instId)
	{
		builder.AddInt(0, instId, 0);
	}

	public static void AddGameTypeId(FlatBufferBuilder builder, int gameTypeId)
	{
		builder.AddInt(1, gameTypeId, 0);
	}

	public static void AddSeed(FlatBufferBuilder builder, int seed)
	{
		builder.AddInt(2, seed, 0);
	}

	public static Offset<IDarkTideSpotDrawRequest> EndIDarkTideSpotDrawRequest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSpotDrawRequest>(builder.EndTable());
	}

	public IDarkTideSpotDrawRequestT UnPack()
	{
		IDarkTideSpotDrawRequestT darkTideSpotDrawRequestT = new IDarkTideSpotDrawRequestT();
		UnPackTo(darkTideSpotDrawRequestT);
		return darkTideSpotDrawRequestT;
	}

	public void UnPackTo(IDarkTideSpotDrawRequestT _o)
	{
		_o.InstId = InstId;
		_o.GameTypeId = GameTypeId;
		_o.Seed = Seed;
	}

	public static Offset<IDarkTideSpotDrawRequest> Pack(FlatBufferBuilder builder, IDarkTideSpotDrawRequestT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideSpotDrawRequest(builder, _o.InstId, _o.GameTypeId, _o.Seed);
	}
}
