using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IDarkTideDropItemBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDarkTideDropItemBase_Union)typeId switch
		{
			IDarkTideDropItemBase_Union.IDarkTideDropItemBase => IDarkTideDropItemBaseVerify.Verify(verifier, tablePos), 
			IDarkTideDropItemBase_Union.IDarkTideDropItemItem => IDarkTideDropItemItemVerify.Verify(verifier, tablePos), 
			IDarkTideDropItemBase_Union.IDarkTideDropItemPhantom => IDarkTideDropItemPhantomVerify.Verify(verifier, tablePos), 
			IDarkTideDropItemBase_Union.IDarkTideDropItemWeapon => IDarkTideDropItemWeaponVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
