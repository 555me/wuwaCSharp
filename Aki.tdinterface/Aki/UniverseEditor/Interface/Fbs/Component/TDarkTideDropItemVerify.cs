using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TDarkTideDropItemVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDarkTideDropItem)typeId switch
		{
			TDarkTideDropItem.IDarkTideDropItemItem => IDarkTideDropItemItemVerify.Verify(verifier, tablePos), 
			TDarkTideDropItem.IDarkTideDropItemPhantom => IDarkTideDropItemPhantomVerify.Verify(verifier, tablePos), 
			TDarkTideDropItem.IDarkTideDropItemWeapon => IDarkTideDropItemWeaponVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
