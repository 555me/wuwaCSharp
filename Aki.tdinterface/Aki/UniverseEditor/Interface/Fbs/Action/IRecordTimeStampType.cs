using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRecordTimeStampType : IFlatbufferObject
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

	public ETimeStampType TimeStampType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETimeStampType.DungeonBegin;
			}
			return (ETimeStampType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecordTimeStampType GetRootAsIRecordTimeStampType(ByteBuffer _bb)
	{
		return GetRootAsIRecordTimeStampType(_bb, default);
	}

	public static IRecordTimeStampType GetRootAsIRecordTimeStampType(ByteBuffer _bb, IRecordTimeStampType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecordTimeStampType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRecordTimeStampType> CreateIRecordTimeStampType(FlatBufferBuilder builder, EDungeonEventType Type = EDungeonEventType.RecordTimeStamp, ETimeStampType TimeStampType = ETimeStampType.DungeonBegin)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTimeStampType(builder, TimeStampType);
		AddType(builder, Type);
		return EndIRecordTimeStampType(builder);
	}

	public static void StartIRecordTimeStampType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDungeonEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTimeStampType(FlatBufferBuilder builder, ETimeStampType timeStampType)
	{
		builder.AddByte(1, (byte)timeStampType, (byte)0);
	}

	public static Offset<IRecordTimeStampType> EndIRecordTimeStampType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecordTimeStampType>(builder.EndTable());
	}

	public IRecordTimeStampTypeT UnPack()
	{
		IRecordTimeStampTypeT recordTimeStampTypeT = new IRecordTimeStampTypeT();
		UnPackTo(recordTimeStampTypeT);
		return recordTimeStampTypeT;
	}

	public void UnPackTo(IRecordTimeStampTypeT _o)
	{
		_o.Type = Type;
		_o.TimeStampType = TimeStampType;
	}

	public static Offset<IRecordTimeStampType> Pack(FlatBufferBuilder builder, IRecordTimeStampTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRecordTimeStampType(builder, _o.Type, _o.TimeStampType);
	}
}
