using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IExploreSkillCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExploreSkillCondition_Union)typeId switch
		{
			IExploreSkillCondition_Union.IExploreSkillCondition => IExploreSkillConditionVerify.Verify(verifier, tablePos), 
			IExploreSkillCondition_Union.ICheckPlayerAirBubbleEnabled => ICheckPlayerAirBubbleEnabledVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
