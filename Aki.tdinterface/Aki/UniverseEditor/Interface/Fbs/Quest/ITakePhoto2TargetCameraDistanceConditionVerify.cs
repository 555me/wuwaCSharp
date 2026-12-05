using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITakePhoto2TargetCameraDistanceConditionVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 4uL, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
