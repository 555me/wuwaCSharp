using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public static class ISyncBlockRefVerify
{
	public static bool Verify(Verifier verifier, uint tablePos)
	{
		if (verifier.VerifyTableStart(tablePos))
		{
			return verifier.VerifyTableEnd(tablePos);
		}
		return false;
	}
}
