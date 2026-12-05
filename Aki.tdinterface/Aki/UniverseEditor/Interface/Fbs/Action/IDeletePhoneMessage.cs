using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeletePhoneMessage : IFlatbufferObject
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

	public int PhoneMessageId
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

	public static IDeletePhoneMessage GetRootAsIDeletePhoneMessage(ByteBuffer _bb)
	{
		return GetRootAsIDeletePhoneMessage(_bb, default);
	}

	public static IDeletePhoneMessage GetRootAsIDeletePhoneMessage(ByteBuffer _bb, IDeletePhoneMessage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeletePhoneMessage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDeletePhoneMessage> CreateIDeletePhoneMessage(FlatBufferBuilder builder, EPhoneSystemInteractType Type = EPhoneSystemInteractType.SendPhoneMessage, int PhoneMessageId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPhoneMessageId(builder, PhoneMessageId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIDeletePhoneMessage(builder);
	}

	public static void StartIDeletePhoneMessage(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneSystemInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPhoneMessageId(FlatBufferBuilder builder, int phoneMessageId)
	{
		builder.AddInt(1, phoneMessageId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDeletePhoneMessage> EndIDeletePhoneMessage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeletePhoneMessage>(builder.EndTable());
	}

	public IDeletePhoneMessageT UnPack()
	{
		IDeletePhoneMessageT deletePhoneMessageT = new IDeletePhoneMessageT();
		UnPackTo(deletePhoneMessageT);
		return deletePhoneMessageT;
	}

	public void UnPackTo(IDeletePhoneMessageT _o)
	{
		_o.Type = Type;
		_o.PhoneMessageId = PhoneMessageId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDeletePhoneMessage> Pack(FlatBufferBuilder builder, IDeletePhoneMessageT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDeletePhoneMessage(builder, _o.Type, _o.PhoneMessageId, _o.NullMask);
	}
}
