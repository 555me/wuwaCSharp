using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IHookInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHookInteractType_Union)typeId switch
		{
			IHookInteractType_Union.IHookInteractType => IHookInteractTypeVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IFixedPointHook => IFixedPointHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IMovementPointHook => IMovementPointHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.ISuiGuangHook => ISuiGuangHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IWaterBoxBigWeaponHook => IWaterBoxBigWeaponHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IMechTransformHook => IMechTransformHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IKiteHook => IKiteHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IRagDollJumpingPoint => IRagDollJumpingPointVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IRagDollClimbingPoint => IRagDollClimbingPointVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IFoxJumpingPoint => IFoxJumpingPointVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.ISlashHook => ISlashHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IChargeSlashHook => IChargeSlashHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IGravityHook => IGravityHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IFlyingFeather => IFlyingFeatherVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IPilotThrow => IPilotThrowVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.ISunSpiritLauncher => ISunSpiritLauncherVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.ICableWay => ICableWayVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IFollowerShoot => IFollowerShootVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IMotorPullInteract => IMotorPullInteractVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IHookSpaceStationEnergyCore => IHookSpaceStationEnergyCoreVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IMotorEjectHook => IMotorEjectHookVerify.Verify(verifier, tablePos), 
			IHookInteractType_Union.IChongLouHook => IChongLouHookVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
