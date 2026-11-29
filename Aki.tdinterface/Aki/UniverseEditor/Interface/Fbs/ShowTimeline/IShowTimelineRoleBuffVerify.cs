using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public static class IShowTimelineRoleBuffVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos) && verifier.VerifyField(tablePos, (short)4, 4uL, 4uL, false) && verifier.VerifyVectorOfData(tablePos, (short)6, 8uL, false))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
