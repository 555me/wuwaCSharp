using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLeisureInteractOptionUnion
{
	public TLeisureInteractOption Type { get; set; }

	public object Value { get; set; }

	public TLeisureInteractOptionUnion()
	{
		Type = TLeisureInteractOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBounceT AsIBounce()
	{
		return As<IBounceT>();
	}

	public static TLeisureInteractOptionUnion FromIBounce(IBounceT _ibounce)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IBounce,
			Value = _ibounce
		};
	}

	public ICatapultT AsICatapult()
	{
		return As<ICatapultT>();
	}

	public static TLeisureInteractOptionUnion FromICatapult(ICatapultT _icatapult)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ICatapult,
			Value = _icatapult
		};
	}

	public ICustomSkillT AsICustomSkill()
	{
		return As<ICustomSkillT>();
	}

	public static TLeisureInteractOptionUnion FromICustomSkill(ICustomSkillT _icustomskill)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ICustomSkill,
			Value = _icustomskill
		};
	}

	public IFailurePoseInteractT AsIFailurePoseInteract()
	{
		return As<IFailurePoseInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIFailurePoseInteract(IFailurePoseInteractT _ifailureposeinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFailurePoseInteract,
			Value = _ifailureposeinteract
		};
	}

	public IFaithJumpT AsIFaithJump()
	{
		return As<IFaithJumpT>();
	}

	public static TLeisureInteractOptionUnion FromIFaithJump(IFaithJumpT _ifaithjump)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFaithJump,
			Value = _ifaithjump
		};
	}

	public IFoxAutoJumpT AsIFoxAutoJump()
	{
		return As<IFoxAutoJumpT>();
	}

	public static TLeisureInteractOptionUnion FromIFoxAutoJump(IFoxAutoJumpT _ifoxautojump)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFoxAutoJump,
			Value = _ifoxautojump
		};
	}

	public IFoxPickUpT AsIFoxPickUp()
	{
		return As<IFoxPickUpT>();
	}

	public static TLeisureInteractOptionUnion FromIFoxPickUp(IFoxPickUpT _ifoxpickup)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFoxPickUp,
			Value = _ifoxpickup
		};
	}

	public IFoxPushBoxT AsIFoxPushBox()
	{
		return As<IFoxPushBoxT>();
	}

	public static TLeisureInteractOptionUnion FromIFoxPushBox(IFoxPushBoxT _ifoxpushbox)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFoxPushBox,
			Value = _ifoxpushbox
		};
	}

	public IFoxPutDownT AsIFoxPutDown()
	{
		return As<IFoxPutDownT>();
	}

	public static TLeisureInteractOptionUnion FromIFoxPutDown(IFoxPutDownT _ifoxputdown)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFoxPutDown,
			Value = _ifoxputdown
		};
	}

	public IFoxReversePushT AsIFoxReversePush()
	{
		return As<IFoxReversePushT>();
	}

	public static TLeisureInteractOptionUnion FromIFoxReversePush(IFoxReversePushT _ifoxreversepush)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IFoxReversePush,
			Value = _ifoxreversepush
		};
	}

	public IGameplayPose1InteractT AsIGameplayPose1Interact()
	{
		return As<IGameplayPose1InteractT>();
	}

	public static TLeisureInteractOptionUnion FromIGameplayPose1Interact(IGameplayPose1InteractT _igameplaypose1interact)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IGameplayPose1Interact,
			Value = _igameplaypose1interact
		};
	}

	public IGameplayPose2InteractT AsIGameplayPose2Interact()
	{
		return As<IGameplayPose2InteractT>();
	}

	public static TLeisureInteractOptionUnion FromIGameplayPose2Interact(IGameplayPose2InteractT _igameplaypose2interact)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IGameplayPose2Interact,
			Value = _igameplaypose2interact
		};
	}

	public IGameplayPose3InteractT AsIGameplayPose3Interact()
	{
		return As<IGameplayPose3InteractT>();
	}

	public static TLeisureInteractOptionUnion FromIGameplayPose3Interact(IGameplayPose3InteractT _igameplaypose3interact)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IGameplayPose3Interact,
			Value = _igameplaypose3interact
		};
	}

	public IGetOffMotorcycleInteractT AsIGetOffMotorcycleInteract()
	{
		return As<IGetOffMotorcycleInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIGetOffMotorcycleInteract(IGetOffMotorcycleInteractT _igetoffmotorcycleinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IGetOffMotorcycleInteract,
			Value = _igetoffmotorcycleinteract
		};
	}

	public IGetUpT AsIGetUp()
	{
		return As<IGetUpT>();
	}

	public static TLeisureInteractOptionUnion FromIGetUp(IGetUpT _igetup)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IGetUp,
			Value = _igetup
		};
	}

	public IGlideT AsIGlide()
	{
		return As<IGlideT>();
	}

	public static TLeisureInteractOptionUnion FromIGlide(IGlideT _iglide)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IGlide,
			Value = _iglide
		};
	}

	public IHookLockInteractT AsIHookLockInteract()
	{
		return As<IHookLockInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIHookLockInteract(IHookLockInteractT _ihooklockinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IHookLockInteract,
			Value = _ihooklockinteract
		};
	}

	public IKiteHookInteractT AsIKiteHookInteract()
	{
		return As<IKiteHookInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIKiteHookInteract(IKiteHookInteractT _ikitehookinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IKiteHookInteract,
			Value = _ikitehookinteract
		};
	}

	public ILandSlideEndInteractT AsILandSlideEndInteract()
	{
		return As<ILandSlideEndInteractT>();
	}

	public static TLeisureInteractOptionUnion FromILandSlideEndInteract(ILandSlideEndInteractT _ilandslideendinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ILandSlideEndInteract,
			Value = _ilandslideendinteract
		};
	}

	public ILandSlideInteractT AsILandSlideInteract()
	{
		return As<ILandSlideInteractT>();
	}

	public static TLeisureInteractOptionUnion FromILandSlideInteract(ILandSlideInteractT _ilandslideinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ILandSlideInteract,
			Value = _ilandslideinteract
		};
	}

	public IManipulateT AsIManipulate()
	{
		return As<IManipulateT>();
	}

	public static TLeisureInteractOptionUnion FromIManipulate(IManipulateT _imanipulate)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IManipulate,
			Value = _imanipulate
		};
	}

	public IMechEscortFlyT AsIMechEscortFly()
	{
		return As<IMechEscortFlyT>();
	}

	public static TLeisureInteractOptionUnion FromIMechEscortFly(IMechEscortFlyT _imechescortfly)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMechEscortFly,
			Value = _imechescortfly
		};
	}

	public IMechStuntT AsIMechStunt()
	{
		return As<IMechStuntT>();
	}

	public static TLeisureInteractOptionUnion FromIMechStunt(IMechStuntT _imechstunt)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMechStunt,
			Value = _imechstunt
		};
	}

	public IMoneHackingDoorInteractT AsIMoneHackingDoorInteract()
	{
		return As<IMoneHackingDoorInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIMoneHackingDoorInteract(IMoneHackingDoorInteractT _imonehackingdoorinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMoneHackingDoorInteract,
			Value = _imonehackingdoorinteract
		};
	}

	public IMotorBounceT AsIMotorBounce()
	{
		return As<IMotorBounceT>();
	}

	public static TLeisureInteractOptionUnion FromIMotorBounce(IMotorBounceT _imotorbounce)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMotorBounce,
			Value = _imotorbounce
		};
	}

	public IMotorCatapultT AsIMotorCatapult()
	{
		return As<IMotorCatapultT>();
	}

	public static TLeisureInteractOptionUnion FromIMotorCatapult(IMotorCatapultT _imotorcatapult)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMotorCatapult,
			Value = _imotorcatapult
		};
	}

	public IMotorEnterSlideT AsIMotorEnterSlide()
	{
		return As<IMotorEnterSlideT>();
	}

	public static TLeisureInteractOptionUnion FromIMotorEnterSlide(IMotorEnterSlideT _imotorenterslide)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMotorEnterSlide,
			Value = _imotorenterslide
		};
	}

	public IMotorSoarInteractT AsIMotorSoarInteract()
	{
		return As<IMotorSoarInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIMotorSoarInteract(IMotorSoarInteractT _imotorsoarinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IMotorSoarInteract,
			Value = _imotorsoarinteract
		};
	}

	public IPainCoveringHeadT AsIPainCoveringHead()
	{
		return As<IPainCoveringHeadT>();
	}

	public static TLeisureInteractOptionUnion FromIPainCoveringHead(IPainCoveringHeadT _ipaincoveringhead)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IPainCoveringHead,
			Value = _ipaincoveringhead
		};
	}

	public IParticipateGroupPatrolT AsIParticipateGroupPatrol()
	{
		return As<IParticipateGroupPatrolT>();
	}

	public static TLeisureInteractOptionUnion FromIParticipateGroupPatrol(IParticipateGroupPatrolT _iparticipategrouppatrol)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IParticipateGroupPatrol,
			Value = _iparticipategrouppatrol
		};
	}

	public IQiuyuanLongPressQinggongT AsIQiuyuanLongPressQinggong()
	{
		return As<IQiuyuanLongPressQinggongT>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanLongPressQinggong(IQiuyuanLongPressQinggongT _iqiuyuanlongpressqinggong)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanLongPressQinggong,
			Value = _iqiuyuanlongpressqinggong
		};
	}

	public IQiuyuanQinggongEndT AsIQiuyuanQinggongEnd()
	{
		return As<IQiuyuanQinggongEndT>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongEnd(IQiuyuanQinggongEndT _iqiuyuanqinggongend)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongEnd,
			Value = _iqiuyuanqinggongend
		};
	}

	public IQiuyuanQinggongExploration1T AsIQiuyuanQinggongExploration1()
	{
		return As<IQiuyuanQinggongExploration1T>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongExploration1(IQiuyuanQinggongExploration1T _iqiuyuanqinggongexploration1)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongExploration1,
			Value = _iqiuyuanqinggongexploration1
		};
	}

	public IQiuyuanQinggongExploration2T AsIQiuyuanQinggongExploration2()
	{
		return As<IQiuyuanQinggongExploration2T>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongExploration2(IQiuyuanQinggongExploration2T _iqiuyuanqinggongexploration2)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongExploration2,
			Value = _iqiuyuanqinggongexploration2
		};
	}

	public IQiuyuanQinggongExploration3T AsIQiuyuanQinggongExploration3()
	{
		return As<IQiuyuanQinggongExploration3T>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongExploration3(IQiuyuanQinggongExploration3T _iqiuyuanqinggongexploration3)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongExploration3,
			Value = _iqiuyuanqinggongexploration3
		};
	}

	public IQiuyuanQinggongExploration4T AsIQiuyuanQinggongExploration4()
	{
		return As<IQiuyuanQinggongExploration4T>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongExploration4(IQiuyuanQinggongExploration4T _iqiuyuanqinggongexploration4)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongExploration4,
			Value = _iqiuyuanqinggongexploration4
		};
	}

	public IQiuyuanQinggongHoveringT AsIQiuyuanQinggongHovering()
	{
		return As<IQiuyuanQinggongHoveringT>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongHovering(IQiuyuanQinggongHoveringT _iqiuyuanqinggonghovering)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongHovering,
			Value = _iqiuyuanqinggonghovering
		};
	}

	public IQiuyuanQinggongStraightT AsIQiuyuanQinggongStraight()
	{
		return As<IQiuyuanQinggongStraightT>();
	}

	public static TLeisureInteractOptionUnion FromIQiuyuanQinggongStraight(IQiuyuanQinggongStraightT _iqiuyuanqinggongstraight)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IQiuyuanQinggongStraight,
			Value = _iqiuyuanqinggongstraight
		};
	}

	public IRideMotorcycleInteractT AsIRideMotorcycleInteract()
	{
		return As<IRideMotorcycleInteractT>();
	}

	public static TLeisureInteractOptionUnion FromIRideMotorcycleInteract(IRideMotorcycleInteractT _iridemotorcycleinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IRideMotorcycleInteract,
			Value = _iridemotorcycleinteract
		};
	}

	public ISitDownT AsISitDown()
	{
		return As<ISitDownT>();
	}

	public static TLeisureInteractOptionUnion FromISitDown(ISitDownT _isitdown)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISitDown,
			Value = _isitdown
		};
	}

	public ISitOnGroundT AsISitOnGround()
	{
		return As<ISitOnGroundT>();
	}

	public static TLeisureInteractOptionUnion FromISitOnGround(ISitOnGroundT _isitonground)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISitOnGround,
			Value = _isitonground
		};
	}

	public ISoarT AsISoar()
	{
		return As<ISoarT>();
	}

	public static TLeisureInteractOptionUnion FromISoar(ISoarT _isoar)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISoar,
			Value = _isoar
		};
	}

	public ISoar2T AsISoar2()
	{
		return As<ISoar2T>();
	}

	public static TLeisureInteractOptionUnion FromISoar2(ISoar2T _isoar2)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISoar2,
			Value = _isoar2
		};
	}

	public IStandControlT AsIStandControl()
	{
		return As<IStandControlT>();
	}

	public static TLeisureInteractOptionUnion FromIStandControl(IStandControlT _istandcontrol)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IStandControl,
			Value = _istandcontrol
		};
	}

	public IStandControl2T AsIStandControl2()
	{
		return As<IStandControl2T>();
	}

	public static TLeisureInteractOptionUnion FromIStandControl2(IStandControl2T _istandcontrol2)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IStandControl2,
			Value = _istandcontrol2
		};
	}

	public ISunPalaceInteractT AsISunPalaceInteract()
	{
		return As<ISunPalaceInteractT>();
	}

	public static TLeisureInteractOptionUnion FromISunPalaceInteract(ISunPalaceInteractT _isunpalaceinteract)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISunPalaceInteract,
			Value = _isunpalaceinteract
		};
	}

	public ISuperCatapultT AsISuperCatapult()
	{
		return As<ISuperCatapultT>();
	}

	public static TLeisureInteractOptionUnion FromISuperCatapult(ISuperCatapultT _isupercatapult)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISuperCatapult,
			Value = _isupercatapult
		};
	}

	public ISwingT AsISwing()
	{
		return As<ISwingT>();
	}

	public static TLeisureInteractOptionUnion FromISwing(ISwingT _iswing)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISwing,
			Value = _iswing
		};
	}

	public ISwingGetUpT AsISwingGetUp()
	{
		return As<ISwingGetUpT>();
	}

	public static TLeisureInteractOptionUnion FromISwingGetUp(ISwingGetUpT _iswinggetup)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.ISwingGetUp,
			Value = _iswinggetup
		};
	}

	public IWindProtagonistParkour1T AsIWindProtagonistParkour1()
	{
		return As<IWindProtagonistParkour1T>();
	}

	public static TLeisureInteractOptionUnion FromIWindProtagonistParkour1(IWindProtagonistParkour1T _iwindprotagonistparkour1)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IWindProtagonistParkour1,
			Value = _iwindprotagonistparkour1
		};
	}

	public IWindProtagonistParkour2T AsIWindProtagonistParkour2()
	{
		return As<IWindProtagonistParkour2T>();
	}

	public static TLeisureInteractOptionUnion FromIWindProtagonistParkour2(IWindProtagonistParkour2T _iwindprotagonistparkour2)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IWindProtagonistParkour2,
			Value = _iwindprotagonistparkour2
		};
	}

	public IWindProtagonistParkour3T AsIWindProtagonistParkour3()
	{
		return As<IWindProtagonistParkour3T>();
	}

	public static TLeisureInteractOptionUnion FromIWindProtagonistParkour3(IWindProtagonistParkour3T _iwindprotagonistparkour3)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IWindProtagonistParkour3,
			Value = _iwindprotagonistparkour3
		};
	}

	public IWindProtagonistParkour4T AsIWindProtagonistParkour4()
	{
		return As<IWindProtagonistParkour4T>();
	}

	public static TLeisureInteractOptionUnion FromIWindProtagonistParkour4(IWindProtagonistParkour4T _iwindprotagonistparkour4)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IWindProtagonistParkour4,
			Value = _iwindprotagonistparkour4
		};
	}

	public IWindProtagonistParkour5T AsIWindProtagonistParkour5()
	{
		return As<IWindProtagonistParkour5T>();
	}

	public static TLeisureInteractOptionUnion FromIWindProtagonistParkour5(IWindProtagonistParkour5T _iwindprotagonistparkour5)
	{
		return new TLeisureInteractOptionUnion
		{
			Type = TLeisureInteractOption.IWindProtagonistParkour5,
			Value = _iwindprotagonistparkour5
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLeisureInteractOptionUnion _o)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLeisureInteractOption.IBounce => IBounce.Pack(builder, _o.AsIBounce()).Value, 
			TLeisureInteractOption.ICatapult => ICatapult.Pack(builder, _o.AsICatapult()).Value, 
			TLeisureInteractOption.ICustomSkill => ICustomSkill.Pack(builder, _o.AsICustomSkill()).Value, 
			TLeisureInteractOption.IFailurePoseInteract => IFailurePoseInteract.Pack(builder, _o.AsIFailurePoseInteract()).Value, 
			TLeisureInteractOption.IFaithJump => IFaithJump.Pack(builder, _o.AsIFaithJump()).Value, 
			TLeisureInteractOption.IFoxAutoJump => IFoxAutoJump.Pack(builder, _o.AsIFoxAutoJump()).Value, 
			TLeisureInteractOption.IFoxPickUp => IFoxPickUp.Pack(builder, _o.AsIFoxPickUp()).Value, 
			TLeisureInteractOption.IFoxPushBox => IFoxPushBox.Pack(builder, _o.AsIFoxPushBox()).Value, 
			TLeisureInteractOption.IFoxPutDown => IFoxPutDown.Pack(builder, _o.AsIFoxPutDown()).Value, 
			TLeisureInteractOption.IFoxReversePush => IFoxReversePush.Pack(builder, _o.AsIFoxReversePush()).Value, 
			TLeisureInteractOption.IGameplayPose1Interact => IGameplayPose1Interact.Pack(builder, _o.AsIGameplayPose1Interact()).Value, 
			TLeisureInteractOption.IGameplayPose2Interact => IGameplayPose2Interact.Pack(builder, _o.AsIGameplayPose2Interact()).Value, 
			TLeisureInteractOption.IGameplayPose3Interact => IGameplayPose3Interact.Pack(builder, _o.AsIGameplayPose3Interact()).Value, 
			TLeisureInteractOption.IGetOffMotorcycleInteract => IGetOffMotorcycleInteract.Pack(builder, _o.AsIGetOffMotorcycleInteract()).Value, 
			TLeisureInteractOption.IGetUp => IGetUp.Pack(builder, _o.AsIGetUp()).Value, 
			TLeisureInteractOption.IGlide => IGlide.Pack(builder, _o.AsIGlide()).Value, 
			TLeisureInteractOption.IHookLockInteract => IHookLockInteract.Pack(builder, _o.AsIHookLockInteract()).Value, 
			TLeisureInteractOption.IKiteHookInteract => IKiteHookInteract.Pack(builder, _o.AsIKiteHookInteract()).Value, 
			TLeisureInteractOption.ILandSlideEndInteract => ILandSlideEndInteract.Pack(builder, _o.AsILandSlideEndInteract()).Value, 
			TLeisureInteractOption.ILandSlideInteract => ILandSlideInteract.Pack(builder, _o.AsILandSlideInteract()).Value, 
			TLeisureInteractOption.IManipulate => IManipulate.Pack(builder, _o.AsIManipulate()).Value, 
			TLeisureInteractOption.IMechEscortFly => IMechEscortFly.Pack(builder, _o.AsIMechEscortFly()).Value, 
			TLeisureInteractOption.IMechStunt => IMechStunt.Pack(builder, _o.AsIMechStunt()).Value, 
			TLeisureInteractOption.IMoneHackingDoorInteract => IMoneHackingDoorInteract.Pack(builder, _o.AsIMoneHackingDoorInteract()).Value, 
			TLeisureInteractOption.IMotorBounce => IMotorBounce.Pack(builder, _o.AsIMotorBounce()).Value, 
			TLeisureInteractOption.IMotorCatapult => IMotorCatapult.Pack(builder, _o.AsIMotorCatapult()).Value, 
			TLeisureInteractOption.IMotorEnterSlide => IMotorEnterSlide.Pack(builder, _o.AsIMotorEnterSlide()).Value, 
			TLeisureInteractOption.IMotorSoarInteract => IMotorSoarInteract.Pack(builder, _o.AsIMotorSoarInteract()).Value, 
			TLeisureInteractOption.IPainCoveringHead => IPainCoveringHead.Pack(builder, _o.AsIPainCoveringHead()).Value, 
			TLeisureInteractOption.IParticipateGroupPatrol => IParticipateGroupPatrol.Pack(builder, _o.AsIParticipateGroupPatrol()).Value, 
			TLeisureInteractOption.IQiuyuanLongPressQinggong => IQiuyuanLongPressQinggong.Pack(builder, _o.AsIQiuyuanLongPressQinggong()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongEnd => IQiuyuanQinggongEnd.Pack(builder, _o.AsIQiuyuanQinggongEnd()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongExploration1 => IQiuyuanQinggongExploration1.Pack(builder, _o.AsIQiuyuanQinggongExploration1()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongExploration2 => IQiuyuanQinggongExploration2.Pack(builder, _o.AsIQiuyuanQinggongExploration2()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongExploration3 => IQiuyuanQinggongExploration3.Pack(builder, _o.AsIQiuyuanQinggongExploration3()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongExploration4 => IQiuyuanQinggongExploration4.Pack(builder, _o.AsIQiuyuanQinggongExploration4()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongHovering => IQiuyuanQinggongHovering.Pack(builder, _o.AsIQiuyuanQinggongHovering()).Value, 
			TLeisureInteractOption.IQiuyuanQinggongStraight => IQiuyuanQinggongStraight.Pack(builder, _o.AsIQiuyuanQinggongStraight()).Value, 
			TLeisureInteractOption.IRideMotorcycleInteract => IRideMotorcycleInteract.Pack(builder, _o.AsIRideMotorcycleInteract()).Value, 
			TLeisureInteractOption.ISitDown => ISitDown.Pack(builder, _o.AsISitDown()).Value, 
			TLeisureInteractOption.ISitOnGround => ISitOnGround.Pack(builder, _o.AsISitOnGround()).Value, 
			TLeisureInteractOption.ISoar => ISoar.Pack(builder, _o.AsISoar()).Value, 
			TLeisureInteractOption.ISoar2 => ISoar2.Pack(builder, _o.AsISoar2()).Value, 
			TLeisureInteractOption.IStandControl => IStandControl.Pack(builder, _o.AsIStandControl()).Value, 
			TLeisureInteractOption.IStandControl2 => IStandControl2.Pack(builder, _o.AsIStandControl2()).Value, 
			TLeisureInteractOption.ISunPalaceInteract => ISunPalaceInteract.Pack(builder, _o.AsISunPalaceInteract()).Value, 
			TLeisureInteractOption.ISuperCatapult => ISuperCatapult.Pack(builder, _o.AsISuperCatapult()).Value, 
			TLeisureInteractOption.ISwing => ISwing.Pack(builder, _o.AsISwing()).Value, 
			TLeisureInteractOption.ISwingGetUp => ISwingGetUp.Pack(builder, _o.AsISwingGetUp()).Value, 
			TLeisureInteractOption.IWindProtagonistParkour1 => IWindProtagonistParkour1.Pack(builder, _o.AsIWindProtagonistParkour1()).Value, 
			TLeisureInteractOption.IWindProtagonistParkour2 => IWindProtagonistParkour2.Pack(builder, _o.AsIWindProtagonistParkour2()).Value, 
			TLeisureInteractOption.IWindProtagonistParkour3 => IWindProtagonistParkour3.Pack(builder, _o.AsIWindProtagonistParkour3()).Value, 
			TLeisureInteractOption.IWindProtagonistParkour4 => IWindProtagonistParkour4.Pack(builder, _o.AsIWindProtagonistParkour4()).Value, 
			TLeisureInteractOption.IWindProtagonistParkour5 => IWindProtagonistParkour5.Pack(builder, _o.AsIWindProtagonistParkour5()).Value, 
			_ => 0, 
		};
	}
}
