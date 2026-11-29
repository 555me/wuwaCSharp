using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IItemInspectFinishEffectVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyVectorOfData(tablePos, (short)4, 1uL, false) && verifier.VerifyField(tablePos, (short)8, 4uL, 4uL, false) && verifier.VerifyField(tablePos, (short)10, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
