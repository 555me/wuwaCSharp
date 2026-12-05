using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IRewardConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyVectorOfData(tablePos, (short)4, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)6, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)8, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
