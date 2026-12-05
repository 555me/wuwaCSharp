using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionPhoneMessageEmoji : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return (ETalkOptionParamType)__p.bb.Get(num + __p.bb_pos);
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ITalkOptionPhoneMessageEmoji GetRootAsITalkOptionPhoneMessageEmoji(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionPhoneMessageEmoji(_bb, default);
	}

	public static ITalkOptionPhoneMessageEmoji GetRootAsITalkOptionPhoneMessageEmoji(ByteBuffer _bb, ITalkOptionPhoneMessageEmoji obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionPhoneMessageEmoji __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionPhoneMessageEmoji> CreateITalkOptionPhoneMessageEmoji(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed, int EmojiId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEmojiId(builder, EmojiId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITalkOptionPhoneMessageEmoji(builder);
	}

	public static void StartITalkOptionPhoneMessageEmoji(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEmojiId(FlatBufferBuilder builder, int emojiId)
	{
		builder.AddInt(1, emojiId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITalkOptionPhoneMessageEmoji> EndITalkOptionPhoneMessageEmoji(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionPhoneMessageEmoji>(builder.EndTable());
	}

	public ITalkOptionPhoneMessageEmojiT UnPack()
	{
		ITalkOptionPhoneMessageEmojiT talkOptionPhoneMessageEmojiT = new ITalkOptionPhoneMessageEmojiT();
		UnPackTo(talkOptionPhoneMessageEmojiT);
		return talkOptionPhoneMessageEmojiT;
	}

	public void UnPackTo(ITalkOptionPhoneMessageEmojiT _o)
	{
		_o.Type = Type;
		_o.EmojiId = EmojiId;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkOptionPhoneMessageEmoji> Pack(FlatBufferBuilder builder, ITalkOptionPhoneMessageEmojiT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionPhoneMessageEmoji(builder, _o.Type, _o.EmojiId, _o.NullMask);
	}
}
