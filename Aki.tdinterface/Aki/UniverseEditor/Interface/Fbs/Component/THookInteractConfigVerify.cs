using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class THookInteractConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THookInteractConfig)typeId switch
		{
			THookInteractConfig.ICableWay => ICableWayVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IChargeSlashHook => IChargeSlashHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IChongLouHook => IChongLouHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IFixedPointHook => IFixedPointHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IFlyingFeather => IFlyingFeatherVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IFollowerShoot => IFollowerShootVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IFoxJumpingPoint => IFoxJumpingPointVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IGravityHook => IGravityHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IHookSpaceStationEnergyCore => IHookSpaceStationEnergyCoreVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IKiteHook => IKiteHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IMechTransformHook => IMechTransformHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IMotorEjectHook => IMotorEjectHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IMotorPullInteract => IMotorPullInteractVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IMovementPointHook => IMovementPointHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IPilotThrow => IPilotThrowVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IRagDollClimbingPoint => IRagDollClimbingPointVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IRagDollJumpingPoint => IRagDollJumpingPointVerify.Verify(verifier, tablePos), 
			THookInteractConfig.ISlashHook => ISlashHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.ISuiGuangHook => ISuiGuangHookVerify.Verify(verifier, tablePos), 
			THookInteractConfig.ISunSpiritLauncher => ISunSpiritLauncherVerify.Verify(verifier, tablePos), 
			THookInteractConfig.IWaterBoxBigWeaponHook => IWaterBoxBigWeaponHookVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
