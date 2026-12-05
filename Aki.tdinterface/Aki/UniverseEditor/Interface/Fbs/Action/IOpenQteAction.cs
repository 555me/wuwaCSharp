using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenQteAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TOpenQteConfig ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TOpenQteConfig.NONE;
			}
			return (TOpenQteConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOpenQteAction GetRootAsIOpenQteAction(ByteBuffer _bb)
	{
		return GetRootAsIOpenQteAction(_bb, default);
	}

	public static IOpenQteAction GetRootAsIOpenQteAction(ByteBuffer _bb, IOpenQteAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenQteAction __assign(int _i, ByteBuffer _bb)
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

	public IOpenLevelQte ConfigAsIOpenLevelQte()
	{
		return this.Config<IOpenLevelQte>().Value;
	}

	public IOpenPanelQteQte ConfigAsIOpenPanelQteQte()
	{
		return this.Config<IOpenPanelQteQte>().Value;
	}

	public static Offset<IOpenQteAction> CreateIOpenQteAction(FlatBufferBuilder builder, TOpenQteConfig Config_type = TOpenQteConfig.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndIOpenQteAction(builder);
	}

	public static void StartIOpenQteAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TOpenQteConfig configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<IOpenQteAction> EndIOpenQteAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenQteAction>(builder.EndTable());
	}

	public IOpenQteActionT UnPack()
	{
		IOpenQteActionT openQteActionT = new IOpenQteActionT();
		UnPackTo(openQteActionT);
		return openQteActionT;
	}

	public void UnPackTo(IOpenQteActionT _o)
	{
		_o.Config = new TOpenQteConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TOpenQteConfig.IOpenLevelQte:
			_o.Config.Value = (this.Config<IOpenLevelQte>().HasValue ? this.Config<IOpenLevelQte>().Value.UnPack() : null);
			break;
		case TOpenQteConfig.IOpenPanelQteQte:
			_o.Config.Value = (this.Config<IOpenPanelQteQte>().HasValue ? this.Config<IOpenPanelQteQte>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IOpenQteAction> Pack(FlatBufferBuilder builder, IOpenQteActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TOpenQteConfig config_type = ((_o.Config != null) ? _o.Config.Type : TOpenQteConfig.NONE);
		int configOffset = ((_o.Config != null) ? TOpenQteConfigUnion.Pack(builder, _o.Config) : 0);
		return CreateIOpenQteAction(builder, config_type, configOffset);
	}
}
