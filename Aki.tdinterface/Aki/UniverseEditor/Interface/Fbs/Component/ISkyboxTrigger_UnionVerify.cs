using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISkyboxTrigger_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISkyboxTrigger_Union)typeId switch
		{
			ISkyboxTrigger_Union.ISkyboxTrigger => ISkyboxTriggerVerify.Verify(verifier, tablePos), 
			ISkyboxTrigger_Union.ISkyboxDistanceTrigger => ISkyboxDistanceTriggerVerify.Verify(verifier, tablePos), 
			ISkyboxTrigger_Union.ISkyboxGlobalTrigger => ISkyboxGlobalTriggerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
