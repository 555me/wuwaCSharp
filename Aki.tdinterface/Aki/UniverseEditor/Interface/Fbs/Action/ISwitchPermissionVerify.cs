using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISwitchPermissionVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
