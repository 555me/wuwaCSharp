using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class ILaunchSettingShowInMainEditorVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)8, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)18, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)20, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)24, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)26, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)28, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)30, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)32, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)34, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)36, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)38, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)40, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)42, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)44, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)46, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)48, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)50, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)52, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)54, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)56, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)58, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)60, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)62, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)64, 4uL, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
