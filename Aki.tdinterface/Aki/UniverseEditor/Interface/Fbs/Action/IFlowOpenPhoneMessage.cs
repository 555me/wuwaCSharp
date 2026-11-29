using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowOpenPhoneMessage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneSystemInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneSystemInteractType.SendPhoneMessage;
			}
			return (EPhoneSystemInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMessageBoard? PhoneBoardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMessageBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowOpenPhoneMessage GetRootAsIFlowOpenPhoneMessage(ByteBuffer _bb)
	{
		return GetRootAsIFlowOpenPhoneMessage(_bb, default);
	}

	public static IFlowOpenPhoneMessage GetRootAsIFlowOpenPhoneMessage(ByteBuffer _bb, IFlowOpenPhoneMessage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowOpenPhoneMessage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowOpenPhoneMessage> CreateIFlowOpenPhoneMessage(FlatBufferBuilder builder, EPhoneSystemInteractType Type = EPhoneSystemInteractType.SendPhoneMessage, Offset<IMessageBoard> PhoneBoardTypeOffset = default(Offset<IMessageBoard>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPhoneBoardType(builder, PhoneBoardTypeOffset);
		AddType(builder, Type);
		return EndIFlowOpenPhoneMessage(builder);
	}

	public static void StartIFlowOpenPhoneMessage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneSystemInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPhoneBoardType(FlatBufferBuilder builder, Offset<IMessageBoard> phoneBoardTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, phoneBoardTypeOffset.Value, 0);
	}

	public static Offset<IFlowOpenPhoneMessage> EndIFlowOpenPhoneMessage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowOpenPhoneMessage>(builder.EndTable());
	}

	public IFlowOpenPhoneMessageT UnPack()
	{
		IFlowOpenPhoneMessageT flowOpenPhoneMessageT = new IFlowOpenPhoneMessageT();
		UnPackTo(flowOpenPhoneMessageT);
		return flowOpenPhoneMessageT;
	}

	public void UnPackTo(IFlowOpenPhoneMessageT _o)
	{
		_o.Type = Type;
		_o.PhoneBoardType = (PhoneBoardType.HasValue ? PhoneBoardType.Value.UnPack() : null);
	}

	public static Offset<IFlowOpenPhoneMessage> Pack(FlatBufferBuilder builder, IFlowOpenPhoneMessageT _o)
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
		Offset<IMessageBoard> phoneBoardTypeOffset = ((_o.PhoneBoardType == null) ? default(Offset<IMessageBoard>) : IMessageBoard.Pack(builder, _o.PhoneBoardType));
		return CreateIFlowOpenPhoneMessage(builder, _o.Type, phoneBoardTypeOffset);
	}
}
