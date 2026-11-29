using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMechaAirPassageMoveVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)10, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)16, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)18, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)20, false) && verifier.VerifyString(tablePos, (short)22, false) && verifier.VerifyField(tablePos, (short)24, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)26, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
