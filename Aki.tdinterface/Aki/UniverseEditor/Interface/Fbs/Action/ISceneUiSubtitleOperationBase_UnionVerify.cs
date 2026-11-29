using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneUiSubtitleOperationBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneUiSubtitleOperationBase_Union)typeId switch
		{
			ISceneUiSubtitleOperationBase_Union.ISceneUiSubtitleOperationBase => ISceneUiSubtitleOperationBaseVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitleOperationBase_Union.ISpawnSceneUiSubtitle => ISpawnSceneUiSubtitleVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitleOperationBase_Union.IRemoveSceneUiSubtitle => IRemoveSceneUiSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
