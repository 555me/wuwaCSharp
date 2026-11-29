using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TCheckFormationRoleInfoVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckFormationRoleInfo)typeId switch
		{
			TCheckFormationRoleInfo.IFeatureCollectionLevel => IFeatureCollectionLevelVerify.Verify(verifier, tablePos), 
			TCheckFormationRoleInfo.IHasEquippedVision => IHasEquippedVisionVerify.Verify(verifier, tablePos), 
			TCheckFormationRoleInfo.IHasUpgradableVision => IHasUpgradableVisionVerify.Verify(verifier, tablePos), 
			TCheckFormationRoleInfo.IRoleLevel => IRoleLevelVerify.Verify(verifier, tablePos), 
			TCheckFormationRoleInfo.IWeaponLevel => IWeaponLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
