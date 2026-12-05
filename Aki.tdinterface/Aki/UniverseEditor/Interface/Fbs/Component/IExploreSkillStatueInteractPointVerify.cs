using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IExploreSkillStatueInteractPointVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
