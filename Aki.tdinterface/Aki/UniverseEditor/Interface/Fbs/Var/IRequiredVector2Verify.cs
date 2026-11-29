using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IRequiredVector2Verify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)6, 4uL, 4uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
