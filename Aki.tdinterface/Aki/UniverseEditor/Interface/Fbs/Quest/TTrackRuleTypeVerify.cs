using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTrackRuleTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrackRuleType)typeId switch
		{
			TTrackRuleType.ITrackRuleFindFirstNotMatchState => ITrackRuleFindFirstNotMatchStateVerify.Verify(verifier, tablePos), 
			TTrackRuleType.ITrackRuleFindLastMatchState => ITrackRuleFindLastMatchStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
