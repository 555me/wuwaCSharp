using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTriggerModeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTriggerMode)typeId switch
		{
			TTriggerMode.ISkyboxDistanceTrigger => ISkyboxDistanceTriggerVerify.Verify(verifier, tablePos), 
			TTriggerMode.ISkyboxGlobalTrigger => ISkyboxGlobalTriggerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
