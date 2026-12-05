using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemStyleInnerVoice : IFlatbufferObject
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

	public static ITalkItemStyleInnerVoice GetRootAsITalkItemStyleInnerVoice(ByteBuffer _bb)
	{
		return GetRootAsITalkItemStyleInnerVoice(_bb, default);
	}

	public static ITalkItemStyleInnerVoice GetRootAsITalkItemStyleInnerVoice(ByteBuffer _bb, ITalkItemStyleInnerVoice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemStyleInnerVoice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemStyleInnerVoice> CreateITalkItemStyleInnerVoice(FlatBufferBuilder builder, ETalkItemStyle Type = ETalkItemStyle.InnerVoice)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkItemStyleInnerVoice(builder);
	}

	public static void StartITalkItemStyleInnerVoice(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkItemStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkItemStyleInnerVoice> EndITalkItemStyleInnerVoice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemStyleInnerVoice>(builder.EndTable());
	}

	public ITalkItemStyleInnerVoiceT UnPack()
	{
		ITalkItemStyleInnerVoiceT talkItemStyleInnerVoiceT = new ITalkItemStyleInnerVoiceT();
		UnPackTo(talkItemStyleInnerVoiceT);
		return talkItemStyleInnerVoiceT;
	}

	public void UnPackTo(ITalkItemStyleInnerVoiceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkItemStyleInnerVoice> Pack(FlatBufferBuilder builder, ITalkItemStyleInnerVoiceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemStyleInnerVoice(builder, _o.Type);
	}
}
