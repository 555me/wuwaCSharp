using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcSpecialMarkBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcSpecialMarkBase_Union)typeId switch
		{
			INpcSpecialMarkBase_Union.INpcSpecialMarkBase => INpcSpecialMarkBaseVerify.Verify(verifier, tablePos), 
			INpcSpecialMarkBase_Union.INpcSpecialMarkTrafficLight => INpcSpecialMarkTrafficLightVerify.Verify(verifier, tablePos), 
			INpcSpecialMarkBase_Union.INpcSpecialMarkIgnoreCameraHideNpc => INpcSpecialMarkIgnoreCameraHideNpcVerify.Verify(verifier, tablePos), 
			INpcSpecialMarkBase_Union.INpcSpecialMarkTriggerBlueprintFootprintEvent => INpcSpecialMarkTriggerBlueprintFootprintEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
