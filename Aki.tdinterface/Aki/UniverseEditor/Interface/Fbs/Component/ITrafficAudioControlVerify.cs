using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITrafficAudioControlVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyString(tablePos, (short)6, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false) && verifier.VerifyString(tablePos, (short)12, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
