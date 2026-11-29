using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrackingEventTypeBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrackingEventTypeBase GetRootAsITrackingEventTypeBase(ByteBuffer _bb)
	{
		return GetRootAsITrackingEventTypeBase(_bb, default);
	}

	public static ITrackingEventTypeBase GetRootAsITrackingEventTypeBase(ByteBuffer _bb, ITrackingEventTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackingEventTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrackingEventTypeBase> CreateITrackingEventTypeBase(FlatBufferBuilder builder, ETrackingEventType Type = ETrackingEventType.EasterEgg)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrackingEventTypeBase(builder);
	}

	public static void StartITrackingEventTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackingEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrackingEventTypeBase> EndITrackingEventTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackingEventTypeBase>(builder.EndTable());
	}

	public ITrackingEventTypeBaseT UnPack()
	{
		ITrackingEventTypeBaseT trackingEventTypeBaseT = new ITrackingEventTypeBaseT();
		UnPackTo(trackingEventTypeBaseT);
		return trackingEventTypeBaseT;
	}

	public void UnPackTo(ITrackingEventTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrackingEventTypeBase> Pack(FlatBufferBuilder builder, ITrackingEventTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrackingEventTypeBase(builder, _o.Type);
	}
}
