using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSceneUiSubtitlePositionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneUiSubtitlePosition)typeId switch
		{
			TSceneUiSubtitlePosition.ISceneUiSubtitlePosition => ISceneUiSubtitlePositionVerify.Verify(verifier, tablePos), 
			TSceneUiSubtitlePosition.ISceneUiSubtitlePositionEntity => ISceneUiSubtitlePositionEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
