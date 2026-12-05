using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartChampionOwnerInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartInteractType.Machine;
			}
			return (EDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CompetitorId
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

	public static IDartChampionOwnerInteractType GetRootAsIDartChampionOwnerInteractType(ByteBuffer _bb)
	{
		return GetRootAsIDartChampionOwnerInteractType(_bb, default);
	}

	public static IDartChampionOwnerInteractType GetRootAsIDartChampionOwnerInteractType(ByteBuffer _bb, IDartChampionOwnerInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartChampionOwnerInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartChampionOwnerInteractType> CreateIDartChampionOwnerInteractType(FlatBufferBuilder builder, EDartInteractType Type = EDartInteractType.Machine, int CompetitorId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCompetitorId(builder, CompetitorId);
		AddType(builder, Type);
		return EndIDartChampionOwnerInteractType(builder);
	}

	public static void StartIDartChampionOwnerInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDartInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompetitorId(FlatBufferBuilder builder, int competitorId)
	{
		builder.AddInt(1, competitorId, 0);
	}

	public static Offset<IDartChampionOwnerInteractType> EndIDartChampionOwnerInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartChampionOwnerInteractType>(builder.EndTable());
	}

	public IDartChampionOwnerInteractTypeT UnPack()
	{
		IDartChampionOwnerInteractTypeT dartChampionOwnerInteractTypeT = new IDartChampionOwnerInteractTypeT();
		UnPackTo(dartChampionOwnerInteractTypeT);
		return dartChampionOwnerInteractTypeT;
	}

	public void UnPackTo(IDartChampionOwnerInteractTypeT _o)
	{
		_o.Type = Type;
		_o.CompetitorId = CompetitorId;
	}

	public static Offset<IDartChampionOwnerInteractType> Pack(FlatBufferBuilder builder, IDartChampionOwnerInteractTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartChampionOwnerInteractType(builder, _o.Type, _o.CompetitorId);
	}
}
