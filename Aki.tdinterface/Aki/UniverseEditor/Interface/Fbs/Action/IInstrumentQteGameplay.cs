using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentQteGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInstrumentType InstrumentType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EInstrumentType.ChineseZither;
			}
			return (EInstrumentType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInstrumentQteGameplay GetRootAsIInstrumentQteGameplay(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentQteGameplay(_bb, default);
	}

	public static IInstrumentQteGameplay GetRootAsIInstrumentQteGameplay(ByteBuffer _bb, IInstrumentQteGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentQteGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInstrumentQteGameplay> CreateIInstrumentQteGameplay(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, EInstrumentType InstrumentType = EInstrumentType.ChineseZither, int Id = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddInstrumentType(builder, InstrumentType);
		AddType(builder, Type);
		return EndIInstrumentQteGameplay(builder);
	}

	public static void StartIInstrumentQteGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInstrumentType(FlatBufferBuilder builder, EInstrumentType instrumentType)
	{
		builder.AddByte(1, (byte)instrumentType, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(2, id, 0);
	}

	public static Offset<IInstrumentQteGameplay> EndIInstrumentQteGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentQteGameplay>(builder.EndTable());
	}

	public IInstrumentQteGameplayT UnPack()
	{
		IInstrumentQteGameplayT instrumentQteGameplayT = new IInstrumentQteGameplayT();
		UnPackTo(instrumentQteGameplayT);
		return instrumentQteGameplayT;
	}

	public void UnPackTo(IInstrumentQteGameplayT _o)
	{
		_o.Type = Type;
		_o.InstrumentType = InstrumentType;
		_o.Id = Id;
	}

	public static Offset<IInstrumentQteGameplay> Pack(FlatBufferBuilder builder, IInstrumentQteGameplayT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInstrumentQteGameplay(builder, _o.Type, _o.InstrumentType, _o.Id);
	}
}
