using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IFormationRoleInfoType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFormationRoleInfoType_Union)typeId switch
		{
			IFormationRoleInfoType_Union.IFormationRoleInfoType => IFormationRoleInfoTypeVerify.Verify(verifier, tablePos), 
			IFormationRoleInfoType_Union.IRoleLevel => IRoleLevelVerify.Verify(verifier, tablePos), 
			IFormationRoleInfoType_Union.IWeaponLevel => IWeaponLevelVerify.Verify(verifier, tablePos), 
			IFormationRoleInfoType_Union.IHasEquippedVision => IHasEquippedVisionVerify.Verify(verifier, tablePos), 
			IFormationRoleInfoType_Union.IHasUpgradableVision => IHasUpgradableVisionVerify.Verify(verifier, tablePos), 
			IFormationRoleInfoType_Union.IFeatureCollectionLevel => IFeatureCollectionLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
