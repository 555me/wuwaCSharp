using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkFrameEventPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TalkItemId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Offset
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

	public static IShowTalkFrameEventPosition GetRootAsIShowTalkFrameEventPosition(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkFrameEventPosition(_bb, default);
	}

	public static IShowTalkFrameEventPosition GetRootAsIShowTalkFrameEventPosition(ByteBuffer _bb, IShowTalkFrameEventPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkFrameEventPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTalkFrameEventPosition> CreateIShowTalkFrameEventPosition(FlatBufferBuilder builder, int TalkItemId = 0, int Offset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOffset(builder, Offset);
		AddTalkItemId(builder, TalkItemId);
		return EndIShowTalkFrameEventPosition(builder);
	}

	public static void StartIShowTalkFrameEventPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTalkItemId(FlatBufferBuilder builder, int talkItemId)
	{
		builder.AddInt(0, talkItemId, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, int offset)
	{
		builder.AddInt(1, offset, 0);
	}

	public static Offset<IShowTalkFrameEventPosition> EndIShowTalkFrameEventPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalkFrameEventPosition>(builder.EndTable());
	}

	public IShowTalkFrameEventPositionT UnPack()
	{
		IShowTalkFrameEventPositionT showTalkFrameEventPositionT = new IShowTalkFrameEventPositionT();
		UnPackTo(showTalkFrameEventPositionT);
		return showTalkFrameEventPositionT;
	}

	public void UnPackTo(IShowTalkFrameEventPositionT _o)
	{
		_o.TalkItemId = TalkItemId;
		_o.Offset = Offset;
	}

	public static Offset<IShowTalkFrameEventPosition> Pack(FlatBufferBuilder builder, IShowTalkFrameEventPositionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTalkFrameEventPosition(builder, _o.TalkItemId, _o.Offset);
	}
}
