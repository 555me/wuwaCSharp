using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IGiantTriggerType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGiantTriggerType_Union)typeId switch
		{
			IGiantTriggerType_Union.IGiantTriggerType => IGiantTriggerTypeVerify.Verify(verifier, tablePos), 
			IGiantTriggerType_Union.IGiantTriggerRoleState => IGiantTriggerRoleStateVerify.Verify(verifier, tablePos), 
			IGiantTriggerType_Union.IGiantTriggerStableValue => IGiantTriggerStableValueVerify.Verify(verifier, tablePos), 
			IGiantTriggerType_Union.IGiantTriggerEnterArea => IGiantTriggerEnterAreaVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
