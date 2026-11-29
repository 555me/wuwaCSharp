using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FunctionalTest;

public static class ITestCaseVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyString(tablePos, (short)6, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false) && verifier.VerifyVectorOfStrings(tablePos, (short)12, false) && verifier.VerifyString(tablePos, (short)14, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
