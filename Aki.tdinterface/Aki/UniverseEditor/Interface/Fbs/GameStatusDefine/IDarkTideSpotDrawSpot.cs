using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IDarkTideSpotDrawSpot : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MapSpotEntityConfId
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

	public int PrefabSpotConfId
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

	public static IDarkTideSpotDrawSpot GetRootAsIDarkTideSpotDrawSpot(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSpotDrawSpot(_bb, default);
	}

	public static IDarkTideSpotDrawSpot GetRootAsIDarkTideSpotDrawSpot(ByteBuffer _bb, IDarkTideSpotDrawSpot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSpotDrawSpot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideSpotDrawSpot> CreateIDarkTideSpotDrawSpot(FlatBufferBuilder builder, int MapSpotEntityConfId = 0, int PrefabSpotConfId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPrefabSpotConfId(builder, PrefabSpotConfId);
		AddMapSpotEntityConfId(builder, MapSpotEntityConfId);
		return EndIDarkTideSpotDrawSpot(builder);
	}

	public static void StartIDarkTideSpotDrawSpot(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMapSpotEntityConfId(FlatBufferBuilder builder, int mapSpotEntityConfId)
	{
		builder.AddInt(0, mapSpotEntityConfId, 0);
	}

	public static void AddPrefabSpotConfId(FlatBufferBuilder builder, int prefabSpotConfId)
	{
		builder.AddInt(1, prefabSpotConfId, 0);
	}

	public static Offset<IDarkTideSpotDrawSpot> EndIDarkTideSpotDrawSpot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSpotDrawSpot>(builder.EndTable());
	}

	public IDarkTideSpotDrawSpotT UnPack()
	{
		IDarkTideSpotDrawSpotT darkTideSpotDrawSpotT = new IDarkTideSpotDrawSpotT();
		UnPackTo(darkTideSpotDrawSpotT);
		return darkTideSpotDrawSpotT;
	}

	public void UnPackTo(IDarkTideSpotDrawSpotT _o)
	{
		_o.MapSpotEntityConfId = MapSpotEntityConfId;
		_o.PrefabSpotConfId = PrefabSpotConfId;
	}

	public static Offset<IDarkTideSpotDrawSpot> Pack(FlatBufferBuilder builder, IDarkTideSpotDrawSpotT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideSpotDrawSpot(builder, _o.MapSpotEntityConfId, _o.PrefabSpotConfId);
	}
}
