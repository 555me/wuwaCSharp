using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IHideWorldEntityAndLevelPlayGroupVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 1uL, 1uL, false) && verifier.VerifyVectorOfData(tablePos, (short)6, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)8, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)10, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)12, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)14, 4uL, false) && verifier.VerifyField(tablePos, (short)16, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
