using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public static class ISilentAreaOccupationDataVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)6, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)8, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
