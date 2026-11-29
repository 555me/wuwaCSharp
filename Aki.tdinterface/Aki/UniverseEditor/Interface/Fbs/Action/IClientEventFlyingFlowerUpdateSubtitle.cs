using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventFlyingFlowerUpdateSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventFlyingFlowerEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventFlyingFlowerEventType.UpdateSubtitle;
			}
			return (EClientEventFlyingFlowerEventType)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventFlyingFlowerUpdateSubtitle GetRootAsIClientEventFlyingFlowerUpdateSubtitle(ByteBuffer _bb)
	{
		return GetRootAsIClientEventFlyingFlowerUpdateSubtitle(_bb, default);
	}

	public static IClientEventFlyingFlowerUpdateSubtitle GetRootAsIClientEventFlyingFlowerUpdateSubtitle(ByteBuffer _bb, IClientEventFlyingFlowerUpdateSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventFlyingFlowerUpdateSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventFlyingFlowerUpdateSubtitle> CreateIClientEventFlyingFlowerUpdateSubtitle(FlatBufferBuilder builder, EClientEventFlyingFlowerEventType Type = EClientEventFlyingFlowerEventType.UpdateSubtitle, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFlow(builder, FlowOffset);
		AddType(builder, Type);
		return EndIClientEventFlyingFlowerUpdateSubtitle(builder);
	}

	public static void StartIClientEventFlyingFlowerUpdateSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventFlyingFlowerEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static Offset<IClientEventFlyingFlowerUpdateSubtitle> EndIClientEventFlyingFlowerUpdateSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventFlyingFlowerUpdateSubtitle>(builder.EndTable());
	}

	public IClientEventFlyingFlowerUpdateSubtitleT UnPack()
	{
		IClientEventFlyingFlowerUpdateSubtitleT clientEventFlyingFlowerUpdateSubtitleT = new IClientEventFlyingFlowerUpdateSubtitleT();
		UnPackTo(clientEventFlyingFlowerUpdateSubtitleT);
		return clientEventFlyingFlowerUpdateSubtitleT;
	}

	public void UnPackTo(IClientEventFlyingFlowerUpdateSubtitleT _o)
	{
		_o.Type = Type;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
	}

	public static Offset<IClientEventFlyingFlowerUpdateSubtitle> Pack(FlatBufferBuilder builder, IClientEventFlyingFlowerUpdateSubtitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		return CreateIClientEventFlyingFlowerUpdateSubtitle(builder, _o.Type, flowOffset);
	}
}
