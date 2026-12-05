using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventPianoUpdateSubtitle : IFlatbufferObject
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

	public IPlayFlow? Flow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableMove
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventPianoUpdateSubtitle GetRootAsIClientEventPianoUpdateSubtitle(ByteBuffer _bb)
	{
		return GetRootAsIClientEventPianoUpdateSubtitle(_bb, default);
	}

	public static IClientEventPianoUpdateSubtitle GetRootAsIClientEventPianoUpdateSubtitle(ByteBuffer _bb, IClientEventPianoUpdateSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventPianoUpdateSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventPianoUpdateSubtitle> CreateIClientEventPianoUpdateSubtitle(FlatBufferBuilder builder, EClientEventPianoEventType Type = EClientEventPianoEventType.UpdateSubtitle, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>), bool DisableMove = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFlow(builder, FlowOffset);
		AddDisableMove(builder, DisableMove);
		AddType(builder, Type);
		return EndIClientEventPianoUpdateSubtitle(builder);
	}

	public static void StartIClientEventPianoUpdateSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventPianoEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static void AddDisableMove(FlatBufferBuilder builder, bool disableMove)
	{
		builder.AddBool(2, disableMove, false);
	}

	public static Offset<IClientEventPianoUpdateSubtitle> EndIClientEventPianoUpdateSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventPianoUpdateSubtitle>(builder.EndTable());
	}

	public IClientEventPianoUpdateSubtitleT UnPack()
	{
		IClientEventPianoUpdateSubtitleT clientEventPianoUpdateSubtitleT = new IClientEventPianoUpdateSubtitleT();
		UnPackTo(clientEventPianoUpdateSubtitleT);
		return clientEventPianoUpdateSubtitleT;
	}

	public void UnPackTo(IClientEventPianoUpdateSubtitleT _o)
	{
		_o.Type = Type;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.DisableMove = DisableMove;
	}

	public static Offset<IClientEventPianoUpdateSubtitle> Pack(FlatBufferBuilder builder, IClientEventPianoUpdateSubtitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		return CreateIClientEventPianoUpdateSubtitle(builder, _o.Type, flowOffset, _o.DisableMove);
	}
}
