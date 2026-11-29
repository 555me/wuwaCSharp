using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class THighlightExploreSkillIconVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THighlightExploreSkillIcon)typeId switch
		{
			THighlightExploreSkillIcon.IHideHighlightExploreSkillIcon => IHideHighlightExploreSkillIconVerify.Verify(verifier, tablePos), 
			THighlightExploreSkillIcon.IShowHighlightExploreSkillIcon => IShowHighlightExploreSkillIconVerify.Verify(verifier, tablePos), 
			THighlightExploreSkillIcon.IToggleAndHighlightItem => IToggleAndHighlightItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
