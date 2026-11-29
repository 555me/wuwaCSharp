using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTeleCtrlTriggerConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTeleCtrlTriggerConfig)typeId switch
		{
			TTeleCtrlTriggerConfig.IMechascoutExplosiveBarrelTriggerConfig => IMechascoutExplosiveBarrelTriggerConfigVerify.Verify(verifier, tablePos), 
			TTeleCtrlTriggerConfig.IMechascoutJavelinTriggerConfig => IMechascoutJavelinTriggerConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
