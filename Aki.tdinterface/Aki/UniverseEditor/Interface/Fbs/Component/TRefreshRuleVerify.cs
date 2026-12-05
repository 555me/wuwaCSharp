using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TRefreshRuleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRefreshRule)typeId switch
		{
			TRefreshRule.ICdRefreshRule => ICdRefreshRuleVerify.Verify(verifier, tablePos), 
			TRefreshRule.IFixedDateTimeRefreshRule => IFixedDateTimeRefreshRuleVerify.Verify(verifier, tablePos), 
			TRefreshRule.IRandomNpcRule => IRandomNpcRuleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
