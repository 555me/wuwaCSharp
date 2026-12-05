using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITurntableControlComponent : IFlatbufferObject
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

	public TTurntableController ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTurntableController.NONE;
			}
			return (TTurntableController)__p.bb.Get(num + __p.bb_pos);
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

	public static ITurntableControlComponent GetRootAsITurntableControlComponent(ByteBuffer _bb)
	{
		return GetRootAsITurntableControlComponent(_bb, default);
	}

	public static ITurntableControlComponent GetRootAsITurntableControlComponent(ByteBuffer _bb, ITurntableControlComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableControlComponent __assign(int _i, ByteBuffer _bb)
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

	public IFixedAngleTurntable ConfigAsIFixedAngleTurntable()
	{
		return this.Config<IFixedAngleTurntable>().Value;
	}

	public IFreeAngleTurntable ConfigAsIFreeAngleTurntable()
	{
		return this.Config<IFreeAngleTurntable>().Value;
	}

	public static Offset<ITurntableControlComponent> CreateITurntableControlComponent(FlatBufferBuilder builder, bool Disabled = false, TTurntableController Config_type = TTurntableController.NONE, int ConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddConfigType(builder, Config_type);
		AddDisabled(builder, Disabled);
		return EndITurntableControlComponent(builder);
	}

	public static void StartITurntableControlComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TTurntableController configType)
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

	public static Offset<ITurntableControlComponent> EndITurntableControlComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableControlComponent>(builder.EndTable());
	}

	public ITurntableControlComponentT UnPack()
	{
		ITurntableControlComponentT turntableControlComponentT = new ITurntableControlComponentT();
		UnPackTo(turntableControlComponentT);
		return turntableControlComponentT;
	}

	public void UnPackTo(ITurntableControlComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Config = new TTurntableControllerUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TTurntableController.IFixedAngleTurntable:
			_o.Config.Value = (this.Config<IFixedAngleTurntable>().HasValue ? this.Config<IFixedAngleTurntable>().Value.UnPack() : null);
			break;
		case TTurntableController.IFreeAngleTurntable:
			_o.Config.Value = (this.Config<IFreeAngleTurntable>().HasValue ? this.Config<IFreeAngleTurntable>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITurntableControlComponent> Pack(FlatBufferBuilder builder, ITurntableControlComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTurntableController config_type = ((_o.Config != null) ? _o.Config.Type : TTurntableController.NONE);
		int configOffset = ((_o.Config != null) ? TTurntableControllerUnion.Pack(builder, _o.Config) : 0);
		return CreateITurntableControlComponent(builder, _o.Disabled, config_type, configOffset, _o.NullMask);
	}
}
