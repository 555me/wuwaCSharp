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
}
