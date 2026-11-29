using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class IEntityDescriptionVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
