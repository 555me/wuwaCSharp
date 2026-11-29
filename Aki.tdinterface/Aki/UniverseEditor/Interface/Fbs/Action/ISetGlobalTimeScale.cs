using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetGlobalTimeScale : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScaleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScaleType.Global;
			}
			return (ETimeScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSetGlobalTimeScale ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSetGlobalTimeScale.NONE;
			}
			return (TSetGlobalTimeScale)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetGlobalTimeScale GetRootAsISetGlobalTimeScale(ByteBuffer _bb)
	{
		return GetRootAsISetGlobalTimeScale(_bb, default);
	}

	public static ISetGlobalTimeScale GetRootAsISetGlobalTimeScale(ByteBuffer _bb, ISetGlobalTimeScale obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetGlobalTimeScale __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICloseGlobalTimeScale ConfigAsICloseGlobalTimeScale()
	{
		return this.Config<ICloseGlobalTimeScale>().Value;
	}

	public IOpenGlobalTimeScale ConfigAsIOpenGlobalTimeScale()
	{
		return this.Config<IOpenGlobalTimeScale>().Value;
	}

	public static Offset<ISetGlobalTimeScale> CreateISetGlobalTimeScale(FlatBufferBuilder builder, ETimeScaleType Type = ETimeScaleType.Global, TSetGlobalTimeScale Config_type = TSetGlobalTimeScale.NONE, int ConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		AddType(builder, Type);
		return EndISetGlobalTimeScale(builder);
	}

	public static void StartISetGlobalTimeScale(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScaleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSetGlobalTimeScale configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<ISetGlobalTimeScale> EndISetGlobalTimeScale(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetGlobalTimeScale>(builder.EndTable());
	}

	public ISetGlobalTimeScaleT UnPack()
	{
		ISetGlobalTimeScaleT setGlobalTimeScaleT = new ISetGlobalTimeScaleT();
		UnPackTo(setGlobalTimeScaleT);
		return setGlobalTimeScaleT;
	}

	public void UnPackTo(ISetGlobalTimeScaleT _o)
	{
		_o.Type = Type;
		_o.Config = new TSetGlobalTimeScaleUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSetGlobalTimeScale.ICloseGlobalTimeScale:
			_o.Config.Value = (this.Config<ICloseGlobalTimeScale>().HasValue ? this.Config<ICloseGlobalTimeScale>().Value.UnPack() : null);
			break;
		case TSetGlobalTimeScale.IOpenGlobalTimeScale:
			_o.Config.Value = (this.Config<IOpenGlobalTimeScale>().HasValue ? this.Config<IOpenGlobalTimeScale>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetGlobalTimeScale> Pack(FlatBufferBuilder builder, ISetGlobalTimeScaleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSetGlobalTimeScale config_type = ((_o.Config != null) ? _o.Config.Type : TSetGlobalTimeScale.NONE);
		int configOffset = ((_o.Config != null) ? TSetGlobalTimeScaleUnion.Pack(builder, _o.Config) : 0);
		return CreateISetGlobalTimeScale(builder, _o.Type, config_type, configOffset);
	}
}
