using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public static class IPerformerAiProbabilityVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false) && verifier.VerifyString(tablePos, (short)8, false) && verifier.VerifyVectorOfData(tablePos, (short)10, 1uL, false) && verifier.VerifyField(tablePos, (short)14, 1uL, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)16, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)20, 4uL, false) && verifier.VerifyField(tablePos, (short)22, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
