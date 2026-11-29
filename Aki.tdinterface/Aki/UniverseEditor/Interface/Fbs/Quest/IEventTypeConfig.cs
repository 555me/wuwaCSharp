using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEventTypeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonEventType.VarValueChange;
			}
			return (ECommonEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEventTypeConfig GetRootAsIEventTypeConfig(ByteBuffer _bb)
	{
		return GetRootAsIEventTypeConfig(_bb, default);
	}

	public static IEventTypeConfig GetRootAsIEventTypeConfig(ByteBuffer _bb, IEventTypeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEventTypeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEventTypeConfig> CreateIEventTypeConfig(FlatBufferBuilder builder, ECommonEventType Type = ECommonEventType.VarValueChange)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEventTypeConfig(builder);
	}

	public static void StartIEventTypeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEventTypeConfig> EndIEventTypeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEventTypeConfig>(builder.EndTable());
	}

	public IEventTypeConfigT UnPack()
	{
		IEventTypeConfigT eventTypeConfigT = new IEventTypeConfigT();
		UnPackTo(eventTypeConfigT);
		return eventTypeConfigT;
	}

	public void UnPackTo(IEventTypeConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEventTypeConfig> Pack(FlatBufferBuilder builder, IEventTypeConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEventTypeConfig(builder, _o.Type);
	}
}
