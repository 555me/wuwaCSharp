using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITeleCtrlTriggerConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeleCtrlTriggerConfig_Union)typeId switch
		{
			ITeleCtrlTriggerConfig_Union.ITeleCtrlTriggerConfig => ITeleCtrlTriggerConfigVerify.Verify(verifier, tablePos), 
			ITeleCtrlTriggerConfig_Union.IMechascoutJavelinTriggerConfig => IMechascoutJavelinTriggerConfigVerify.Verify(verifier, tablePos), 
			ITeleCtrlTriggerConfig_Union.IMechascoutExplosiveBarrelTriggerConfig => IMechascoutExplosiveBarrelTriggerConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
