using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneUiSubtitlePositionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneUiSubtitlePositionBase_Union)typeId switch
		{
			ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePositionBase => ISceneUiSubtitlePositionBaseVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePosition => ISceneUiSubtitlePositionVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePositionEntity => ISceneUiSubtitlePositionEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
