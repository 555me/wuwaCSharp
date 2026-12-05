using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TConditionDebugDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TConditionDebugData)typeId switch
		{
			TConditionDebugData.IBaseAccessQuestDebugData => IBaseAccessQuestDebugDataVerify.Verify(verifier, tablePos), 
			TConditionDebugData.ICondition2DebugData => ICondition2DebugDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
