using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientSendTagEventToControlCharacterVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)6, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
