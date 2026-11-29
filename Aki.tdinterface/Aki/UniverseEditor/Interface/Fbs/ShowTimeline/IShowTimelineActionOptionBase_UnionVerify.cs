using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public static class IShowTimelineActionOptionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IShowTimelineActionOptionBase_Union)typeId switch
		{
			IShowTimelineActionOptionBase_Union.IShowTimelineActionOptionBase => IShowTimelineActionOptionBaseVerify.Verify(verifier, tablePos), 
			IShowTimelineActionOptionBase_Union.IShowTimelineCastSkill => IShowTimelineCastSkillVerify.Verify(verifier, tablePos), 
			IShowTimelineActionOptionBase_Union.IShowTimelineJump => IShowTimelineJumpVerify.Verify(verifier, tablePos), 
			IShowTimelineActionOptionBase_Union.IShowTimelineSwitchRole => IShowTimelineSwitchRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
