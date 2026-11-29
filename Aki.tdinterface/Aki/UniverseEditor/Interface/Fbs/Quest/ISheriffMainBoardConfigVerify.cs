using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ISheriffMainBoardConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
