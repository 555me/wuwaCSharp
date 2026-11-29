using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IShowTalkOutlineVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)6, false) && verifier.VerifyString(tablePos, (short)8, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
