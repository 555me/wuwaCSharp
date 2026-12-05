using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRecordDungeonEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IRecordTimeStampType? EventConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IRecordTimeStampType).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecordDungeonEvent GetRootAsIRecordDungeonEvent(ByteBuffer _bb)
	{
		return GetRootAsIRecordDungeonEvent(_bb, default);
	}

	public static IRecordDungeonEvent GetRootAsIRecordDungeonEvent(ByteBuffer _bb, IRecordDungeonEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecordDungeonEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRecordDungeonEvent> CreateIRecordDungeonEvent(FlatBufferBuilder builder, Offset<IRecordTimeStampType> EventConfigOffset = default(Offset<IRecordTimeStampType>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEventConfig(builder, EventConfigOffset);
		return EndIRecordDungeonEvent(builder);
	}

	public static void StartIRecordDungeonEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEventConfig(FlatBufferBuilder builder, Offset<IRecordTimeStampType> eventConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, eventConfigOffset.Value, 0);
	}

	public static Offset<IRecordDungeonEvent> EndIRecordDungeonEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecordDungeonEvent>(builder.EndTable());
	}

	public IRecordDungeonEventT UnPack()
	{
		IRecordDungeonEventT recordDungeonEventT = new IRecordDungeonEventT();
		UnPackTo(recordDungeonEventT);
		return recordDungeonEventT;
	}

	public void UnPackTo(IRecordDungeonEventT _o)
	{
		_o.EventConfig = (EventConfig.HasValue ? EventConfig.Value.UnPack() : null);
	}

	public static Offset<IRecordDungeonEvent> Pack(FlatBufferBuilder builder, IRecordDungeonEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRecordTimeStampType> eventConfigOffset = ((_o.EventConfig == null) ? default(Offset<IRecordTimeStampType>) : IRecordTimeStampType.Pack(builder, _o.EventConfig));
		return CreateIRecordDungeonEvent(builder, eventConfigOffset);
	}
}
