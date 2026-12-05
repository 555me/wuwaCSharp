using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISunSpiritPlayerBattleConfigVerify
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
