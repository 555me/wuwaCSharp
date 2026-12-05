using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IUnlockCookSystemType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUnlockCookSystemType_Union)typeId switch
		{
			IUnlockCookSystemType_Union.IUnlockCookSystemType => IUnlockCookSystemTypeVerify.Verify(verifier, tablePos), 
			IUnlockCookSystemType_Union.IUnlockCookSystemCookBook => IUnlockCookSystemCookBookVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
