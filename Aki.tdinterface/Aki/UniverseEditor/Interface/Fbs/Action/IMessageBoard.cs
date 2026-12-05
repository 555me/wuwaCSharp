using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMessageBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneBoardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneBoardType.MessageBoard;
			}
			return (EPhoneBoardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPhoneMessageBoardConfig? MessageBoardConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPhoneMessageBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMessageBoard GetRootAsIMessageBoard(ByteBuffer _bb)
	{
		return GetRootAsIMessageBoard(_bb, default);
	}

	public static IMessageBoard GetRootAsIMessageBoard(ByteBuffer _bb, IMessageBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMessageBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMessageBoard> CreateIMessageBoard(FlatBufferBuilder builder, EPhoneBoardType Type = EPhoneBoardType.MessageBoard, Offset<IPhoneMessageBoardConfig> MessageBoardConfigOffset = default(Offset<IPhoneMessageBoardConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMessageBoardConfig(builder, MessageBoardConfigOffset);
		AddType(builder, Type);
		return EndIMessageBoard(builder);
	}

	public static void StartIMessageBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneBoardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMessageBoardConfig(FlatBufferBuilder builder, Offset<IPhoneMessageBoardConfig> messageBoardConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, messageBoardConfigOffset.Value, 0);
	}

	public static Offset<IMessageBoard> EndIMessageBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMessageBoard>(builder.EndTable());
	}

	public IMessageBoardT UnPack()
	{
		IMessageBoardT messageBoardT = new IMessageBoardT();
		UnPackTo(messageBoardT);
		return messageBoardT;
	}

	public void UnPackTo(IMessageBoardT _o)
	{
		_o.Type = Type;
		_o.MessageBoardConfig = (MessageBoardConfig.HasValue ? MessageBoardConfig.Value.UnPack() : null);
	}

	public static Offset<IMessageBoard> Pack(FlatBufferBuilder builder, IMessageBoardT _o)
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
		Offset<IPhoneMessageBoardConfig> messageBoardConfigOffset = ((_o.MessageBoardConfig == null) ? default(Offset<IPhoneMessageBoardConfig>) : IPhoneMessageBoardConfig.Pack(builder, _o.MessageBoardConfig));
		return CreateIMessageBoard(builder, _o.Type, messageBoardConfigOffset);
	}
}
