using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IToggleHighlightExploreUi_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IToggleHighlightExploreUi_Union)typeId switch
		{
			IToggleHighlightExploreUi_Union.IToggleHighlightExploreUi => IToggleHighlightExploreUiVerify.Verify(verifier, tablePos), 
			IToggleHighlightExploreUi_Union.IShowHighlightExploreSkillIcon => IShowHighlightExploreSkillIconVerify.Verify(verifier, tablePos), 
			IToggleHighlightExploreUi_Union.IHideHighlightExploreSkillIcon => IHideHighlightExploreSkillIconVerify.Verify(verifier, tablePos), 
			IToggleHighlightExploreUi_Union.IToggleAndHighlightItem => IToggleAndHighlightItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
