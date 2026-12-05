using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActiveAntiGravitySafePointVerify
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
