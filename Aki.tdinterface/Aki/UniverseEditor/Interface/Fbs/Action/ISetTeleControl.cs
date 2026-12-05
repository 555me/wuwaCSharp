using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetTeleControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSetTeleControlConfig ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSetTeleControlConfig.NONE;
			}
			return (TSetTeleControlConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetTeleControl GetRootAsISetTeleControl(ByteBuffer _bb)
	{
		return GetRootAsISetTeleControl(_bb, default);
	}

	public static ISetTeleControl GetRootAsISetTeleControl(ByteBuffer _bb, ISetTeleControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTeleControl __assign(int _i, ByteBuffer _bb)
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

	public IOpenGravity ConfigAsIOpenGravity()
	{
		return this.Config<IOpenGravity>().Value;
	}

	public ISetResetPosition ConfigAsISetResetPosition()
	{
		return this.Config<ISetResetPosition>().Value;
	}

	public static Offset<ISetTeleControl> CreateISetTeleControl(FlatBufferBuilder builder, TSetTeleControlConfig Config_type = TSetTeleControlConfig.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndISetTeleControl(builder);
	}

	public static void StartISetTeleControl(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSetTeleControlConfig configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<ISetTeleControl> EndISetTeleControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetTeleControl>(builder.EndTable());
	}

	public ISetTeleControlT UnPack()
	{
		ISetTeleControlT setTeleControlT = new ISetTeleControlT();
		UnPackTo(setTeleControlT);
		return setTeleControlT;
	}

	public void UnPackTo(ISetTeleControlT _o)
	{
		_o.Config = new TSetTeleControlConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSetTeleControlConfig.IOpenGravity:
			_o.Config.Value = (this.Config<IOpenGravity>().HasValue ? this.Config<IOpenGravity>().Value.UnPack() : null);
			break;
		case TSetTeleControlConfig.ISetResetPosition:
			_o.Config.Value = (this.Config<ISetResetPosition>().HasValue ? this.Config<ISetResetPosition>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetTeleControl> Pack(FlatBufferBuilder builder, ISetTeleControlT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSetTeleControlConfig config_type = ((_o.Config != null) ? _o.Config.Type : TSetTeleControlConfig.NONE);
		int configOffset = ((_o.Config != null) ? TSetTeleControlConfigUnion.Pack(builder, _o.Config) : 0);
		return CreateISetTeleControl(builder, config_type, configOffset);
	}
}
