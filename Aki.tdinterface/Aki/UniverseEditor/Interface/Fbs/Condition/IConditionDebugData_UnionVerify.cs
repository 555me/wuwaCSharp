using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IConditionDebugData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IConditionDebugData_Union)typeId switch
		{
			IConditionDebugData_Union.IConditionDebugData => IConditionDebugDataVerify.Verify(verifier, tablePos), 
			IConditionDebugData_Union.IBaseAccessQuestDebugData => IBaseAccessQuestDebugDataVerify.Verify(verifier, tablePos), 
			IConditionDebugData_Union.ICondition2DebugData => ICondition2DebugDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
