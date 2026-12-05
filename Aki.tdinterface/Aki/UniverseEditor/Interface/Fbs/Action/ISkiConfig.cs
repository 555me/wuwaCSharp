using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISkiConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESportStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESportStateType.Slide;
			}
			return (ESportStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSkiConfig ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSkiConfig.NONE;
			}
			return (TSkiConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkiConfig GetRootAsISkiConfig(ByteBuffer _bb)
	{
		return GetRootAsISkiConfig(_bb, default);
	}

	public static ISkiConfig GetRootAsISkiConfig(ByteBuffer _bb, ISkiConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkiConfig __assign(int _i, ByteBuffer _bb)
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

	public IAccelerateSkiConfig ConfigAsIAccelerateSkiConfig()
	{
		return this.Config<IAccelerateSkiConfig>().Value;
	}

	public ICloseSkiConfig ConfigAsICloseSkiConfig()
	{
		return this.Config<ICloseSkiConfig>().Value;
	}

	public IOpenSkiConfig ConfigAsIOpenSkiConfig()
	{
		return this.Config<IOpenSkiConfig>().Value;
	}

	public static Offset<ISkiConfig> CreateISkiConfig(FlatBufferBuilder builder, ESportStateType Type = ESportStateType.Slide, TSkiConfig Config_type = TSkiConfig.NONE, int ConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		AddType(builder, Type);
		return EndISkiConfig(builder);
	}

	public static void StartISkiConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESportStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSkiConfig configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<ISkiConfig> EndISkiConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkiConfig>(builder.EndTable());
	}

	public ISkiConfigT UnPack()
	{
		ISkiConfigT skiConfigT = new ISkiConfigT();
		UnPackTo(skiConfigT);
		return skiConfigT;
	}

	public void UnPackTo(ISkiConfigT _o)
	{
		_o.Type = Type;
		_o.Config = new TSkiConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSkiConfig.IAccelerateSkiConfig:
			_o.Config.Value = (this.Config<IAccelerateSkiConfig>().HasValue ? this.Config<IAccelerateSkiConfig>().Value.UnPack() : null);
			break;
		case TSkiConfig.ICloseSkiConfig:
			_o.Config.Value = (this.Config<ICloseSkiConfig>().HasValue ? this.Config<ICloseSkiConfig>().Value.UnPack() : null);
			break;
		case TSkiConfig.IOpenSkiConfig:
			_o.Config.Value = (this.Config<IOpenSkiConfig>().HasValue ? this.Config<IOpenSkiConfig>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISkiConfig> Pack(FlatBufferBuilder builder, ISkiConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSkiConfig config_type = ((_o.Config != null) ? _o.Config.Type : TSkiConfig.NONE);
		int configOffset = ((_o.Config != null) ? TSkiConfigUnion.Pack(builder, _o.Config) : 0);
		return CreateISkiConfig(builder, _o.Type, config_type, configOffset);
	}
}
