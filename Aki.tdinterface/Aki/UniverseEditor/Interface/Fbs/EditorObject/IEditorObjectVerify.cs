using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.EditorObject;

public static class IEditorObjectVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)6, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false) && verifier.VerifyVectorOfStrings(tablePos, (short)10, false) && verifier.VerifyField(tablePos, (short)12, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
