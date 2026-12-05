using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnableSectionalUiVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)20, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)30, 1uL, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)32, 1uL, false) && verifier.VerifyField(tablePos, (short)34, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)36, 2uL, 2uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
