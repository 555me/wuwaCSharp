using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemStylePhoneSendError : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkItemStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return (ETalkItemStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemStylePhoneSendError GetRootAsITalkItemStylePhoneSendError(ByteBuffer _bb)
	{
		return GetRootAsITalkItemStylePhoneSendError(_bb, default);
	}

	public static ITalkItemStylePhoneSendError GetRootAsITalkItemStylePhoneSendError(ByteBuffer _bb, ITalkItemStylePhoneSendError obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemStylePhoneSendError __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemStylePhoneSendError> CreateITalkItemStylePhoneSendError(FlatBufferBuilder builder, ETalkItemStyle Type = ETalkItemStyle.InnerVoice)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkItemStylePhoneSendError(builder);
	}

	public static void StartITalkItemStylePhoneSendError(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkItemStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkItemStylePhoneSendError> EndITalkItemStylePhoneSendError(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemStylePhoneSendError>(builder.EndTable());
	}

	public ITalkItemStylePhoneSendErrorT UnPack()
	{
		ITalkItemStylePhoneSendErrorT talkItemStylePhoneSendErrorT = new ITalkItemStylePhoneSendErrorT();
		UnPackTo(talkItemStylePhoneSendErrorT);
		return talkItemStylePhoneSendErrorT;
	}

	public void UnPackTo(ITalkItemStylePhoneSendErrorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkItemStylePhoneSendError> Pack(FlatBufferBuilder builder, ITalkItemStylePhoneSendErrorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemStylePhoneSendError(builder, _o.Type);
	}
}
