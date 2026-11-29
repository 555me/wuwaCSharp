using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IItemFoundation2 : IFlatbufferObject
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

	public TItemFoundation ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TItemFoundation.NONE;
			}
			return (TItemFoundation)__p.bb.Get(num + __p.bb_pos);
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

	public static IItemFoundation2 GetRootAsIItemFoundation2(ByteBuffer _bb)
	{
		return GetRootAsIItemFoundation2(_bb, default);
	}

	public static IItemFoundation2 GetRootAsIItemFoundation2(ByteBuffer _bb, IItemFoundation2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemFoundation2 __assign(int _i, ByteBuffer _bb)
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

	public IBuildingBlockFoundation ConfigAsIBuildingBlockFoundation()
	{
		return this.Config<IBuildingBlockFoundation>().Value;
	}

	public ICategoryMatchingFoundation ConfigAsICategoryMatchingFoundation()
	{
		return this.Config<ICategoryMatchingFoundation>().Value;
	}

	public IPulseDeviceFoundation ConfigAsIPulseDeviceFoundation()
	{
		return this.Config<IPulseDeviceFoundation>().Value;
	}

	public IRangeAdsorptionFoundation ConfigAsIRangeAdsorptionFoundation()
	{
		return this.Config<IRangeAdsorptionFoundation>().Value;
	}

	public static Offset<IItemFoundation2> CreateIItemFoundation2(FlatBufferBuilder builder, bool Disabled = false, TItemFoundation Config_type = TItemFoundation.NONE, int ConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddConfigType(builder, Config_type);
		AddDisabled(builder, Disabled);
		return EndIItemFoundation2(builder);
	}

	public static void StartIItemFoundation2(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TItemFoundation configType)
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

	public static Offset<IItemFoundation2> EndIItemFoundation2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemFoundation2>(builder.EndTable());
	}

	public IItemFoundation2T UnPack()
	{
		IItemFoundation2T itemFoundation2T = new IItemFoundation2T();
		UnPackTo(itemFoundation2T);
		return itemFoundation2T;
	}

	public void UnPackTo(IItemFoundation2T _o)
	{
		_o.Disabled = Disabled;
		_o.Config = new TItemFoundationUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TItemFoundation.IBuildingBlockFoundation:
			_o.Config.Value = (this.Config<IBuildingBlockFoundation>().HasValue ? this.Config<IBuildingBlockFoundation>().Value.UnPack() : null);
			break;
		case TItemFoundation.ICategoryMatchingFoundation:
			_o.Config.Value = (this.Config<ICategoryMatchingFoundation>().HasValue ? this.Config<ICategoryMatchingFoundation>().Value.UnPack() : null);
			break;
		case TItemFoundation.IPulseDeviceFoundation:
			_o.Config.Value = (this.Config<IPulseDeviceFoundation>().HasValue ? this.Config<IPulseDeviceFoundation>().Value.UnPack() : null);
			break;
		case TItemFoundation.IRangeAdsorptionFoundation:
			_o.Config.Value = (this.Config<IRangeAdsorptionFoundation>().HasValue ? this.Config<IRangeAdsorptionFoundation>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IItemFoundation2> Pack(FlatBufferBuilder builder, IItemFoundation2T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TItemFoundation config_type = ((_o.Config != null) ? _o.Config.Type : TItemFoundation.NONE);
		int configOffset = ((_o.Config != null) ? TItemFoundationUnion.Pack(builder, _o.Config) : 0);
		return CreateIItemFoundation2(builder, _o.Disabled, config_type, configOffset, _o.NullMask);
	}
}
