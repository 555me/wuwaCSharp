using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEasterEggTrackingEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackingEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackingEventType.EasterEgg;
			}
			return (ETrackingEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EasterEggId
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

	public static IEasterEggTrackingEvent GetRootAsIEasterEggTrackingEvent(ByteBuffer _bb)
	{
		return GetRootAsIEasterEggTrackingEvent(_bb, default);
	}

	public static IEasterEggTrackingEvent GetRootAsIEasterEggTrackingEvent(ByteBuffer _bb, IEasterEggTrackingEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEasterEggTrackingEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEasterEggTrackingEvent> CreateIEasterEggTrackingEvent(FlatBufferBuilder builder, ETrackingEventType Type = ETrackingEventType.EasterEgg, int EasterEggId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEasterEggId(builder, EasterEggId);
		AddType(builder, Type);
		return EndIEasterEggTrackingEvent(builder);
	}

	public static void StartIEasterEggTrackingEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackingEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEasterEggId(FlatBufferBuilder builder, int easterEggId)
	{
		builder.AddInt(1, easterEggId, 0);
	}

	public static Offset<IEasterEggTrackingEvent> EndIEasterEggTrackingEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEasterEggTrackingEvent>(builder.EndTable());
	}

	public IEasterEggTrackingEventT UnPack()
	{
		IEasterEggTrackingEventT easterEggTrackingEventT = new IEasterEggTrackingEventT();
		UnPackTo(easterEggTrackingEventT);
		return easterEggTrackingEventT;
	}

	public void UnPackTo(IEasterEggTrackingEventT _o)
	{
		_o.Type = Type;
		_o.EasterEggId = EasterEggId;
	}

	public static Offset<IEasterEggTrackingEvent> Pack(FlatBufferBuilder builder, IEasterEggTrackingEventT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEasterEggTrackingEvent(builder, _o.Type, _o.EasterEggId);
	}
}
