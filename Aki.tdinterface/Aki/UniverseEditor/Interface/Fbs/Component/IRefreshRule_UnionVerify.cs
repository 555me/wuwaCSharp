using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRefreshRule_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRefreshRule_Union)typeId switch
		{
			IRefreshRule_Union.IRefreshRule => IRefreshRuleVerify.Verify(verifier, tablePos), 
			IRefreshRule_Union.ICdRefreshRule => ICdRefreshRuleVerify.Verify(verifier, tablePos), 
			IRefreshRule_Union.IFixedDateTimeRefreshRule => IFixedDateTimeRefreshRuleVerify.Verify(verifier, tablePos), 
			IRefreshRule_Union.IRandomNpcRule => IRandomNpcRuleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
