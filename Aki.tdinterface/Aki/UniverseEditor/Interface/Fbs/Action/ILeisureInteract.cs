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

	public IBezierMove OptionAsIBezierMove()
	{
		return this.Option<IBezierMove>().Value;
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

	public IPickUpPhoto OptionAsIPickUpPhoto()
	{
		return this.Option<IPickUpPhoto>().Value;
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
}
