using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILeisureInteractType_UnionUnion
{
	public ILeisureInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public ILeisureInteractType_UnionUnion()
	{
		Type = ILeisureInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILeisureInteractTypeT AsILeisureInteractType()
	{
		return As<ILeisureInteractTypeT>();
	}

	public static ILeisureInteractType_UnionUnion FromILeisureInteractType(ILeisureInteractTypeT _ileisureinteracttype)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ILeisureInteractType,
			Value = _ileisureinteracttype
		};
	}

	public ICustomSkillT AsICustomSkill()
	{
		return As<ICustomSkillT>();
	}

	public static ILeisureInteractType_UnionUnion FromICustomSkill(ICustomSkillT _icustomskill)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ICustomSkill,
			Value = _icustomskill
		};
	}

	public ISitDownT AsISitDown()
	{
		return As<ISitDownT>();
	}

	public static ILeisureInteractType_UnionUnion FromISitDown(ISitDownT _isitdown)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISitDown,
			Value = _isitdown
		};
	}

	public ISitOnGroundT AsISitOnGround()
	{
		return As<ISitOnGroundT>();
	}

	public static ILeisureInteractType_UnionUnion FromISitOnGround(ISitOnGroundT _isitonground)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISitOnGround,
			Value = _isitonground
		};
	}

	public IBounceT AsIBounce()
	{
		return As<IBounceT>();
	}

	public static ILeisureInteractType_UnionUnion FromIBounce(IBounceT _ibounce)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IBounce,
			Value = _ibounce
		};
	}

	public IMotorBounceT AsIMotorBounce()
	{
		return As<IMotorBounceT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMotorBounce(IMotorBounceT _imotorbounce)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMotorBounce,
			Value = _imotorbounce
		};
	}

	public IMotorCatapultT AsIMotorCatapult()
	{
		return As<IMotorCatapultT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMotorCatapult(IMotorCatapultT _imotorcatapult)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMotorCatapult,
			Value = _imotorcatapult
		};
	}

	public ICatapultT AsICatapult()
	{
		return As<ICatapultT>();
	}

	public static ILeisureInteractType_UnionUnion FromICatapult(ICatapultT _icatapult)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ICatapult,
			Value = _icatapult
		};
	}

	public ISuperCatapultT AsISuperCatapult()
	{
		return As<ISuperCatapultT>();
	}

	public static ILeisureInteractType_UnionUnion FromISuperCatapult(ISuperCatapultT _isupercatapult)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISuperCatapult,
			Value = _isupercatapult
		};
	}

	public IManipulateT AsIManipulate()
	{
		return As<IManipulateT>();
	}

	public static ILeisureInteractType_UnionUnion FromIManipulate(IManipulateT _imanipulate)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IManipulate,
			Value = _imanipulate
		};
	}

	public IStandControlT AsIStandControl()
	{
		return As<IStandControlT>();
	}

	public static ILeisureInteractType_UnionUnion FromIStandControl(IStandControlT _istandcontrol)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IStandControl,
			Value = _istandcontrol
		};
	}

	public IStandControl2T AsIStandControl2()
	{
		return As<IStandControl2T>();
	}

	public static ILeisureInteractType_UnionUnion FromIStandControl2(IStandControl2T _istandcontrol2)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IStandControl2,
			Value = _istandcontrol2
		};
	}

	public ISoarT AsISoar()
	{
		return As<ISoarT>();
	}

	public static ILeisureInteractType_UnionUnion FromISoar(ISoarT _isoar)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISoar,
			Value = _isoar
		};
	}

	public ISoar2T AsISoar2()
	{
		return As<ISoar2T>();
	}

	public static ILeisureInteractType_UnionUnion FromISoar2(ISoar2T _isoar2)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISoar2,
			Value = _isoar2
		};
	}

	public IGlideT AsIGlide()
	{
		return As<IGlideT>();
	}

	public static ILeisureInteractType_UnionUnion FromIGlide(IGlideT _iglide)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IGlide,
			Value = _iglide
		};
	}

	public IGetUpT AsIGetUp()
	{
		return As<IGetUpT>();
	}

	public static ILeisureInteractType_UnionUnion FromIGetUp(IGetUpT _igetup)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IGetUp,
			Value = _igetup
		};
	}

	public IHookLockInteractT AsIHookLockInteract()
	{
		return As<IHookLockInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIHookLockInteract(IHookLockInteractT _ihooklockinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IHookLockInteract,
			Value = _ihooklockinteract
		};
	}

	public IKiteHookInteractT AsIKiteHookInteract()
	{
		return As<IKiteHookInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIKiteHookInteract(IKiteHookInteractT _ikitehookinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IKiteHookInteract,
			Value = _ikitehookinteract
		};
	}

	public IFailurePoseInteractT AsIFailurePoseInteract()
	{
		return As<IFailurePoseInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFailurePoseInteract(IFailurePoseInteractT _ifailureposeinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFailurePoseInteract,
			Value = _ifailureposeinteract
		};
	}

	public IGameplayPose1InteractT AsIGameplayPose1Interact()
	{
		return As<IGameplayPose1InteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIGameplayPose1Interact(IGameplayPose1InteractT _igameplaypose1interact)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IGameplayPose1Interact,
			Value = _igameplaypose1interact
		};
	}

	public IGameplayPose2InteractT AsIGameplayPose2Interact()
	{
		return As<IGameplayPose2InteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIGameplayPose2Interact(IGameplayPose2InteractT _igameplaypose2interact)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IGameplayPose2Interact,
			Value = _igameplaypose2interact
		};
	}

	public IGameplayPose3InteractT AsIGameplayPose3Interact()
	{
		return As<IGameplayPose3InteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIGameplayPose3Interact(IGameplayPose3InteractT _igameplaypose3interact)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IGameplayPose3Interact,
			Value = _igameplaypose3interact
		};
	}

	public IFaithJumpT AsIFaithJump()
	{
		return As<IFaithJumpT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFaithJump(IFaithJumpT _ifaithjump)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFaithJump,
			Value = _ifaithjump
		};
	}

	public IWindProtagonistParkour1T AsIWindProtagonistParkour1()
	{
		return As<IWindProtagonistParkour1T>();
	}

	public static ILeisureInteractType_UnionUnion FromIWindProtagonistParkour1(IWindProtagonistParkour1T _iwindprotagonistparkour1)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IWindProtagonistParkour1,
			Value = _iwindprotagonistparkour1
		};
	}

	public IWindProtagonistParkour2T AsIWindProtagonistParkour2()
	{
		return As<IWindProtagonistParkour2T>();
	}

	public static ILeisureInteractType_UnionUnion FromIWindProtagonistParkour2(IWindProtagonistParkour2T _iwindprotagonistparkour2)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IWindProtagonistParkour2,
			Value = _iwindprotagonistparkour2
		};
	}

	public IWindProtagonistParkour3T AsIWindProtagonistParkour3()
	{
		return As<IWindProtagonistParkour3T>();
	}

	public static ILeisureInteractType_UnionUnion FromIWindProtagonistParkour3(IWindProtagonistParkour3T _iwindprotagonistparkour3)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IWindProtagonistParkour3,
			Value = _iwindprotagonistparkour3
		};
	}

	public IWindProtagonistParkour4T AsIWindProtagonistParkour4()
	{
		return As<IWindProtagonistParkour4T>();
	}

	public static ILeisureInteractType_UnionUnion FromIWindProtagonistParkour4(IWindProtagonistParkour4T _iwindprotagonistparkour4)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IWindProtagonistParkour4,
			Value = _iwindprotagonistparkour4
		};
	}

	public IWindProtagonistParkour5T AsIWindProtagonistParkour5()
	{
		return As<IWindProtagonistParkour5T>();
	}

	public static ILeisureInteractType_UnionUnion FromIWindProtagonistParkour5(IWindProtagonistParkour5T _iwindprotagonistparkour5)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IWindProtagonistParkour5,
			Value = _iwindprotagonistparkour5
		};
	}

	public IPainCoveringHeadT AsIPainCoveringHead()
	{
		return As<IPainCoveringHeadT>();
	}

	public static ILeisureInteractType_UnionUnion FromIPainCoveringHead(IPainCoveringHeadT _ipaincoveringhead)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IPainCoveringHead,
			Value = _ipaincoveringhead
		};
	}

	public ISwingT AsISwing()
	{
		return As<ISwingT>();
	}

	public static ILeisureInteractType_UnionUnion FromISwing(ISwingT _iswing)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISwing,
			Value = _iswing
		};
	}

	public ISwingGetUpT AsISwingGetUp()
	{
		return As<ISwingGetUpT>();
	}

	public static ILeisureInteractType_UnionUnion FromISwingGetUp(ISwingGetUpT _iswinggetup)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISwingGetUp,
			Value = _iswinggetup
		};
	}

	public IMotorEnterSlideT AsIMotorEnterSlide()
	{
		return As<IMotorEnterSlideT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMotorEnterSlide(IMotorEnterSlideT _imotorenterslide)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMotorEnterSlide,
			Value = _imotorenterslide
		};
	}

	public IQiuyuanLongPressQinggongT AsIQiuyuanLongPressQinggong()
	{
		return As<IQiuyuanLongPressQinggongT>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanLongPressQinggong(IQiuyuanLongPressQinggongT _iqiuyuanlongpressqinggong)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanLongPressQinggong,
			Value = _iqiuyuanlongpressqinggong
		};
	}

	public IQiuyuanQinggongEndT AsIQiuyuanQinggongEnd()
	{
		return As<IQiuyuanQinggongEndT>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongEnd(IQiuyuanQinggongEndT _iqiuyuanqinggongend)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongEnd,
			Value = _iqiuyuanqinggongend
		};
	}

	public IQiuyuanQinggongExploration1T AsIQiuyuanQinggongExploration1()
	{
		return As<IQiuyuanQinggongExploration1T>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongExploration1(IQiuyuanQinggongExploration1T _iqiuyuanqinggongexploration1)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongExploration1,
			Value = _iqiuyuanqinggongexploration1
		};
	}

	public IQiuyuanQinggongExploration2T AsIQiuyuanQinggongExploration2()
	{
		return As<IQiuyuanQinggongExploration2T>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongExploration2(IQiuyuanQinggongExploration2T _iqiuyuanqinggongexploration2)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongExploration2,
			Value = _iqiuyuanqinggongexploration2
		};
	}

	public IQiuyuanQinggongExploration3T AsIQiuyuanQinggongExploration3()
	{
		return As<IQiuyuanQinggongExploration3T>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongExploration3(IQiuyuanQinggongExploration3T _iqiuyuanqinggongexploration3)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongExploration3,
			Value = _iqiuyuanqinggongexploration3
		};
	}

	public IQiuyuanQinggongExploration4T AsIQiuyuanQinggongExploration4()
	{
		return As<IQiuyuanQinggongExploration4T>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongExploration4(IQiuyuanQinggongExploration4T _iqiuyuanqinggongexploration4)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongExploration4,
			Value = _iqiuyuanqinggongexploration4
		};
	}

	public IQiuyuanQinggongStraightT AsIQiuyuanQinggongStraight()
	{
		return As<IQiuyuanQinggongStraightT>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongStraight(IQiuyuanQinggongStraightT _iqiuyuanqinggongstraight)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongStraight,
			Value = _iqiuyuanqinggongstraight
		};
	}

	public IQiuyuanQinggongHoveringT AsIQiuyuanQinggongHovering()
	{
		return As<IQiuyuanQinggongHoveringT>();
	}

	public static ILeisureInteractType_UnionUnion FromIQiuyuanQinggongHovering(IQiuyuanQinggongHoveringT _iqiuyuanqinggonghovering)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IQiuyuanQinggongHovering,
			Value = _iqiuyuanqinggonghovering
		};
	}

	public ISunPalaceInteractT AsISunPalaceInteract()
	{
		return As<ISunPalaceInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromISunPalaceInteract(ISunPalaceInteractT _isunpalaceinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ISunPalaceInteract,
			Value = _isunpalaceinteract
		};
	}

	public ILandSlideInteractT AsILandSlideInteract()
	{
		return As<ILandSlideInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromILandSlideInteract(ILandSlideInteractT _ilandslideinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ILandSlideInteract,
			Value = _ilandslideinteract
		};
	}

	public ILandSlideEndInteractT AsILandSlideEndInteract()
	{
		return As<ILandSlideEndInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromILandSlideEndInteract(ILandSlideEndInteractT _ilandslideendinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.ILandSlideEndInteract,
			Value = _ilandslideendinteract
		};
	}

	public IRideMotorcycleInteractT AsIRideMotorcycleInteract()
	{
		return As<IRideMotorcycleInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIRideMotorcycleInteract(IRideMotorcycleInteractT _iridemotorcycleinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IRideMotorcycleInteract,
			Value = _iridemotorcycleinteract
		};
	}

	public IGetOffMotorcycleInteractT AsIGetOffMotorcycleInteract()
	{
		return As<IGetOffMotorcycleInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIGetOffMotorcycleInteract(IGetOffMotorcycleInteractT _igetoffmotorcycleinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IGetOffMotorcycleInteract,
			Value = _igetoffmotorcycleinteract
		};
	}

	public IMoneHackingDoorInteractT AsIMoneHackingDoorInteract()
	{
		return As<IMoneHackingDoorInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMoneHackingDoorInteract(IMoneHackingDoorInteractT _imonehackingdoorinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMoneHackingDoorInteract,
			Value = _imonehackingdoorinteract
		};
	}

	public IMotorSoarInteractT AsIMotorSoarInteract()
	{
		return As<IMotorSoarInteractT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMotorSoarInteract(IMotorSoarInteractT _imotorsoarinteract)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMotorSoarInteract,
			Value = _imotorsoarinteract
		};
	}

	public IParticipateGroupPatrolT AsIParticipateGroupPatrol()
	{
		return As<IParticipateGroupPatrolT>();
	}

	public static ILeisureInteractType_UnionUnion FromIParticipateGroupPatrol(IParticipateGroupPatrolT _iparticipategrouppatrol)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IParticipateGroupPatrol,
			Value = _iparticipategrouppatrol
		};
	}

	public IFoxPickUpT AsIFoxPickUp()
	{
		return As<IFoxPickUpT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFoxPickUp(IFoxPickUpT _ifoxpickup)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFoxPickUp,
			Value = _ifoxpickup
		};
	}

	public IFoxPutDownT AsIFoxPutDown()
	{
		return As<IFoxPutDownT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFoxPutDown(IFoxPutDownT _ifoxputdown)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFoxPutDown,
			Value = _ifoxputdown
		};
	}

	public IFoxPushBoxT AsIFoxPushBox()
	{
		return As<IFoxPushBoxT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFoxPushBox(IFoxPushBoxT _ifoxpushbox)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFoxPushBox,
			Value = _ifoxpushbox
		};
	}

	public IFoxReversePushT AsIFoxReversePush()
	{
		return As<IFoxReversePushT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFoxReversePush(IFoxReversePushT _ifoxreversepush)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFoxReversePush,
			Value = _ifoxreversepush
		};
	}

	public IFoxAutoJumpT AsIFoxAutoJump()
	{
		return As<IFoxAutoJumpT>();
	}

	public static ILeisureInteractType_UnionUnion FromIFoxAutoJump(IFoxAutoJumpT _ifoxautojump)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IFoxAutoJump,
			Value = _ifoxautojump
		};
	}

	public IMechStuntT AsIMechStunt()
	{
		return As<IMechStuntT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMechStunt(IMechStuntT _imechstunt)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMechStunt,
			Value = _imechstunt
		};
	}

	public IMechEscortFlyT AsIMechEscortFly()
	{
		return As<IMechEscortFlyT>();
	}

	public static ILeisureInteractType_UnionUnion FromIMechEscortFly(IMechEscortFlyT _imechescortfly)
	{
		return new ILeisureInteractType_UnionUnion
		{
			Type = ILeisureInteractType_Union.IMechEscortFly,
			Value = _imechescortfly
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILeisureInteractType_UnionUnion _o)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILeisureInteractType_Union.ILeisureInteractType => ILeisureInteractType.Pack(builder, _o.AsILeisureInteractType()).Value, 
			ILeisureInteractType_Union.ICustomSkill => ICustomSkill.Pack(builder, _o.AsICustomSkill()).Value, 
			ILeisureInteractType_Union.ISitDown => ISitDown.Pack(builder, _o.AsISitDown()).Value, 
			ILeisureInteractType_Union.ISitOnGround => ISitOnGround.Pack(builder, _o.AsISitOnGround()).Value, 
			ILeisureInteractType_Union.IBounce => IBounce.Pack(builder, _o.AsIBounce()).Value, 
			ILeisureInteractType_Union.IMotorBounce => IMotorBounce.Pack(builder, _o.AsIMotorBounce()).Value, 
			ILeisureInteractType_Union.IMotorCatapult => IMotorCatapult.Pack(builder, _o.AsIMotorCatapult()).Value, 
			ILeisureInteractType_Union.ICatapult => ICatapult.Pack(builder, _o.AsICatapult()).Value, 
			ILeisureInteractType_Union.ISuperCatapult => ISuperCatapult.Pack(builder, _o.AsISuperCatapult()).Value, 
			ILeisureInteractType_Union.IManipulate => IManipulate.Pack(builder, _o.AsIManipulate()).Value, 
			ILeisureInteractType_Union.IStandControl => IStandControl.Pack(builder, _o.AsIStandControl()).Value, 
			ILeisureInteractType_Union.IStandControl2 => IStandControl2.Pack(builder, _o.AsIStandControl2()).Value, 
			ILeisureInteractType_Union.ISoar => ISoar.Pack(builder, _o.AsISoar()).Value, 
			ILeisureInteractType_Union.ISoar2 => ISoar2.Pack(builder, _o.AsISoar2()).Value, 
			ILeisureInteractType_Union.IGlide => IGlide.Pack(builder, _o.AsIGlide()).Value, 
			ILeisureInteractType_Union.IGetUp => IGetUp.Pack(builder, _o.AsIGetUp()).Value, 
			ILeisureInteractType_Union.IHookLockInteract => IHookLockInteract.Pack(builder, _o.AsIHookLockInteract()).Value, 
			ILeisureInteractType_Union.IKiteHookInteract => IKiteHookInteract.Pack(builder, _o.AsIKiteHookInteract()).Value, 
			ILeisureInteractType_Union.IFailurePoseInteract => IFailurePoseInteract.Pack(builder, _o.AsIFailurePoseInteract()).Value, 
			ILeisureInteractType_Union.IGameplayPose1Interact => IGameplayPose1Interact.Pack(builder, _o.AsIGameplayPose1Interact()).Value, 
			ILeisureInteractType_Union.IGameplayPose2Interact => IGameplayPose2Interact.Pack(builder, _o.AsIGameplayPose2Interact()).Value, 
			ILeisureInteractType_Union.IGameplayPose3Interact => IGameplayPose3Interact.Pack(builder, _o.AsIGameplayPose3Interact()).Value, 
			ILeisureInteractType_Union.IFaithJump => IFaithJump.Pack(builder, _o.AsIFaithJump()).Value, 
			ILeisureInteractType_Union.IWindProtagonistParkour1 => IWindProtagonistParkour1.Pack(builder, _o.AsIWindProtagonistParkour1()).Value, 
			ILeisureInteractType_Union.IWindProtagonistParkour2 => IWindProtagonistParkour2.Pack(builder, _o.AsIWindProtagonistParkour2()).Value, 
			ILeisureInteractType_Union.IWindProtagonistParkour3 => IWindProtagonistParkour3.Pack(builder, _o.AsIWindProtagonistParkour3()).Value, 
			ILeisureInteractType_Union.IWindProtagonistParkour4 => IWindProtagonistParkour4.Pack(builder, _o.AsIWindProtagonistParkour4()).Value, 
			ILeisureInteractType_Union.IWindProtagonistParkour5 => IWindProtagonistParkour5.Pack(builder, _o.AsIWindProtagonistParkour5()).Value, 
			ILeisureInteractType_Union.IPainCoveringHead => IPainCoveringHead.Pack(builder, _o.AsIPainCoveringHead()).Value, 
			ILeisureInteractType_Union.ISwing => ISwing.Pack(builder, _o.AsISwing()).Value, 
			ILeisureInteractType_Union.ISwingGetUp => ISwingGetUp.Pack(builder, _o.AsISwingGetUp()).Value, 
			ILeisureInteractType_Union.IMotorEnterSlide => IMotorEnterSlide.Pack(builder, _o.AsIMotorEnterSlide()).Value, 
			ILeisureInteractType_Union.IQiuyuanLongPressQinggong => IQiuyuanLongPressQinggong.Pack(builder, _o.AsIQiuyuanLongPressQinggong()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongEnd => IQiuyuanQinggongEnd.Pack(builder, _o.AsIQiuyuanQinggongEnd()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration1 => IQiuyuanQinggongExploration1.Pack(builder, _o.AsIQiuyuanQinggongExploration1()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration2 => IQiuyuanQinggongExploration2.Pack(builder, _o.AsIQiuyuanQinggongExploration2()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration3 => IQiuyuanQinggongExploration3.Pack(builder, _o.AsIQiuyuanQinggongExploration3()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration4 => IQiuyuanQinggongExploration4.Pack(builder, _o.AsIQiuyuanQinggongExploration4()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongStraight => IQiuyuanQinggongStraight.Pack(builder, _o.AsIQiuyuanQinggongStraight()).Value, 
			ILeisureInteractType_Union.IQiuyuanQinggongHovering => IQiuyuanQinggongHovering.Pack(builder, _o.AsIQiuyuanQinggongHovering()).Value, 
			ILeisureInteractType_Union.ISunPalaceInteract => ISunPalaceInteract.Pack(builder, _o.AsISunPalaceInteract()).Value, 
			ILeisureInteractType_Union.ILandSlideInteract => ILandSlideInteract.Pack(builder, _o.AsILandSlideInteract()).Value, 
			ILeisureInteractType_Union.ILandSlideEndInteract => ILandSlideEndInteract.Pack(builder, _o.AsILandSlideEndInteract()).Value, 
			ILeisureInteractType_Union.IRideMotorcycleInteract => IRideMotorcycleInteract.Pack(builder, _o.AsIRideMotorcycleInteract()).Value, 
			ILeisureInteractType_Union.IGetOffMotorcycleInteract => IGetOffMotorcycleInteract.Pack(builder, _o.AsIGetOffMotorcycleInteract()).Value, 
			ILeisureInteractType_Union.IMoneHackingDoorInteract => IMoneHackingDoorInteract.Pack(builder, _o.AsIMoneHackingDoorInteract()).Value, 
			ILeisureInteractType_Union.IMotorSoarInteract => IMotorSoarInteract.Pack(builder, _o.AsIMotorSoarInteract()).Value, 
			ILeisureInteractType_Union.IParticipateGroupPatrol => IParticipateGroupPatrol.Pack(builder, _o.AsIParticipateGroupPatrol()).Value, 
			ILeisureInteractType_Union.IFoxPickUp => IFoxPickUp.Pack(builder, _o.AsIFoxPickUp()).Value, 
			ILeisureInteractType_Union.IFoxPutDown => IFoxPutDown.Pack(builder, _o.AsIFoxPutDown()).Value, 
			ILeisureInteractType_Union.IFoxPushBox => IFoxPushBox.Pack(builder, _o.AsIFoxPushBox()).Value, 
			ILeisureInteractType_Union.IFoxReversePush => IFoxReversePush.Pack(builder, _o.AsIFoxReversePush()).Value, 
			ILeisureInteractType_Union.IFoxAutoJump => IFoxAutoJump.Pack(builder, _o.AsIFoxAutoJump()).Value, 
			ILeisureInteractType_Union.IMechStunt => IMechStunt.Pack(builder, _o.AsIMechStunt()).Value, 
			ILeisureInteractType_Union.IMechEscortFly => IMechEscortFly.Pack(builder, _o.AsIMechEscortFly()).Value, 
			_ => 0, 
		};
	}
}
