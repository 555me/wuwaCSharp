using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public static class IHideRangeInfoVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyVectorOfData(tablePos, (short)6, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)8, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)10, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)12, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
