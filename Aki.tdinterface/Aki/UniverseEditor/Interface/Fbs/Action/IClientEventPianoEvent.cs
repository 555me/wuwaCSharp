using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventPianoEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventPianoEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventPianoEventType.UpdateSubtitle;
			}
			return (EClientEventPianoEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventPianoEvent GetRootAsIClientEventPianoEvent(ByteBuffer _bb)
	{
		return GetRootAsIClientEventPianoEvent(_bb, default);
	}

	public static IClientEventPianoEvent GetRootAsIClientEventPianoEvent(ByteBuffer _bb, IClientEventPianoEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventPianoEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventPianoEvent> CreateIClientEventPianoEvent(FlatBufferBuilder builder, EClientEventPianoEventType Type = EClientEventPianoEventType.UpdateSubtitle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientEventPianoEvent(builder);
	}

	public static void StartIClientEventPianoEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventPianoEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientEventPianoEvent> EndIClientEventPianoEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventPianoEvent>(builder.EndTable());
	}

	public IClientEventPianoEventT UnPack()
	{
		IClientEventPianoEventT clientEventPianoEventT = new IClientEventPianoEventT();
		UnPackTo(clientEventPianoEventT);
		return clientEventPianoEventT;
	}

	public void UnPackTo(IClientEventPianoEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientEventPianoEvent> Pack(FlatBufferBuilder builder, IClientEventPianoEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientEventPianoEvent(builder, _o.Type);
	}
}
