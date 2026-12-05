using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TGiantTriggerConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGiantTriggerCondition)typeId switch
		{
			TGiantTriggerCondition.IGiantTriggerEnterArea => IGiantTriggerEnterAreaVerify.Verify(verifier, tablePos), 
			TGiantTriggerCondition.IGiantTriggerRoleState => IGiantTriggerRoleStateVerify.Verify(verifier, tablePos), 
			TGiantTriggerCondition.IGiantTriggerStableValue => IGiantTriggerStableValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
