using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSceneUiSubtitleStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneUiSubtitleStyle)typeId switch
		{
			TSceneUiSubtitleStyle.ISceneUiSubtitleAppear => ISceneUiSubtitleAppearVerify.Verify(verifier, tablePos), 
			TSceneUiSubtitleStyle.ISceneUiSubtitleScatter => ISceneUiSubtitleScatterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
