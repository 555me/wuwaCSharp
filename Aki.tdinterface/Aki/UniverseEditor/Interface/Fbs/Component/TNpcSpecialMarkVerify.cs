using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNpcSpecialMarkVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcSpecialMark)typeId switch
		{
			TNpcSpecialMark.INpcSpecialMarkIgnoreCameraHideNpc => INpcSpecialMarkIgnoreCameraHideNpcVerify.Verify(verifier, tablePos), 
			TNpcSpecialMark.INpcSpecialMarkTrafficLight => INpcSpecialMarkTrafficLightVerify.Verify(verifier, tablePos), 
			TNpcSpecialMark.INpcSpecialMarkTriggerBlueprintFootprintEvent => INpcSpecialMarkTriggerBlueprintFootprintEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
