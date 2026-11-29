using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IVehicleTypedConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVehicleTypedConfig_Union)typeId switch
		{
			IVehicleTypedConfig_Union.IVehicleTypedConfig => IVehicleTypedConfigVerify.Verify(verifier, tablePos), 
			IVehicleTypedConfig_Union.IVehicleTypedMotorConfig => IVehicleTypedMotorConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
