using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAddBuffToTriggeredEntityVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyVectorOfData(tablePos, (short)4, 8uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
