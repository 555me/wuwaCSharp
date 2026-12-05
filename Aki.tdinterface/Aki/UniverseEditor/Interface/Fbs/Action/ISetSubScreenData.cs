using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSubScreenData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TScreen TargetScreenType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TScreen.NONE;
			}
			return (TScreen)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISubScreenConfig? TargetSubScreenConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISubScreenConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISubScreenTransition? Transition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISubScreenTransition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetSubScreenData GetRootAsISetSubScreenData(ByteBuffer _bb)
	{
		return GetRootAsISetSubScreenData(_bb, default);
	}

	public static ISetSubScreenData GetRootAsISetSubScreenData(ByteBuffer _bb, ISetSubScreenData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSubScreenData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetScreen<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMainScreen TargetScreenAsIMainScreen()
	{
		return this.TargetScreen<IMainScreen>().Value;
	}

	public ISubScreen TargetScreenAsISubScreen()
	{
		return this.TargetScreen<ISubScreen>().Value;
	}

	public static Offset<ISetSubScreenData> CreateISetSubScreenData(FlatBufferBuilder builder, TScreen TargetScreen_type = TScreen.NONE, int TargetScreenOffset = 0, Offset<ISubScreenConfig> TargetSubScreenConfigOffset = default(Offset<ISubScreenConfig>), Offset<ISubScreenTransition> TransitionOffset = default(Offset<ISubScreenTransition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTransition(builder, TransitionOffset);
		AddTargetSubScreenConfig(builder, TargetSubScreenConfigOffset);
		AddTargetScreen(builder, TargetScreenOffset);
		AddTargetScreenType(builder, TargetScreen_type);
		return EndISetSubScreenData(builder);
	}

	public static void StartISetSubScreenData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTargetScreenType(FlatBufferBuilder builder, TScreen targetScreenType)
	{
		builder.AddByte(0, (byte)targetScreenType, (byte)0);
	}

	public static void AddTargetScreen(FlatBufferBuilder builder, int targetScreenOffset)
	{
		builder.AddOffset(1, targetScreenOffset, 0);
	}

	public static void AddTargetSubScreenConfig(FlatBufferBuilder builder, Offset<ISubScreenConfig> targetSubScreenConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetSubScreenConfigOffset.Value, 0);
	}

	public static void AddTransition(FlatBufferBuilder builder, Offset<ISubScreenTransition> transitionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, transitionOffset.Value, 0);
	}

	public static Offset<ISetSubScreenData> EndISetSubScreenData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetSubScreenData>(builder.EndTable());
	}

	public ISetSubScreenDataT UnPack()
	{
		ISetSubScreenDataT setSubScreenDataT = new ISetSubScreenDataT();
		UnPackTo(setSubScreenDataT);
		return setSubScreenDataT;
	}

	public void UnPackTo(ISetSubScreenDataT _o)
	{
		_o.TargetScreen = new TScreenUnion();
		_o.TargetScreen.Type = TargetScreenType;
		switch (TargetScreenType)
		{
		case TScreen.IMainScreen:
			_o.TargetScreen.Value = (this.TargetScreen<IMainScreen>().HasValue ? this.TargetScreen<IMainScreen>().Value.UnPack() : null);
			break;
		case TScreen.ISubScreen:
			_o.TargetScreen.Value = (this.TargetScreen<ISubScreen>().HasValue ? this.TargetScreen<ISubScreen>().Value.UnPack() : null);
			break;
		}
		_o.TargetSubScreenConfig = (TargetSubScreenConfig.HasValue ? TargetSubScreenConfig.Value.UnPack() : null);
		_o.Transition = (Transition.HasValue ? Transition.Value.UnPack() : null);
	}

	public static Offset<ISetSubScreenData> Pack(FlatBufferBuilder builder, ISetSubScreenDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TScreen targetScreen_type = ((_o.TargetScreen != null) ? _o.TargetScreen.Type : TScreen.NONE);
		int targetScreenOffset = ((_o.TargetScreen != null) ? TScreenUnion.Pack(builder, _o.TargetScreen) : 0);
		Offset<ISubScreenConfig> targetSubScreenConfigOffset = ((_o.TargetSubScreenConfig == null) ? default(Offset<ISubScreenConfig>) : ISubScreenConfig.Pack(builder, _o.TargetSubScreenConfig));
		Offset<ISubScreenTransition> transitionOffset = ((_o.Transition == null) ? default(Offset<ISubScreenTransition>) : ISubScreenTransition.Pack(builder, _o.Transition));
		return CreateISetSubScreenData(builder, targetScreen_type, targetScreenOffset, targetSubScreenConfigOffset, transitionOffset);
	}
}
