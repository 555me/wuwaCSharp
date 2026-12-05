using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IChangeAnimalEmotionBubbleVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)6, 4uL, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyString(tablePos, (short)10, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
