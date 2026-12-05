using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDungeonEventType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDungeonEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDungeonEventType.RecordTimeStamp;
			}
			return (EDungeonEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDungeonEventType GetRootAsIDungeonEventType(ByteBuffer _bb)
	{
		return GetRootAsIDungeonEventType(_bb, default);
	}

	public static IDungeonEventType GetRootAsIDungeonEventType(ByteBuffer _bb, IDungeonEventType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDungeonEventType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDungeonEventType> CreateIDungeonEventType(FlatBufferBuilder builder, EDungeonEventType Type = EDungeonEventType.RecordTimeStamp)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDungeonEventType(builder);
	}

	public static void StartIDungeonEventType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDungeonEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDungeonEventType> EndIDungeonEventType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDungeonEventType>(builder.EndTable());
	}

	public IDungeonEventTypeT UnPack()
	{
		IDungeonEventTypeT dungeonEventTypeT = new IDungeonEventTypeT();
		UnPackTo(dungeonEventTypeT);
		return dungeonEventTypeT;
	}

	public void UnPackTo(IDungeonEventTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDungeonEventType> Pack(FlatBufferBuilder builder, IDungeonEventTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDungeonEventType(builder, _o.Type);
	}
}
