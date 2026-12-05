using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public IInstrumentKeyConfigs? KeyConfigs
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IInstrumentKeyConfigs).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInstrumentConfig GetRootAsIInstrumentConfig(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentConfig(_bb, default);
	}

	public static IInstrumentConfig GetRootAsIInstrumentConfig(ByteBuffer _bb, IInstrumentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInstrumentConfig> CreateIInstrumentConfig(FlatBufferBuilder builder, int Id = 0, EInstrumentType InstrumentType = EInstrumentType.ChineseZither, Offset<IInstrumentKeyConfigs> KeyConfigsOffset = default(Offset<IInstrumentKeyConfigs>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddKeyConfigs(builder, KeyConfigsOffset);
		AddId(builder, Id);
		AddInstrumentType(builder, InstrumentType);
		return EndIInstrumentConfig(builder);
	}

	public static void StartIInstrumentConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddInstrumentType(FlatBufferBuilder builder, EInstrumentType instrumentType)
	{
		builder.AddByte(1, (byte)instrumentType, (byte)0);
	}

	public static void AddKeyConfigs(FlatBufferBuilder builder, Offset<IInstrumentKeyConfigs> keyConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, keyConfigsOffset.Value, 0);
	}

	public static Offset<IInstrumentConfig> EndIInstrumentConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentConfig>(builder.EndTable());
	}

	public IInstrumentConfigT UnPack()
	{
		IInstrumentConfigT instrumentConfigT = new IInstrumentConfigT();
		UnPackTo(instrumentConfigT);
		return instrumentConfigT;
	}

	public void UnPackTo(IInstrumentConfigT _o)
	{
		_o.Id = Id;
		_o.InstrumentType = InstrumentType;
		_o.KeyConfigs = (KeyConfigs.HasValue ? KeyConfigs.Value.UnPack() : null);
	}

	public static Offset<IInstrumentConfig> Pack(FlatBufferBuilder builder, IInstrumentConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IInstrumentKeyConfigs> keyConfigsOffset = ((_o.KeyConfigs == null) ? default(Offset<IInstrumentKeyConfigs>) : IInstrumentKeyConfigs.Pack(builder, _o.KeyConfigs));
		return CreateIInstrumentConfig(builder, _o.Id, _o.InstrumentType, keyConfigsOffset);
	}
}
