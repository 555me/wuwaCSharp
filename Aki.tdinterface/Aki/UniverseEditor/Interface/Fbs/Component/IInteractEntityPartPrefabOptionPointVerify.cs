using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInteractEntityPartPrefabOptionPointVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyString(tablePos, (short)6, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
