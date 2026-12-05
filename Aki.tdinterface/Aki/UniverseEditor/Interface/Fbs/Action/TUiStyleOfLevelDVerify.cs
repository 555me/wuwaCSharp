using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TUiStyleOfLevelDVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUiStyleOfLevelD)typeId switch
		{
			TUiStyleOfLevelD.IUiStyleGiantSubtitleOfLevelD => IUiStyleGiantSubtitleOfLevelDVerify.Verify(verifier, tablePos), 
			TUiStyleOfLevelD.IUiStylePlayPianoOfLevelD => IUiStylePlayPianoOfLevelDVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
