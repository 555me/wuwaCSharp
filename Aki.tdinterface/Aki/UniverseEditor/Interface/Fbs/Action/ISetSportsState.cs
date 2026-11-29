using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSportsState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSportState ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSportState.NONE;
			}
			return (TSportState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetSportsState GetRootAsISetSportsState(ByteBuffer _bb)
	{
		return GetRootAsISetSportsState(_bb, default);
	}

	public static ISetSportsState GetRootAsISetSportsState(ByteBuffer _bb, ISetSportsState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSportsState __assign(int _i, ByteBuffer _bb)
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

	public IPetalFlyConfig ConfigAsIPetalFlyConfig()
	{
		return this.Config<IPetalFlyConfig>().Value;
	}

	public IPetalGrabConfig ConfigAsIPetalGrabConfig()
	{
		return this.Config<IPetalGrabConfig>().Value;
	}

	public ISkiConfig ConfigAsISkiConfig()
	{
		return this.Config<ISkiConfig>().Value;
	}

	public ISlideConfig ConfigAsISlideConfig()
	{
		return this.Config<ISlideConfig>().Value;
	}

	public static Offset<ISetSportsState> CreateISetSportsState(FlatBufferBuilder builder, TSportState Config_type = TSportState.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndISetSportsState(builder);
	}

	public static void StartISetSportsState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSportState configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<ISetSportsState> EndISetSportsState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetSportsState>(builder.EndTable());
	}

	public ISetSportsStateT UnPack()
	{
		ISetSportsStateT setSportsStateT = new ISetSportsStateT();
		UnPackTo(setSportsStateT);
		return setSportsStateT;
	}

	public void UnPackTo(ISetSportsStateT _o)
	{
		_o.Config = new TSportStateUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSportState.IPetalFlyConfig:
			_o.Config.Value = (this.Config<IPetalFlyConfig>().HasValue ? this.Config<IPetalFlyConfig>().Value.UnPack() : null);
			break;
		case TSportState.IPetalGrabConfig:
			_o.Config.Value = (this.Config<IPetalGrabConfig>().HasValue ? this.Config<IPetalGrabConfig>().Value.UnPack() : null);
			break;
		case TSportState.ISkiConfig:
			_o.Config.Value = (this.Config<ISkiConfig>().HasValue ? this.Config<ISkiConfig>().Value.UnPack() : null);
			break;
		case TSportState.ISlideConfig:
			_o.Config.Value = (this.Config<ISlideConfig>().HasValue ? this.Config<ISlideConfig>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetSportsState> Pack(FlatBufferBuilder builder, ISetSportsStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSportState config_type = ((_o.Config != null) ? _o.Config.Type : TSportState.NONE);
		int configOffset = ((_o.Config != null) ? TSportStateUnion.Pack(builder, _o.Config) : 0);
		return CreateISetSportsState(builder, config_type, configOffset);
	}
}
