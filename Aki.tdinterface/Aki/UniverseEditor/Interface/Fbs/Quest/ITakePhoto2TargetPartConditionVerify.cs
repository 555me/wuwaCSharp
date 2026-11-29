using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITakePhoto2TargetPartConditionVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyVectorOfStrings(tablePos, (short)4, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
