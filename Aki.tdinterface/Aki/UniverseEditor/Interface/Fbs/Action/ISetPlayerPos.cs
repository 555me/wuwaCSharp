using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetPlayerPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTeleportConfig TelePortConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTeleportConfig.NONE;
			}
			return (TTeleportConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITelePortAfterTimeOut? TeammateTeleportConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITelePortAfterTimeOut).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTeleportTransitionOption TransitionOptionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TTeleportTransitionOption.NONE;
			}
			return (TTeleportTransitionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool DisableAutoFadeInScreen
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlinePreciseTransport
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsBanMapSound
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ISetPlayerPos GetRootAsISetPlayerPos(ByteBuffer _bb)
	{
		return GetRootAsISetPlayerPos(_bb, default);
	}

	public static ISetPlayerPos GetRootAsISetPlayerPos(ByteBuffer _bb, ISetPlayerPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetPlayerPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TelePortConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFixedPos TelePortConfigAsIFixedPos()
	{
		return this.TelePortConfig<IFixedPos>().Value;
	}

	public IGravityFlipFixedPos TelePortConfigAsIGravityFlipFixedPos()
	{
		return this.TelePortConfig<IGravityFlipFixedPos>().Value;
	}

	public INearestEntity TelePortConfigAsINearestEntity()
	{
		return this.TelePortConfig<INearestEntity>().Value;
	}

	public ISafePos TelePortConfigAsISafePos()
	{
		return this.TelePortConfig<ISafePos>().Value;
	}

	public TTable? TransitionOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITeleportTransitionInDigitalScreen TransitionOptionAsITeleportTransitionInDigitalScreen()
	{
		return this.TransitionOption<ITeleportTransitionInDigitalScreen>().Value;
	}

	public ITeleportTransitionInSeamlessType TransitionOptionAsITeleportTransitionInSeamlessType()
	{
		return this.TransitionOption<ITeleportTransitionInSeamlessType>().Value;
	}

	public ITeleportTransitionWithCenterText TransitionOptionAsITeleportTransitionWithCenterText()
	{
		return this.TransitionOption<ITeleportTransitionWithCenterText>().Value;
	}

	public ITeleportTransitionWithCharacterDisplay TransitionOptionAsITeleportTransitionWithCharacterDisplay()
	{
		return this.TransitionOption<ITeleportTransitionWithCharacterDisplay>().Value;
	}

	public ITeleportTransitionWithCustomLoading TransitionOptionAsITeleportTransitionWithCustomLoading()
	{
		return this.TransitionOption<ITeleportTransitionWithCustomLoading>().Value;
	}

	public ITeleportTransitionWithCustomScreen TransitionOptionAsITeleportTransitionWithCustomScreen()
	{
		return this.TransitionOption<ITeleportTransitionWithCustomScreen>().Value;
	}

	public ITeleportTransitionWithEffect TransitionOptionAsITeleportTransitionWithEffect()
	{
		return this.TransitionOption<ITeleportTransitionWithEffect>().Value;
	}

	public ITeleportTransitionWithFadeInScreen TransitionOptionAsITeleportTransitionWithFadeInScreen()
	{
		return this.TransitionOption<ITeleportTransitionWithFadeInScreen>().Value;
	}

	public ITeleportTransitionWithMp4 TransitionOptionAsITeleportTransitionWithMp4()
	{
		return this.TransitionOption<ITeleportTransitionWithMp4>().Value;
	}

	public ITeleportTransitionWithPlayFlow TransitionOptionAsITeleportTransitionWithPlayFlow()
	{
		return this.TransitionOption<ITeleportTransitionWithPlayFlow>().Value;
	}

	public ITeleportTransitionWithSpecialCustomLoading TransitionOptionAsITeleportTransitionWithSpecialCustomLoading()
	{
		return this.TransitionOption<ITeleportTransitionWithSpecialCustomLoading>().Value;
	}

	public static Offset<ISetPlayerPos> CreateISetPlayerPos(FlatBufferBuilder builder, TTeleportConfig TelePortConfig_type = TTeleportConfig.NONE, int TelePortConfigOffset = 0, Offset<ITelePortAfterTimeOut> TeammateTeleportConfigOffset = default(Offset<ITelePortAfterTimeOut>), TTeleportTransitionOption TransitionOption_type = TTeleportTransitionOption.NONE, int TransitionOptionOffset = 0, bool DisableAutoFadeInScreen = false, bool OnlinePreciseTransport = false, bool IsBanMapSound = false, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddTransitionOption(builder, TransitionOptionOffset);
		AddTeammateTeleportConfig(builder, TeammateTeleportConfigOffset);
		AddTelePortConfig(builder, TelePortConfigOffset);
		AddNullMask(builder, NullMask);
		AddIsBanMapSound(builder, IsBanMapSound);
		AddOnlinePreciseTransport(builder, OnlinePreciseTransport);
		AddDisableAutoFadeInScreen(builder, DisableAutoFadeInScreen);
		AddTransitionOptionType(builder, TransitionOption_type);
		AddTelePortConfigType(builder, TelePortConfig_type);
		return EndISetPlayerPos(builder);
	}

	public static void StartISetPlayerPos(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddTelePortConfigType(FlatBufferBuilder builder, TTeleportConfig telePortConfigType)
	{
		builder.AddByte(0, (byte)telePortConfigType, (byte)0);
	}

	public static void AddTelePortConfig(FlatBufferBuilder builder, int telePortConfigOffset)
	{
		builder.AddOffset(1, telePortConfigOffset, 0);
	}

	public static void AddTeammateTeleportConfig(FlatBufferBuilder builder, Offset<ITelePortAfterTimeOut> teammateTeleportConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, teammateTeleportConfigOffset.Value, 0);
	}

	public static void AddTransitionOptionType(FlatBufferBuilder builder, TTeleportTransitionOption transitionOptionType)
	{
		builder.AddByte(3, (byte)transitionOptionType, (byte)0);
	}

	public static void AddTransitionOption(FlatBufferBuilder builder, int transitionOptionOffset)
	{
		builder.AddOffset(4, transitionOptionOffset, 0);
	}

	public static void AddDisableAutoFadeInScreen(FlatBufferBuilder builder, bool disableAutoFadeInScreen)
	{
		builder.AddBool(5, disableAutoFadeInScreen, false);
	}

	public static void AddOnlinePreciseTransport(FlatBufferBuilder builder, bool onlinePreciseTransport)
	{
		builder.AddBool(6, onlinePreciseTransport, false);
	}

	public static void AddIsBanMapSound(FlatBufferBuilder builder, bool isBanMapSound)
	{
		builder.AddBool(7, isBanMapSound, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ISetPlayerPos> EndISetPlayerPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetPlayerPos>(builder.EndTable());
	}

	public ISetPlayerPosT UnPack()
	{
		ISetPlayerPosT setPlayerPosT = new ISetPlayerPosT();
		UnPackTo(setPlayerPosT);
		return setPlayerPosT;
	}

	public void UnPackTo(ISetPlayerPosT _o)
	{
		_o.TelePortConfig = new TTeleportConfigUnion();
		_o.TelePortConfig.Type = TelePortConfigType;
		switch (TelePortConfigType)
		{
		case TTeleportConfig.IFixedPos:
			_o.TelePortConfig.Value = (this.TelePortConfig<IFixedPos>().HasValue ? this.TelePortConfig<IFixedPos>().Value.UnPack() : null);
			break;
		case TTeleportConfig.IGravityFlipFixedPos:
			_o.TelePortConfig.Value = (this.TelePortConfig<IGravityFlipFixedPos>().HasValue ? this.TelePortConfig<IGravityFlipFixedPos>().Value.UnPack() : null);
			break;
		case TTeleportConfig.INearestEntity:
			_o.TelePortConfig.Value = (this.TelePortConfig<INearestEntity>().HasValue ? this.TelePortConfig<INearestEntity>().Value.UnPack() : null);
			break;
		case TTeleportConfig.ISafePos:
			_o.TelePortConfig.Value = (this.TelePortConfig<ISafePos>().HasValue ? this.TelePortConfig<ISafePos>().Value.UnPack() : null);
			break;
		}
		_o.TeammateTeleportConfig = (TeammateTeleportConfig.HasValue ? TeammateTeleportConfig.Value.UnPack() : null);
		_o.TransitionOption = new TTeleportTransitionOptionUnion();
		_o.TransitionOption.Type = TransitionOptionType;
		switch (TransitionOptionType)
		{
		case TTeleportTransitionOption.ITeleportTransitionInDigitalScreen:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionInDigitalScreen>().HasValue ? this.TransitionOption<ITeleportTransitionInDigitalScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionInSeamlessType:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionInSeamlessType>().HasValue ? this.TransitionOption<ITeleportTransitionInSeamlessType>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCenterText:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCenterText>().HasValue ? this.TransitionOption<ITeleportTransitionWithCenterText>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCharacterDisplay>().HasValue ? this.TransitionOption<ITeleportTransitionWithCharacterDisplay>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomLoading:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCustomLoading>().HasValue ? this.TransitionOption<ITeleportTransitionWithCustomLoading>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomScreen:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCustomScreen>().HasValue ? this.TransitionOption<ITeleportTransitionWithCustomScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithEffect:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithEffect>().HasValue ? this.TransitionOption<ITeleportTransitionWithEffect>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithFadeInScreen>().HasValue ? this.TransitionOption<ITeleportTransitionWithFadeInScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithMp4:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithMp4>().HasValue ? this.TransitionOption<ITeleportTransitionWithMp4>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithPlayFlow:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithPlayFlow>().HasValue ? this.TransitionOption<ITeleportTransitionWithPlayFlow>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithSpecialCustomLoading>().HasValue ? this.TransitionOption<ITeleportTransitionWithSpecialCustomLoading>().Value.UnPack() : null);
			break;
		}
		_o.DisableAutoFadeInScreen = DisableAutoFadeInScreen;
		_o.OnlinePreciseTransport = OnlinePreciseTransport;
		_o.IsBanMapSound = IsBanMapSound;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetPlayerPos> Pack(FlatBufferBuilder builder, ISetPlayerPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTeleportConfig telePortConfig_type = ((_o.TelePortConfig != null) ? _o.TelePortConfig.Type : TTeleportConfig.NONE);
		int telePortConfigOffset = ((_o.TelePortConfig != null) ? TTeleportConfigUnion.Pack(builder, _o.TelePortConfig) : 0);
		Offset<ITelePortAfterTimeOut> teammateTeleportConfigOffset = ((_o.TeammateTeleportConfig == null) ? default(Offset<ITelePortAfterTimeOut>) : ITelePortAfterTimeOut.Pack(builder, _o.TeammateTeleportConfig));
		TTeleportTransitionOption transitionOption_type = ((_o.TransitionOption != null) ? _o.TransitionOption.Type : TTeleportTransitionOption.NONE);
		int transitionOptionOffset = ((_o.TransitionOption != null) ? TTeleportTransitionOptionUnion.Pack(builder, _o.TransitionOption) : 0);
		return CreateISetPlayerPos(builder, telePortConfig_type, telePortConfigOffset, teammateTeleportConfigOffset, transitionOption_type, transitionOptionOffset, _o.DisableAutoFadeInScreen, _o.OnlinePreciseTransport, _o.IsBanMapSound, _o.NullMask);
	}
}
