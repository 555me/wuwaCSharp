using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITrackRuleTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrackRuleTypeBase_Union)typeId switch
		{
			ITrackRuleTypeBase_Union.ITrackRuleTypeBase => ITrackRuleTypeBaseVerify.Verify(verifier, tablePos), 
			ITrackRuleTypeBase_Union.ITrackRuleFindLastMatchState => ITrackRuleFindLastMatchStateVerify.Verify(verifier, tablePos), 
			ITrackRuleTypeBase_Union.ITrackRuleFindFirstNotMatchState => ITrackRuleFindFirstNotMatchStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
