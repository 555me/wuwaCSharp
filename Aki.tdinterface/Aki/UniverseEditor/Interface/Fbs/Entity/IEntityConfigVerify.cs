using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class IEntityConfigVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyString(tablePos, (short)4, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
