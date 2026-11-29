using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSubScreenMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSubScreenMode ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSubScreenMode.NONE;
			}
			return (TSubScreenMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetSubScreenMode GetRootAsISetSubScreenMode(ByteBuffer _bb)
	{
		return GetRootAsISetSubScreenMode(_bb, default);
	}

	public static ISetSubScreenMode GetRootAsISetSubScreenMode(ByteBuffer _bb, ISetSubScreenMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSubScreenMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISubScreenModeAdjust ConfigAsISubScreenModeAdjust()
	{
		return this.Config<ISubScreenModeAdjust>().Value;
	}

	public ISubScreenModeExit ConfigAsISubScreenModeExit()
	{
		return this.Config<ISubScreenModeExit>().Value;
	}

	public ISubScreenModeInit ConfigAsISubScreenModeInit()
	{
		return this.Config<ISubScreenModeInit>().Value;
	}

	public static Offset<ISetSubScreenMode> CreateISetSubScreenMode(FlatBufferBuilder builder, TSubScreenMode Config_type = TSubScreenMode.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndISetSubScreenMode(builder);
	}

	public static void StartISetSubScreenMode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSubScreenMode configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<ISetSubScreenMode> EndISetSubScreenMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetSubScreenMode>(builder.EndTable());
	}

	public ISetSubScreenModeT UnPack()
	{
		ISetSubScreenModeT setSubScreenModeT = new ISetSubScreenModeT();
		UnPackTo(setSubScreenModeT);
		return setSubScreenModeT;
	}

	public void UnPackTo(ISetSubScreenModeT _o)
	{
		_o.Config = new TSubScreenModeUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSubScreenMode.ISubScreenModeAdjust:
			_o.Config.Value = (this.Config<ISubScreenModeAdjust>().HasValue ? this.Config<ISubScreenModeAdjust>().Value.UnPack() : null);
			break;
		case TSubScreenMode.ISubScreenModeExit:
			_o.Config.Value = (this.Config<ISubScreenModeExit>().HasValue ? this.Config<ISubScreenModeExit>().Value.UnPack() : null);
			break;
		case TSubScreenMode.ISubScreenModeInit:
			_o.Config.Value = (this.Config<ISubScreenModeInit>().HasValue ? this.Config<ISubScreenModeInit>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetSubScreenMode> Pack(FlatBufferBuilder builder, ISetSubScreenModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSubScreenMode config_type = ((_o.Config != null) ? _o.Config.Type : TSubScreenMode.NONE);
		int configOffset = ((_o.Config != null) ? TSubScreenModeUnion.Pack(builder, _o.Config) : 0);
		return CreateISetSubScreenMode(builder, config_type, configOffset);
	}
}
