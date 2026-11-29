using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneMessageBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PhoneMessageId
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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

	public static IPhoneMessageBoardConfig GetRootAsIPhoneMessageBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsIPhoneMessageBoardConfig(_bb, default);
	}

	public static IPhoneMessageBoardConfig GetRootAsIPhoneMessageBoardConfig(ByteBuffer _bb, IPhoneMessageBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneMessageBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhoneMessageBoardConfig> CreateIPhoneMessageBoardConfig(FlatBufferBuilder builder, int PhoneMessageId = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPhoneMessageId(builder, PhoneMessageId);
		AddNullMask(builder, NullMask);
		return EndIPhoneMessageBoardConfig(builder);
	}

	public static void StartIPhoneMessageBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPhoneMessageId(FlatBufferBuilder builder, int phoneMessageId)
	{
		builder.AddInt(0, phoneMessageId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IPhoneMessageBoardConfig> EndIPhoneMessageBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneMessageBoardConfig>(builder.EndTable());
	}

	public IPhoneMessageBoardConfigT UnPack()
	{
		IPhoneMessageBoardConfigT phoneMessageBoardConfigT = new IPhoneMessageBoardConfigT();
		UnPackTo(phoneMessageBoardConfigT);
		return phoneMessageBoardConfigT;
	}

	public void UnPackTo(IPhoneMessageBoardConfigT _o)
	{
		_o.PhoneMessageId = PhoneMessageId;
		_o.NullMask = NullMask;
	}

	public static Offset<IPhoneMessageBoardConfig> Pack(FlatBufferBuilder builder, IPhoneMessageBoardConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhoneMessageBoardConfig(builder, _o.PhoneMessageId, _o.NullMask);
	}
}
