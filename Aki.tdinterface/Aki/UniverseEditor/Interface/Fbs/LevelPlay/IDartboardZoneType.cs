using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartboardZoneType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartboardZoneType GetRootAsIDartboardZoneType(ByteBuffer _bb)
	{
		return GetRootAsIDartboardZoneType(_bb, default);
	}

	public static IDartboardZoneType GetRootAsIDartboardZoneType(ByteBuffer _bb, IDartboardZoneType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartboardZoneType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartboardZoneType> CreateIDartboardZoneType(FlatBufferBuilder builder, EDartboardZoneType Type = EDartboardZoneType.CenterBull)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDartboardZoneType(builder);
	}

	public static void StartIDartboardZoneType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDartboardZoneType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDartboardZoneType> EndIDartboardZoneType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartboardZoneType>(builder.EndTable());
	}

	public IDartboardZoneTypeT UnPack()
	{
		IDartboardZoneTypeT dartboardZoneTypeT = new IDartboardZoneTypeT();
		UnPackTo(dartboardZoneTypeT);
		return dartboardZoneTypeT;
	}

	public void UnPackTo(IDartboardZoneTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDartboardZoneType> Pack(FlatBufferBuilder builder, IDartboardZoneTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartboardZoneType(builder, _o.Type);
	}
}
