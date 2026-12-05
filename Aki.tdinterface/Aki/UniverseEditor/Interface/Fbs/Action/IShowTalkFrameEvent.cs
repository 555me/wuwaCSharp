using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkFrameEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISequenceFrameEvent? FrameEvent
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISequenceFrameEvent).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IShowTalkFrameEventPosition? Position
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IShowTalkFrameEventPosition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTalkFrameEvent GetRootAsIShowTalkFrameEvent(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkFrameEvent(_bb, default);
	}

	public static IShowTalkFrameEvent GetRootAsIShowTalkFrameEvent(ByteBuffer _bb, IShowTalkFrameEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkFrameEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTalkFrameEvent> CreateIShowTalkFrameEvent(FlatBufferBuilder builder, Offset<ISequenceFrameEvent> FrameEventOffset = default(Offset<ISequenceFrameEvent>), Offset<IShowTalkFrameEventPosition> PositionOffset = default(Offset<IShowTalkFrameEventPosition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPosition(builder, PositionOffset);
		AddFrameEvent(builder, FrameEventOffset);
		return EndIShowTalkFrameEvent(builder);
	}

	public static void StartIShowTalkFrameEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFrameEvent(FlatBufferBuilder builder, Offset<ISequenceFrameEvent> frameEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, frameEventOffset.Value, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IShowTalkFrameEventPosition> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static Offset<IShowTalkFrameEvent> EndIShowTalkFrameEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalkFrameEvent>(builder.EndTable());
	}

	public IShowTalkFrameEventT UnPack()
	{
		IShowTalkFrameEventT showTalkFrameEventT = new IShowTalkFrameEventT();
		UnPackTo(showTalkFrameEventT);
		return showTalkFrameEventT;
	}

	public void UnPackTo(IShowTalkFrameEventT _o)
	{
		_o.FrameEvent = (FrameEvent.HasValue ? FrameEvent.Value.UnPack() : null);
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
	}

	public static Offset<IShowTalkFrameEvent> Pack(FlatBufferBuilder builder, IShowTalkFrameEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISequenceFrameEvent> frameEventOffset = ((_o.FrameEvent == null) ? default(Offset<ISequenceFrameEvent>) : ISequenceFrameEvent.Pack(builder, _o.FrameEvent));
		Offset<IShowTalkFrameEventPosition> positionOffset = ((_o.Position == null) ? default(Offset<IShowTalkFrameEventPosition>) : IShowTalkFrameEventPosition.Pack(builder, _o.Position));
		return CreateIShowTalkFrameEvent(builder, frameEventOffset, positionOffset);
	}
}
