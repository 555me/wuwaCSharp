using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRenderStateRadiusConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
