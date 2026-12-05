using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLeisureInteractOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLeisureInteractOption)typeId switch
		{
			TLeisureInteractOption.IBounce => IBounceVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ICatapult => ICatapultVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ICustomSkill => ICustomSkillVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFailurePoseInteract => IFailurePoseInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFaithJump => IFaithJumpVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFoxAutoJump => IFoxAutoJumpVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFoxPickUp => IFoxPickUpVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFoxPushBox => IFoxPushBoxVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFoxPutDown => IFoxPutDownVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IFoxReversePush => IFoxReversePushVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IGameplayPose1Interact => IGameplayPose1InteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IGameplayPose2Interact => IGameplayPose2InteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IGameplayPose3Interact => IGameplayPose3InteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IGetOffMotorcycleInteract => IGetOffMotorcycleInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IGetUp => IGetUpVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IGlide => IGlideVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IHookLockInteract => IHookLockInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IKiteHookInteract => IKiteHookInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ILandSlideEndInteract => ILandSlideEndInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ILandSlideInteract => ILandSlideInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IManipulate => IManipulateVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMechEscortFly => IMechEscortFlyVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMechStunt => IMechStuntVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMoneHackingDoorInteract => IMoneHackingDoorInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMotorBounce => IMotorBounceVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMotorCatapult => IMotorCatapultVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMotorEnterSlide => IMotorEnterSlideVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IMotorSoarInteract => IMotorSoarInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IPainCoveringHead => IPainCoveringHeadVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IParticipateGroupPatrol => IParticipateGroupPatrolVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanLongPressQinggong => IQiuyuanLongPressQinggongVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongEnd => IQiuyuanQinggongEndVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongExploration1 => IQiuyuanQinggongExploration1Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongExploration2 => IQiuyuanQinggongExploration2Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongExploration3 => IQiuyuanQinggongExploration3Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongExploration4 => IQiuyuanQinggongExploration4Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongHovering => IQiuyuanQinggongHoveringVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IQiuyuanQinggongStraight => IQiuyuanQinggongStraightVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IRideMotorcycleInteract => IRideMotorcycleInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISitDown => ISitDownVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISitOnGround => ISitOnGroundVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISoar => ISoarVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISoar2 => ISoar2Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IStandControl => IStandControlVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IStandControl2 => IStandControl2Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISunPalaceInteract => ISunPalaceInteractVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISuperCatapult => ISuperCatapultVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISwing => ISwingVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.ISwingGetUp => ISwingGetUpVerify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IWindProtagonistParkour1 => IWindProtagonistParkour1Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IWindProtagonistParkour2 => IWindProtagonistParkour2Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IWindProtagonistParkour3 => IWindProtagonistParkour3Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IWindProtagonistParkour4 => IWindProtagonistParkour4Verify.Verify(verifier, tablePos), 
			TLeisureInteractOption.IWindProtagonistParkour5 => IWindProtagonistParkour5Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
