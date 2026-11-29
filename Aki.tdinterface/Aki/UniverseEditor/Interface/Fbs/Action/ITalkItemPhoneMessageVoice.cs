using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemPhoneMessageVoice : IFlatbufferObject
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

	public EPhoneMessageVoicePushCondition PushCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPhoneMessageVoicePushCondition.PlayVoice;
			}
			return (EPhoneMessageVoicePushCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool AutoPlay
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITalkItemPhoneMessageVoice GetRootAsITalkItemPhoneMessageVoice(ByteBuffer _bb)
	{
		return GetRootAsITalkItemPhoneMessageVoice(_bb, default);
	}

	public static ITalkItemPhoneMessageVoice GetRootAsITalkItemPhoneMessageVoice(ByteBuffer _bb, ITalkItemPhoneMessageVoice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemPhoneMessageVoice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemPhoneMessageVoice> CreateITalkItemPhoneMessageVoice(FlatBufferBuilder builder, EPhoneMessageType Type = EPhoneMessageType.Voice, EPhoneMessageVoicePushCondition PushCondition = EPhoneMessageVoicePushCondition.PlayVoice, bool AutoPlay = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddAutoPlay(builder, AutoPlay);
		AddPushCondition(builder, PushCondition);
		AddType(builder, Type);
		return EndITalkItemPhoneMessageVoice(builder);
	}

	public static void StartITalkItemPhoneMessageVoice(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneMessageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPushCondition(FlatBufferBuilder builder, EPhoneMessageVoicePushCondition pushCondition)
	{
		builder.AddByte(1, (byte)pushCondition, (byte)0);
	}

	public static void AddAutoPlay(FlatBufferBuilder builder, bool autoPlay)
	{
		builder.AddBool(2, autoPlay, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITalkItemPhoneMessageVoice> EndITalkItemPhoneMessageVoice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemPhoneMessageVoice>(builder.EndTable());
	}

	public ITalkItemPhoneMessageVoiceT UnPack()
	{
		ITalkItemPhoneMessageVoiceT talkItemPhoneMessageVoiceT = new ITalkItemPhoneMessageVoiceT();
		UnPackTo(talkItemPhoneMessageVoiceT);
		return talkItemPhoneMessageVoiceT;
	}

	public void UnPackTo(ITalkItemPhoneMessageVoiceT _o)
	{
		_o.Type = Type;
		_o.PushCondition = PushCondition;
		_o.AutoPlay = AutoPlay;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkItemPhoneMessageVoice> Pack(FlatBufferBuilder builder, ITalkItemPhoneMessageVoiceT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemPhoneMessageVoice(builder, _o.Type, _o.PushCondition, _o.AutoPlay, _o.NullMask);
	}
}
