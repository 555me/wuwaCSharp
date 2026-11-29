using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IMonsterMergedHpBarSettingsVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyVectorOfData(tablePos, (short)4, 8uL, false) && verifier.VerifyField(tablePos, (short)6, 1uL, 1uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
