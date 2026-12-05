using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IEditorSaveConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)18, false) && verifier.VerifyField(tablePos, (short)20, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)22, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)30, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)32, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)34, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)38, false) && verifier.VerifyField(tablePos, (short)40, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)42, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)44, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)46, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)48, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)50, false) && verifier.VerifyField(tablePos, (short)52, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)54, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)56, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)58, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)60, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
