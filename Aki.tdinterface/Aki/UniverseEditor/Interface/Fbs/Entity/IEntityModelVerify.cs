using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class IEntityModelVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyString(tablePos, (short)6, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false) && verifier.VerifyVectorOfStrings(tablePos, (short)12, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
