using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public static class IGameCurrBreakNodeInfo_RefVarsVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyString(tablePos, (short)6, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
