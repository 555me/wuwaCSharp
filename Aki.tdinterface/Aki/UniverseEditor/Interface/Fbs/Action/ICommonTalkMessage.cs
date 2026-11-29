using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTalkMessage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Text
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TalkerId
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

	public float TextShowDelay
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TextShowDuration
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonTalkMessage GetRootAsICommonTalkMessage(ByteBuffer _bb)
	{
		return GetRootAsICommonTalkMessage(_bb, default);
	}

	public static ICommonTalkMessage GetRootAsICommonTalkMessage(ByteBuffer _bb, ICommonTalkMessage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTalkMessage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTextArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ICommonTalkMessage> CreateICommonTalkMessage(FlatBufferBuilder builder, StringOffset TextOffset = default(StringOffset), int TalkerId = 0, float TextShowDelay = 0f, float TextShowDuration = 0f, byte NullMask = 0)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTextShowDuration(builder, TextShowDuration);
		AddTextShowDelay(builder, TextShowDelay);
		AddTalkerId(builder, TalkerId);
		AddText(builder, TextOffset);
		AddNullMask(builder, NullMask);
		return EndICommonTalkMessage(builder);
	}

	public static void StartICommonTalkMessage(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddText(FlatBufferBuilder builder, StringOffset textOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, textOffset.Value, 0);
	}

	public static void AddTalkerId(FlatBufferBuilder builder, int talkerId)
	{
		builder.AddInt(1, talkerId, 0);
	}

	public static void AddTextShowDelay(FlatBufferBuilder builder, float textShowDelay)
	{
		builder.AddFloat(2, textShowDelay, 0.0);
	}

	public static void AddTextShowDuration(FlatBufferBuilder builder, float textShowDuration)
	{
		builder.AddFloat(3, textShowDuration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICommonTalkMessage> EndICommonTalkMessage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTalkMessage>(builder.EndTable());
	}

	public ICommonTalkMessageT UnPack()
	{
		ICommonTalkMessageT commonTalkMessageT = new ICommonTalkMessageT();
		UnPackTo(commonTalkMessageT);
		return commonTalkMessageT;
	}

	public void UnPackTo(ICommonTalkMessageT _o)
	{
		_o.Text = Text;
		_o.TalkerId = TalkerId;
		_o.TextShowDelay = TextShowDelay;
		_o.TextShowDuration = TextShowDuration;
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonTalkMessage> Pack(FlatBufferBuilder builder, ICommonTalkMessageT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset textOffset = ((_o.Text == null) ? default(StringOffset) : builder.CreateString(_o.Text));
		return CreateICommonTalkMessage(builder, textOffset, _o.TalkerId, _o.TextShowDelay, _o.TextShowDuration, _o.NullMask);
	}
}
