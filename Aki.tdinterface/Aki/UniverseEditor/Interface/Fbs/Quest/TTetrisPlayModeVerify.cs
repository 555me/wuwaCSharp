using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTetrisPlayModeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTetrisPlayMode)typeId switch
		{
			TTetrisPlayMode.ITetrisPlayModeEndless => ITetrisPlayModeEndlessVerify.Verify(verifier, tablePos), 
			TTetrisPlayMode.ITetrisPlayModeMainLine => ITetrisPlayModeMainLineVerify.Verify(verifier, tablePos), 
			TTetrisPlayMode.ITetrisPlayModeNormal => ITetrisPlayModeNormalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
