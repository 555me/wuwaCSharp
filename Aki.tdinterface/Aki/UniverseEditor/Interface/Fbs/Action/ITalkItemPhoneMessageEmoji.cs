using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemPhoneMessageEmoji : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneMessageType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneMessageType.Voice;
			}
			return (EPhoneMessageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EmojiId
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

	public static ITalkItemPhoneMessageEmoji GetRootAsITalkItemPhoneMessageEmoji(ByteBuffer _bb)
	{
		return GetRootAsITalkItemPhoneMessageEmoji(_bb, default);
	}

	public static ITalkItemPhoneMessageEmoji GetRootAsITalkItemPhoneMessageEmoji(ByteBuffer _bb, ITalkItemPhoneMessageEmoji obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemPhoneMessageEmoji __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemPhoneMessageEmoji> CreateITalkItemPhoneMessageEmoji(FlatBufferBuilder builder, EPhoneMessageType Type = EPhoneMessageType.Voice, int EmojiId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEmojiId(builder, EmojiId);
		AddType(builder, Type);
		return EndITalkItemPhoneMessageEmoji(builder);
	}

	public static void StartITalkItemPhoneMessageEmoji(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneMessageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEmojiId(FlatBufferBuilder builder, int emojiId)
	{
		builder.AddInt(1, emojiId, 0);
	}

	public static Offset<ITalkItemPhoneMessageEmoji> EndITalkItemPhoneMessageEmoji(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemPhoneMessageEmoji>(builder.EndTable());
	}

	public ITalkItemPhoneMessageEmojiT UnPack()
	{
		ITalkItemPhoneMessageEmojiT talkItemPhoneMessageEmojiT = new ITalkItemPhoneMessageEmojiT();
		UnPackTo(talkItemPhoneMessageEmojiT);
		return talkItemPhoneMessageEmojiT;
	}

	public void UnPackTo(ITalkItemPhoneMessageEmojiT _o)
	{
		_o.Type = Type;
		_o.EmojiId = EmojiId;
	}

	public static Offset<ITalkItemPhoneMessageEmoji> Pack(FlatBufferBuilder builder, ITalkItemPhoneMessageEmojiT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemPhoneMessageEmoji(builder, _o.Type, _o.EmojiId);
	}
}
