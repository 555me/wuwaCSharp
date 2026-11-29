using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILeisureInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILeisureInteractType_Union)typeId switch
		{
			ILeisureInteractType_Union.ILeisureInteractType => ILeisureInteractTypeVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ICustomSkill => ICustomSkillVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISitDown => ISitDownVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISitOnGround => ISitOnGroundVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IBounce => IBounceVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMotorBounce => IMotorBounceVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMotorCatapult => IMotorCatapultVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ICatapult => ICatapultVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISuperCatapult => ISuperCatapultVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IManipulate => IManipulateVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IStandControl => IStandControlVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IStandControl2 => IStandControl2Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISoar => ISoarVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISoar2 => ISoar2Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IGlide => IGlideVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IGetUp => IGetUpVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IHookLockInteract => IHookLockInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IKiteHookInteract => IKiteHookInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFailurePoseInteract => IFailurePoseInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IGameplayPose1Interact => IGameplayPose1InteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IGameplayPose2Interact => IGameplayPose2InteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IGameplayPose3Interact => IGameplayPose3InteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFaithJump => IFaithJumpVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IWindProtagonistParkour1 => IWindProtagonistParkour1Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IWindProtagonistParkour2 => IWindProtagonistParkour2Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IWindProtagonistParkour3 => IWindProtagonistParkour3Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IWindProtagonistParkour4 => IWindProtagonistParkour4Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IWindProtagonistParkour5 => IWindProtagonistParkour5Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IPainCoveringHead => IPainCoveringHeadVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISwing => ISwingVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISwingGetUp => ISwingGetUpVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMotorEnterSlide => IMotorEnterSlideVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanLongPressQinggong => IQiuyuanLongPressQinggongVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongEnd => IQiuyuanQinggongEndVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration1 => IQiuyuanQinggongExploration1Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration2 => IQiuyuanQinggongExploration2Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration3 => IQiuyuanQinggongExploration3Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongExploration4 => IQiuyuanQinggongExploration4Verify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongStraight => IQiuyuanQinggongStraightVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IQiuyuanQinggongHovering => IQiuyuanQinggongHoveringVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ISunPalaceInteract => ISunPalaceInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ILandSlideInteract => ILandSlideInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.ILandSlideEndInteract => ILandSlideEndInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IRideMotorcycleInteract => IRideMotorcycleInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IGetOffMotorcycleInteract => IGetOffMotorcycleInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMoneHackingDoorInteract => IMoneHackingDoorInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMotorSoarInteract => IMotorSoarInteractVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IParticipateGroupPatrol => IParticipateGroupPatrolVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFoxPickUp => IFoxPickUpVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFoxPutDown => IFoxPutDownVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFoxPushBox => IFoxPushBoxVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFoxReversePush => IFoxReversePushVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IFoxAutoJump => IFoxAutoJumpVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMechStunt => IMechStuntVerify.Verify(verifier, tablePos), 
			ILeisureInteractType_Union.IMechEscortFly => IMechEscortFlyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
