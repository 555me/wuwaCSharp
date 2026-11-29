using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IEditorArgConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyString(tablePos, (short)6, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false) && verifier.VerifyString(tablePos, (short)12, false) && verifier.VerifyString(tablePos, (short)14, false) && verifier.VerifyString(tablePos, (short)16, false) && verifier.VerifyString(tablePos, (short)18, false) && verifier.VerifyString(tablePos, (short)20, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
