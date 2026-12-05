using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneUiSubtitleStyleBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneUiSubtitleStyleBase_Union)typeId switch
		{
			ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleStyleBase => ISceneUiSubtitleStyleBaseVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleScatter => ISceneUiSubtitleScatterVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitleStyleBase_Union.ISceneUiSubtitleAppear => ISceneUiSubtitleAppearVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
