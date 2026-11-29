using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritGearComponent : IFlatbufferObject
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

	public TSunSpiritGearPerformConfig PerformConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSunSpiritGearPerformConfig.NONE;
			}
			return (TSunSpiritGearPerformConfig)__p.bb.Get(num + __p.bb_pos);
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

	public static ISunSpiritGearComponent GetRootAsISunSpiritGearComponent(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritGearComponent(_bb, default);
	}

	public static ISunSpiritGearComponent GetRootAsISunSpiritGearComponent(ByteBuffer _bb, ISunSpiritGearComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritGearComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PerformConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISunSpiritGearPerformScaleUp PerformConfigAsISunSpiritGearPerformScaleUp()
	{
		return this.PerformConfig<ISunSpiritGearPerformScaleUp>().Value;
	}

	public ISunSpiritGearPerformToGearRelativePos PerformConfigAsISunSpiritGearPerformToGearRelativePos()
	{
		return this.PerformConfig<ISunSpiritGearPerformToGearRelativePos>().Value;
	}

	public static Offset<ISunSpiritGearComponent> CreateISunSpiritGearComponent(FlatBufferBuilder builder, bool Disabled = false, TSunSpiritGearPerformConfig PerformConfig_type = TSunSpiritGearPerformConfig.NONE, int PerformConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPerformConfig(builder, PerformConfigOffset);
		AddNullMask(builder, NullMask);
		AddPerformConfigType(builder, PerformConfig_type);
		AddDisabled(builder, Disabled);
		return EndISunSpiritGearComponent(builder);
	}

	public static void StartISunSpiritGearComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddPerformConfigType(FlatBufferBuilder builder, TSunSpiritGearPerformConfig performConfigType)
	{
		builder.AddByte(1, (byte)performConfigType, (byte)0);
	}

	public static void AddPerformConfig(FlatBufferBuilder builder, int performConfigOffset)
	{
		builder.AddOffset(2, performConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISunSpiritGearComponent> EndISunSpiritGearComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritGearComponent>(builder.EndTable());
	}

	public ISunSpiritGearComponentT UnPack()
	{
		ISunSpiritGearComponentT sunSpiritGearComponentT = new ISunSpiritGearComponentT();
		UnPackTo(sunSpiritGearComponentT);
		return sunSpiritGearComponentT;
	}

	public void UnPackTo(ISunSpiritGearComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.PerformConfig = new TSunSpiritGearPerformConfigUnion();
		_o.PerformConfig.Type = PerformConfigType;
		switch (PerformConfigType)
		{
		case TSunSpiritGearPerformConfig.ISunSpiritGearPerformScaleUp:
			_o.PerformConfig.Value = (this.PerformConfig<ISunSpiritGearPerformScaleUp>().HasValue ? this.PerformConfig<ISunSpiritGearPerformScaleUp>().Value.UnPack() : null);
			break;
		case TSunSpiritGearPerformConfig.ISunSpiritGearPerformToGearRelativePos:
			_o.PerformConfig.Value = (this.PerformConfig<ISunSpiritGearPerformToGearRelativePos>().HasValue ? this.PerformConfig<ISunSpiritGearPerformToGearRelativePos>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISunSpiritGearComponent> Pack(FlatBufferBuilder builder, ISunSpiritGearComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSunSpiritGearPerformConfig performConfig_type = ((_o.PerformConfig != null) ? _o.PerformConfig.Type : TSunSpiritGearPerformConfig.NONE);
		int performConfigOffset = ((_o.PerformConfig != null) ? TSunSpiritGearPerformConfigUnion.Pack(builder, _o.PerformConfig) : 0);
		return CreateISunSpiritGearComponent(builder, _o.Disabled, performConfig_type, performConfigOffset, _o.NullMask);
	}
}
