using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class ITwoDimensionBgConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 4uL, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
