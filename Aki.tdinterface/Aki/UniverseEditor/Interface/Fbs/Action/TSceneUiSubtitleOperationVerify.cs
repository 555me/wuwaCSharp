using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSceneUiSubtitleOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneUiSubtitleOperation)typeId switch
		{
			TSceneUiSubtitleOperation.IRemoveSceneUiSubtitle => IRemoveSceneUiSubtitleVerify.Verify(verifier, tablePos), 
			TSceneUiSubtitleOperation.ISpawnSceneUiSubtitle => ISpawnSceneUiSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
