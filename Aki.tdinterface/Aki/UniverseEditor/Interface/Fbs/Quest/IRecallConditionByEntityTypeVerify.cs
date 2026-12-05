using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRecallConditionByEntityTypeVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false) && verifier.VerifyVectorOfStrings(tablePos, (short)8, false) && verifier.VerifyVectorOfData(tablePos, (short)10, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
