using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPortalComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TPortalConfig ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPortalConfig.NONE;
			}
			return (TPortalConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IPortalComponent GetRootAsIPortalComponent(ByteBuffer _bb)
	{
		return GetRootAsIPortalComponent(_bb, default);
	}

	public static IPortalComponent GetRootAsIPortalComponent(ByteBuffer _bb, IPortalComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPortalComponent __assign(int _i, ByteBuffer _bb)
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

	public IDynamicPortal ConfigAsIDynamicPortal()
	{
		return this.Config<IDynamicPortal>().Value;
	}

	public IStaticPortal ConfigAsIStaticPortal()
	{
		return this.Config<IStaticPortal>().Value;
	}

	public static Offset<IPortalComponent> CreateIPortalComponent(FlatBufferBuilder builder, bool Disabled = false, TPortalConfig Config_type = TPortalConfig.NONE, int ConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddConfigType(builder, Config_type);
		AddDisabled(builder, Disabled);
		return EndIPortalComponent(builder);
	}

	public static void StartIPortalComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TPortalConfig configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPortalComponent> EndIPortalComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPortalComponent>(builder.EndTable());
	}

	public IPortalComponentT UnPack()
	{
		IPortalComponentT portalComponentT = new IPortalComponentT();
		UnPackTo(portalComponentT);
		return portalComponentT;
	}

	public void UnPackTo(IPortalComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Config = new TPortalConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TPortalConfig.IDynamicPortal:
			_o.Config.Value = (this.Config<IDynamicPortal>().HasValue ? this.Config<IDynamicPortal>().Value.UnPack() : null);
			break;
		case TPortalConfig.IStaticPortal:
			_o.Config.Value = (this.Config<IStaticPortal>().HasValue ? this.Config<IStaticPortal>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPortalComponent> Pack(FlatBufferBuilder builder, IPortalComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPortalConfig config_type = ((_o.Config != null) ? _o.Config.Type : TPortalConfig.NONE);
		int configOffset = ((_o.Config != null) ? TPortalConfigUnion.Pack(builder, _o.Config) : 0);
		return CreateIPortalComponent(builder, _o.Disabled, config_type, configOffset, _o.NullMask);
	}
}
