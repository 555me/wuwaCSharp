using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IUiStyleBaseOfLevelD_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUiStyleBaseOfLevelD_Union)typeId switch
		{
			IUiStyleBaseOfLevelD_Union.IUiStyleBaseOfLevelD => IUiStyleBaseOfLevelDVerify.Verify(verifier, tablePos), 
			IUiStyleBaseOfLevelD_Union.IUiStyleGiantSubtitleOfLevelD => IUiStyleGiantSubtitleOfLevelDVerify.Verify(verifier, tablePos), 
			IUiStyleBaseOfLevelD_Union.IUiStylePlayPianoOfLevelD => IUiStylePlayPianoOfLevelDVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
