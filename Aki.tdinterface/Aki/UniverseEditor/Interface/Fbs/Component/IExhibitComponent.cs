using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExhibitComponent : IFlatbufferObject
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

	public TExhibitConfig ExhibitConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TExhibitConfig.NONE;
			}
			return (TExhibitConfig)__p.bb.Get(num + __p.bb_pos);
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

	public static IExhibitComponent GetRootAsIExhibitComponent(ByteBuffer _bb)
	{
		return GetRootAsIExhibitComponent(_bb, default);
	}

	public static IExhibitComponent GetRootAsIExhibitComponent(ByteBuffer _bb, IExhibitComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExhibitComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExhibitConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPhantomExhibitConfig ExhibitConfigAsIPhantomExhibitConfig()
	{
		return this.ExhibitConfig<IPhantomExhibitConfig>().Value;
	}

	public IWeaponExhibitConfig ExhibitConfigAsIWeaponExhibitConfig()
	{
		return this.ExhibitConfig<IWeaponExhibitConfig>().Value;
	}

	public static Offset<IExhibitComponent> CreateIExhibitComponent(FlatBufferBuilder builder, bool Disabled = false, TExhibitConfig ExhibitConfig_type = TExhibitConfig.NONE, int ExhibitConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExhibitConfig(builder, ExhibitConfigOffset);
		AddNullMask(builder, NullMask);
		AddExhibitConfigType(builder, ExhibitConfig_type);
		AddDisabled(builder, Disabled);
		return EndIExhibitComponent(builder);
	}

	public static void StartIExhibitComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddExhibitConfigType(FlatBufferBuilder builder, TExhibitConfig exhibitConfigType)
	{
		builder.AddByte(1, (byte)exhibitConfigType, (byte)0);
	}

	public static void AddExhibitConfig(FlatBufferBuilder builder, int exhibitConfigOffset)
	{
		builder.AddOffset(2, exhibitConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IExhibitComponent> EndIExhibitComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExhibitComponent>(builder.EndTable());
	}

	public IExhibitComponentT UnPack()
	{
		IExhibitComponentT exhibitComponentT = new IExhibitComponentT();
		UnPackTo(exhibitComponentT);
		return exhibitComponentT;
	}

	public void UnPackTo(IExhibitComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ExhibitConfig = new TExhibitConfigUnion();
		_o.ExhibitConfig.Type = ExhibitConfigType;
		switch (ExhibitConfigType)
		{
		case TExhibitConfig.IPhantomExhibitConfig:
			_o.ExhibitConfig.Value = (this.ExhibitConfig<IPhantomExhibitConfig>().HasValue ? this.ExhibitConfig<IPhantomExhibitConfig>().Value.UnPack() : null);
			break;
		case TExhibitConfig.IWeaponExhibitConfig:
			_o.ExhibitConfig.Value = (this.ExhibitConfig<IWeaponExhibitConfig>().HasValue ? this.ExhibitConfig<IWeaponExhibitConfig>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExhibitComponent> Pack(FlatBufferBuilder builder, IExhibitComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TExhibitConfig exhibitConfig_type = ((_o.ExhibitConfig != null) ? _o.ExhibitConfig.Type : TExhibitConfig.NONE);
		int exhibitConfigOffset = ((_o.ExhibitConfig != null) ? TExhibitConfigUnion.Pack(builder, _o.ExhibitConfig) : 0);
		return CreateIExhibitComponent(builder, _o.Disabled, exhibitConfig_type, exhibitConfigOffset, _o.NullMask);
	}
}
