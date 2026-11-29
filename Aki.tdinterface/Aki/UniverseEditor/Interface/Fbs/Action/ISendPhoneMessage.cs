using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendPhoneMessage : IFlatbufferObject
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

	public IPhoneRecordActionConfig? PhoneRecordActionConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPhoneRecordActionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISendPhoneMessage GetRootAsISendPhoneMessage(ByteBuffer _bb)
	{
		return GetRootAsISendPhoneMessage(_bb, default);
	}

	public static ISendPhoneMessage GetRootAsISendPhoneMessage(ByteBuffer _bb, ISendPhoneMessage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendPhoneMessage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISendPhoneMessage> CreateISendPhoneMessage(FlatBufferBuilder builder, EPhoneSystemInteractType Type = EPhoneSystemInteractType.SendPhoneMessage, Offset<IPhoneRecordActionConfig> PhoneRecordActionConfigOffset = default(Offset<IPhoneRecordActionConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPhoneRecordActionConfig(builder, PhoneRecordActionConfigOffset);
		AddType(builder, Type);
		return EndISendPhoneMessage(builder);
	}

	public static void StartISendPhoneMessage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneSystemInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPhoneRecordActionConfig(FlatBufferBuilder builder, Offset<IPhoneRecordActionConfig> phoneRecordActionConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, phoneRecordActionConfigOffset.Value, 0);
	}

	public static Offset<ISendPhoneMessage> EndISendPhoneMessage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendPhoneMessage>(builder.EndTable());
	}

	public ISendPhoneMessageT UnPack()
	{
		ISendPhoneMessageT sendPhoneMessageT = new ISendPhoneMessageT();
		UnPackTo(sendPhoneMessageT);
		return sendPhoneMessageT;
	}

	public void UnPackTo(ISendPhoneMessageT _o)
	{
		_o.Type = Type;
		_o.PhoneRecordActionConfig = (PhoneRecordActionConfig.HasValue ? PhoneRecordActionConfig.Value.UnPack() : null);
	}

	public static Offset<ISendPhoneMessage> Pack(FlatBufferBuilder builder, ISendPhoneMessageT _o)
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
		Offset<IPhoneRecordActionConfig> phoneRecordActionConfigOffset = ((_o.PhoneRecordActionConfig == null) ? default(Offset<IPhoneRecordActionConfig>) : IPhoneRecordActionConfig.Pack(builder, _o.PhoneRecordActionConfig));
		return CreateISendPhoneMessage(builder, _o.Type, phoneRecordActionConfigOffset);
	}
}
