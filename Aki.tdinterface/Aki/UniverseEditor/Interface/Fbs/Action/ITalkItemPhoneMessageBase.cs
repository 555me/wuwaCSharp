using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemPhoneMessageBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemPhoneMessageBase GetRootAsITalkItemPhoneMessageBase(ByteBuffer _bb)
	{
		return GetRootAsITalkItemPhoneMessageBase(_bb, default);
	}

	public static ITalkItemPhoneMessageBase GetRootAsITalkItemPhoneMessageBase(ByteBuffer _bb, ITalkItemPhoneMessageBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemPhoneMessageBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemPhoneMessageBase> CreateITalkItemPhoneMessageBase(FlatBufferBuilder builder, EPhoneMessageType Type = EPhoneMessageType.Voice)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITalkItemPhoneMessageBase(builder);
	}

	public static void StartITalkItemPhoneMessageBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneMessageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITalkItemPhoneMessageBase> EndITalkItemPhoneMessageBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemPhoneMessageBase>(builder.EndTable());
	}

	public ITalkItemPhoneMessageBaseT UnPack()
	{
		ITalkItemPhoneMessageBaseT talkItemPhoneMessageBaseT = new ITalkItemPhoneMessageBaseT();
		UnPackTo(talkItemPhoneMessageBaseT);
		return talkItemPhoneMessageBaseT;
	}

	public void UnPackTo(ITalkItemPhoneMessageBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITalkItemPhoneMessageBase> Pack(FlatBufferBuilder builder, ITalkItemPhoneMessageBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemPhoneMessageBase(builder, _o.Type);
	}
}
