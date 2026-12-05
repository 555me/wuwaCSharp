using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleRideFlyingCarUiGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TToggleRideFlyingCarUiGameplay ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TToggleRideFlyingCarUiGameplay.NONE;
			}
			return (TToggleRideFlyingCarUiGameplay)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleRideFlyingCarUiGameplay GetRootAsIToggleRideFlyingCarUiGameplay(ByteBuffer _bb)
	{
		return GetRootAsIToggleRideFlyingCarUiGameplay(_bb, default);
	}

	public static IToggleRideFlyingCarUiGameplay GetRootAsIToggleRideFlyingCarUiGameplay(ByteBuffer _bb, IToggleRideFlyingCarUiGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleRideFlyingCarUiGameplay __assign(int _i, ByteBuffer _bb)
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

	public IDisableRideFlyingCarUiGameplay ConfigAsIDisableRideFlyingCarUiGameplay()
	{
		return this.Config<IDisableRideFlyingCarUiGameplay>().Value;
	}

	public IEnableRideFlyingCarUiGameplay ConfigAsIEnableRideFlyingCarUiGameplay()
	{
		return this.Config<IEnableRideFlyingCarUiGameplay>().Value;
	}

	public static Offset<IToggleRideFlyingCarUiGameplay> CreateIToggleRideFlyingCarUiGameplay(FlatBufferBuilder builder, TToggleRideFlyingCarUiGameplay Config_type = TToggleRideFlyingCarUiGameplay.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndIToggleRideFlyingCarUiGameplay(builder);
	}

	public static void StartIToggleRideFlyingCarUiGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TToggleRideFlyingCarUiGameplay configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<IToggleRideFlyingCarUiGameplay> EndIToggleRideFlyingCarUiGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleRideFlyingCarUiGameplay>(builder.EndTable());
	}

	public IToggleRideFlyingCarUiGameplayT UnPack()
	{
		IToggleRideFlyingCarUiGameplayT toggleRideFlyingCarUiGameplayT = new IToggleRideFlyingCarUiGameplayT();
		UnPackTo(toggleRideFlyingCarUiGameplayT);
		return toggleRideFlyingCarUiGameplayT;
	}

	public void UnPackTo(IToggleRideFlyingCarUiGameplayT _o)
	{
		_o.Config = new TToggleRideFlyingCarUiGameplayUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TToggleRideFlyingCarUiGameplay.IDisableRideFlyingCarUiGameplay:
			_o.Config.Value = (this.Config<IDisableRideFlyingCarUiGameplay>().HasValue ? this.Config<IDisableRideFlyingCarUiGameplay>().Value.UnPack() : null);
			break;
		case TToggleRideFlyingCarUiGameplay.IEnableRideFlyingCarUiGameplay:
			_o.Config.Value = (this.Config<IEnableRideFlyingCarUiGameplay>().HasValue ? this.Config<IEnableRideFlyingCarUiGameplay>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IToggleRideFlyingCarUiGameplay> Pack(FlatBufferBuilder builder, IToggleRideFlyingCarUiGameplayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TToggleRideFlyingCarUiGameplay config_type = ((_o.Config != null) ? _o.Config.Type : TToggleRideFlyingCarUiGameplay.NONE);
		int configOffset = ((_o.Config != null) ? TToggleRideFlyingCarUiGameplayUnion.Pack(builder, _o.Config) : 0);
		return CreateIToggleRideFlyingCarUiGameplay(builder, config_type, configOffset);
	}
}
