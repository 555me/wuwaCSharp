using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILeisureInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLeisureInteractOption OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLeisureInteractOption.NONE;
			}
			return (TLeisureInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SceneEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static ILeisureInteract GetRootAsILeisureInteract(ByteBuffer _bb)
	{
		return GetRootAsILeisureInteract(_bb, default);
	}

	public static ILeisureInteract GetRootAsILeisureInteract(ByteBuffer _bb, ILeisureInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILeisureInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBounce OptionAsIBounce()
	{
		return this.Option<IBounce>().Value;
	}

	public ICatapult OptionAsICatapult()
	{
		return this.Option<ICatapult>().Value;
	}

	public ICustomSkill OptionAsICustomSkill()
	{
		return this.Option<ICustomSkill>().Value;
	}

	public IFailurePoseInteract OptionAsIFailurePoseInteract()
	{
		return this.Option<IFailurePoseInteract>().Value;
	}

	public IFaithJump OptionAsIFaithJump()
	{
		return this.Option<IFaithJump>().Value;
	}

	public IFoxAutoJump OptionAsIFoxAutoJump()
	{
		return this.Option<IFoxAutoJump>().Value;
	}

	public IFoxPickUp OptionAsIFoxPickUp()
	{
		return this.Option<IFoxPickUp>().Value;
	}

	public IFoxPushBox OptionAsIFoxPushBox()
	{
		return this.Option<IFoxPushBox>().Value;
	}

	public IFoxPutDown OptionAsIFoxPutDown()
	{
		return this.Option<IFoxPutDown>().Value;
	}

	public IFoxReversePush OptionAsIFoxReversePush()
	{
		return this.Option<IFoxReversePush>().Value;
	}

	public IGameplayPose1Interact OptionAsIGameplayPose1Interact()
	{
		return this.Option<IGameplayPose1Interact>().Value;
	}

	public IGameplayPose2Interact OptionAsIGameplayPose2Interact()
	{
		return this.Option<IGameplayPose2Interact>().Value;
	}

	public IGameplayPose3Interact OptionAsIGameplayPose3Interact()
	{
		return this.Option<IGameplayPose3Interact>().Value;
	}

	public IGetOffMotorcycleInteract OptionAsIGetOffMotorcycleInteract()
	{
		return this.Option<IGetOffMotorcycleInteract>().Value;
	}

	public IGetUp OptionAsIGetUp()
	{
		return this.Option<IGetUp>().Value;
	}

	public IGlide OptionAsIGlide()
	{
		return this.Option<IGlide>().Value;
	}

	public IHookLockInteract OptionAsIHookLockInteract()
	{
		return this.Option<IHookLockInteract>().Value;
	}

	public IKiteHookInteract OptionAsIKiteHookInteract()
	{
		return this.Option<IKiteHookInteract>().Value;
	}

	public ILandSlideEndInteract OptionAsILandSlideEndInteract()
	{
		return this.Option<ILandSlideEndInteract>().Value;
	}

	public ILandSlideInteract OptionAsILandSlideInteract()
	{
		return this.Option<ILandSlideInteract>().Value;
	}

	public IManipulate OptionAsIManipulate()
	{
		return this.Option<IManipulate>().Value;
	}

	public IMechEscortFly OptionAsIMechEscortFly()
	{
		return this.Option<IMechEscortFly>().Value;
	}

	public IMechStunt OptionAsIMechStunt()
	{
		return this.Option<IMechStunt>().Value;
	}

	public IMoneHackingDoorInteract OptionAsIMoneHackingDoorInteract()
	{
		return this.Option<IMoneHackingDoorInteract>().Value;
	}

	public IMotorBounce OptionAsIMotorBounce()
	{
		return this.Option<IMotorBounce>().Value;
	}

	public IMotorCatapult OptionAsIMotorCatapult()
	{
		return this.Option<IMotorCatapult>().Value;
	}

	public IMotorEnterSlide OptionAsIMotorEnterSlide()
	{
		return this.Option<IMotorEnterSlide>().Value;
	}

	public IMotorSoarInteract OptionAsIMotorSoarInteract()
	{
		return this.Option<IMotorSoarInteract>().Value;
	}

	public IPainCoveringHead OptionAsIPainCoveringHead()
	{
		return this.Option<IPainCoveringHead>().Value;
	}

	public IParticipateGroupPatrol OptionAsIParticipateGroupPatrol()
	{
		return this.Option<IParticipateGroupPatrol>().Value;
	}

	public IQiuyuanLongPressQinggong OptionAsIQiuyuanLongPressQinggong()
	{
		return this.Option<IQiuyuanLongPressQinggong>().Value;
	}

	public IQiuyuanQinggongEnd OptionAsIQiuyuanQinggongEnd()
	{
		return this.Option<IQiuyuanQinggongEnd>().Value;
	}

	public IQiuyuanQinggongExploration1 OptionAsIQiuyuanQinggongExploration1()
	{
		return this.Option<IQiuyuanQinggongExploration1>().Value;
	}

	public IQiuyuanQinggongExploration2 OptionAsIQiuyuanQinggongExploration2()
	{
		return this.Option<IQiuyuanQinggongExploration2>().Value;
	}

	public IQiuyuanQinggongExploration3 OptionAsIQiuyuanQinggongExploration3()
	{
		return this.Option<IQiuyuanQinggongExploration3>().Value;
	}

	public IQiuyuanQinggongExploration4 OptionAsIQiuyuanQinggongExploration4()
	{
		return this.Option<IQiuyuanQinggongExploration4>().Value;
	}

	public IQiuyuanQinggongHovering OptionAsIQiuyuanQinggongHovering()
	{
		return this.Option<IQiuyuanQinggongHovering>().Value;
	}

	public IQiuyuanQinggongStraight OptionAsIQiuyuanQinggongStraight()
	{
		return this.Option<IQiuyuanQinggongStraight>().Value;
	}

	public IRideMotorcycleInteract OptionAsIRideMotorcycleInteract()
	{
		return this.Option<IRideMotorcycleInteract>().Value;
	}

	public ISitDown OptionAsISitDown()
	{
		return this.Option<ISitDown>().Value;
	}

	public ISitOnGround OptionAsISitOnGround()
	{
		return this.Option<ISitOnGround>().Value;
	}

	public ISoar OptionAsISoar()
	{
		return this.Option<ISoar>().Value;
	}

	public ISoar2 OptionAsISoar2()
	{
		return this.Option<ISoar2>().Value;
	}

	public IStandControl OptionAsIStandControl()
	{
		return this.Option<IStandControl>().Value;
	}

	public IStandControl2 OptionAsIStandControl2()
	{
		return this.Option<IStandControl2>().Value;
	}

	public ISunPalaceInteract OptionAsISunPalaceInteract()
	{
		return this.Option<ISunPalaceInteract>().Value;
	}

	public ISuperCatapult OptionAsISuperCatapult()
	{
		return this.Option<ISuperCatapult>().Value;
	}

	public ISwing OptionAsISwing()
	{
		return this.Option<ISwing>().Value;
	}

	public ISwingGetUp OptionAsISwingGetUp()
	{
		return this.Option<ISwingGetUp>().Value;
	}

	public IWindProtagonistParkour1 OptionAsIWindProtagonistParkour1()
	{
		return this.Option<IWindProtagonistParkour1>().Value;
	}

	public IWindProtagonistParkour2 OptionAsIWindProtagonistParkour2()
	{
		return this.Option<IWindProtagonistParkour2>().Value;
	}

	public IWindProtagonistParkour3 OptionAsIWindProtagonistParkour3()
	{
		return this.Option<IWindProtagonistParkour3>().Value;
	}

	public IWindProtagonistParkour4 OptionAsIWindProtagonistParkour4()
	{
		return this.Option<IWindProtagonistParkour4>().Value;
	}

	public IWindProtagonistParkour5 OptionAsIWindProtagonistParkour5()
	{
		return this.Option<IWindProtagonistParkour5>().Value;
	}

	public static Offset<ILeisureInteract> CreateILeisureInteract(FlatBufferBuilder builder, TLeisureInteractOption Option_type = TLeisureInteractOption.NONE, int OptionOffset = 0, int SceneEntity = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSceneEntity(builder, SceneEntity);
		AddOption(builder, OptionOffset);
		AddNullMask(builder, NullMask);
		AddOptionType(builder, Option_type);
		return EndILeisureInteract(builder);
	}

	public static void StartILeisureInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TLeisureInteractOption optionType)
	{
		builder.AddByte(0, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(1, optionOffset, 0);
	}

	public static void AddSceneEntity(FlatBufferBuilder builder, int sceneEntity)
	{
		builder.AddInt(2, sceneEntity, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ILeisureInteract> EndILeisureInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILeisureInteract>(builder.EndTable());
	}

	public ILeisureInteractT UnPack()
	{
		ILeisureInteractT leisureInteractT = new ILeisureInteractT();
		UnPackTo(leisureInteractT);
		return leisureInteractT;
	}

	public void UnPackTo(ILeisureInteractT _o)
	{
		_o.Option = new TLeisureInteractOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TLeisureInteractOption.IBounce:
			_o.Option.Value = (this.Option<IBounce>().HasValue ? this.Option<IBounce>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ICatapult:
			_o.Option.Value = (this.Option<ICatapult>().HasValue ? this.Option<ICatapult>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ICustomSkill:
			_o.Option.Value = (this.Option<ICustomSkill>().HasValue ? this.Option<ICustomSkill>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFailurePoseInteract:
			_o.Option.Value = (this.Option<IFailurePoseInteract>().HasValue ? this.Option<IFailurePoseInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFaithJump:
			_o.Option.Value = (this.Option<IFaithJump>().HasValue ? this.Option<IFaithJump>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFoxAutoJump:
			_o.Option.Value = (this.Option<IFoxAutoJump>().HasValue ? this.Option<IFoxAutoJump>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFoxPickUp:
			_o.Option.Value = (this.Option<IFoxPickUp>().HasValue ? this.Option<IFoxPickUp>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFoxPushBox:
			_o.Option.Value = (this.Option<IFoxPushBox>().HasValue ? this.Option<IFoxPushBox>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFoxPutDown:
			_o.Option.Value = (this.Option<IFoxPutDown>().HasValue ? this.Option<IFoxPutDown>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IFoxReversePush:
			_o.Option.Value = (this.Option<IFoxReversePush>().HasValue ? this.Option<IFoxReversePush>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IGameplayPose1Interact:
			_o.Option.Value = (this.Option<IGameplayPose1Interact>().HasValue ? this.Option<IGameplayPose1Interact>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IGameplayPose2Interact:
			_o.Option.Value = (this.Option<IGameplayPose2Interact>().HasValue ? this.Option<IGameplayPose2Interact>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IGameplayPose3Interact:
			_o.Option.Value = (this.Option<IGameplayPose3Interact>().HasValue ? this.Option<IGameplayPose3Interact>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IGetOffMotorcycleInteract:
			_o.Option.Value = (this.Option<IGetOffMotorcycleInteract>().HasValue ? this.Option<IGetOffMotorcycleInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IGetUp:
			_o.Option.Value = (this.Option<IGetUp>().HasValue ? this.Option<IGetUp>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IGlide:
			_o.Option.Value = (this.Option<IGlide>().HasValue ? this.Option<IGlide>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IHookLockInteract:
			_o.Option.Value = (this.Option<IHookLockInteract>().HasValue ? this.Option<IHookLockInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IKiteHookInteract:
			_o.Option.Value = (this.Option<IKiteHookInteract>().HasValue ? this.Option<IKiteHookInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ILandSlideEndInteract:
			_o.Option.Value = (this.Option<ILandSlideEndInteract>().HasValue ? this.Option<ILandSlideEndInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ILandSlideInteract:
			_o.Option.Value = (this.Option<ILandSlideInteract>().HasValue ? this.Option<ILandSlideInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IManipulate:
			_o.Option.Value = (this.Option<IManipulate>().HasValue ? this.Option<IManipulate>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMechEscortFly:
			_o.Option.Value = (this.Option<IMechEscortFly>().HasValue ? this.Option<IMechEscortFly>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMechStunt:
			_o.Option.Value = (this.Option<IMechStunt>().HasValue ? this.Option<IMechStunt>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMoneHackingDoorInteract:
			_o.Option.Value = (this.Option<IMoneHackingDoorInteract>().HasValue ? this.Option<IMoneHackingDoorInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMotorBounce:
			_o.Option.Value = (this.Option<IMotorBounce>().HasValue ? this.Option<IMotorBounce>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMotorCatapult:
			_o.Option.Value = (this.Option<IMotorCatapult>().HasValue ? this.Option<IMotorCatapult>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMotorEnterSlide:
			_o.Option.Value = (this.Option<IMotorEnterSlide>().HasValue ? this.Option<IMotorEnterSlide>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IMotorSoarInteract:
			_o.Option.Value = (this.Option<IMotorSoarInteract>().HasValue ? this.Option<IMotorSoarInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IPainCoveringHead:
			_o.Option.Value = (this.Option<IPainCoveringHead>().HasValue ? this.Option<IPainCoveringHead>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IParticipateGroupPatrol:
			_o.Option.Value = (this.Option<IParticipateGroupPatrol>().HasValue ? this.Option<IParticipateGroupPatrol>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanLongPressQinggong:
			_o.Option.Value = (this.Option<IQiuyuanLongPressQinggong>().HasValue ? this.Option<IQiuyuanLongPressQinggong>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongEnd:
			_o.Option.Value = (this.Option<IQiuyuanQinggongEnd>().HasValue ? this.Option<IQiuyuanQinggongEnd>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongExploration1:
			_o.Option.Value = (this.Option<IQiuyuanQinggongExploration1>().HasValue ? this.Option<IQiuyuanQinggongExploration1>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongExploration2:
			_o.Option.Value = (this.Option<IQiuyuanQinggongExploration2>().HasValue ? this.Option<IQiuyuanQinggongExploration2>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongExploration3:
			_o.Option.Value = (this.Option<IQiuyuanQinggongExploration3>().HasValue ? this.Option<IQiuyuanQinggongExploration3>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongExploration4:
			_o.Option.Value = (this.Option<IQiuyuanQinggongExploration4>().HasValue ? this.Option<IQiuyuanQinggongExploration4>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongHovering:
			_o.Option.Value = (this.Option<IQiuyuanQinggongHovering>().HasValue ? this.Option<IQiuyuanQinggongHovering>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IQiuyuanQinggongStraight:
			_o.Option.Value = (this.Option<IQiuyuanQinggongStraight>().HasValue ? this.Option<IQiuyuanQinggongStraight>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IRideMotorcycleInteract:
			_o.Option.Value = (this.Option<IRideMotorcycleInteract>().HasValue ? this.Option<IRideMotorcycleInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISitDown:
			_o.Option.Value = (this.Option<ISitDown>().HasValue ? this.Option<ISitDown>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISitOnGround:
			_o.Option.Value = (this.Option<ISitOnGround>().HasValue ? this.Option<ISitOnGround>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISoar:
			_o.Option.Value = (this.Option<ISoar>().HasValue ? this.Option<ISoar>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISoar2:
			_o.Option.Value = (this.Option<ISoar2>().HasValue ? this.Option<ISoar2>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IStandControl:
			_o.Option.Value = (this.Option<IStandControl>().HasValue ? this.Option<IStandControl>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IStandControl2:
			_o.Option.Value = (this.Option<IStandControl2>().HasValue ? this.Option<IStandControl2>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISunPalaceInteract:
			_o.Option.Value = (this.Option<ISunPalaceInteract>().HasValue ? this.Option<ISunPalaceInteract>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISuperCatapult:
			_o.Option.Value = (this.Option<ISuperCatapult>().HasValue ? this.Option<ISuperCatapult>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISwing:
			_o.Option.Value = (this.Option<ISwing>().HasValue ? this.Option<ISwing>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.ISwingGetUp:
			_o.Option.Value = (this.Option<ISwingGetUp>().HasValue ? this.Option<ISwingGetUp>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IWindProtagonistParkour1:
			_o.Option.Value = (this.Option<IWindProtagonistParkour1>().HasValue ? this.Option<IWindProtagonistParkour1>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IWindProtagonistParkour2:
			_o.Option.Value = (this.Option<IWindProtagonistParkour2>().HasValue ? this.Option<IWindProtagonistParkour2>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IWindProtagonistParkour3:
			_o.Option.Value = (this.Option<IWindProtagonistParkour3>().HasValue ? this.Option<IWindProtagonistParkour3>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IWindProtagonistParkour4:
			_o.Option.Value = (this.Option<IWindProtagonistParkour4>().HasValue ? this.Option<IWindProtagonistParkour4>().Value.UnPack() : null);
			break;
		case TLeisureInteractOption.IWindProtagonistParkour5:
			_o.Option.Value = (this.Option<IWindProtagonistParkour5>().HasValue ? this.Option<IWindProtagonistParkour5>().Value.UnPack() : null);
			break;
		}
		_o.SceneEntity = SceneEntity;
		_o.NullMask = NullMask;
	}

	public static Offset<ILeisureInteract> Pack(FlatBufferBuilder builder, ILeisureInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLeisureInteractOption option_type = ((_o.Option != null) ? _o.Option.Type : TLeisureInteractOption.NONE);
		int optionOffset = ((_o.Option != null) ? TLeisureInteractOptionUnion.Pack(builder, _o.Option) : 0);
		return CreateILeisureInteract(builder, option_type, optionOffset, _o.SceneEntity, _o.NullMask);
	}
}
