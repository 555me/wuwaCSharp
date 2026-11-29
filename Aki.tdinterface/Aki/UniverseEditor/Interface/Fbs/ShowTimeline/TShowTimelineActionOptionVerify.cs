using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public static class TShowTimelineActionOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TShowTimelineActionOption)typeId switch
		{
			TShowTimelineActionOption.IShowTimelineCastSkill => IShowTimelineCastSkillVerify.Verify(verifier, tablePos), 
			TShowTimelineActionOption.IShowTimelineJump => IShowTimelineJumpVerify.Verify(verifier, tablePos), 
			TShowTimelineActionOption.IShowTimelineSwitchRole => IShowTimelineSwitchRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
