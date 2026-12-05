using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IWeaponLevelType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWeaponLevelType_Union)typeId switch
		{
			IWeaponLevelType_Union.IWeaponLevelType => IWeaponLevelTypeVerify.Verify(verifier, tablePos), 
			IWeaponLevelType_Union.ISpecifyRoleWeaponLevel => ISpecifyRoleWeaponLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
