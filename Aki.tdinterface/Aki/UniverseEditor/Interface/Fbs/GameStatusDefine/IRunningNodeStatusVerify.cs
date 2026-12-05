using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public static class IRunningNodeStatusVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)12, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)14, 4uL, 4uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)16, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)20, false) && verifier.VerifyString(tablePos, (short)22, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
