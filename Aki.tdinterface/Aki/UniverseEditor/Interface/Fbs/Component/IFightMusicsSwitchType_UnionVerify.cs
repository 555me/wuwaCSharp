using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFightMusicsSwitchType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFightMusicsSwitchType_Union)typeId switch
		{
			IFightMusicsSwitchType_Union.IFightMusicsSwitchType => IFightMusicsSwitchTypeVerify.Verify(verifier, tablePos), 
			IFightMusicsSwitchType_Union.IFightMusicsSwitchByTagList => IFightMusicsSwitchByTagListVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
