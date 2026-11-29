using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IVehicleGenerationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVehicleGenerationType_Union)typeId switch
		{
			IVehicleGenerationType_Union.IVehicleGenerationType => IVehicleGenerationTypeVerify.Verify(verifier, tablePos), 
			IVehicleGenerationType_Union.IVehicleGenerateByVehicleEntityTemplate => IVehicleGenerateByVehicleEntityTemplateVerify.Verify(verifier, tablePos), 
			IVehicleGenerationType_Union.IVehicleGenerateByVehicleTeamTemplate => IVehicleGenerateByVehicleTeamTemplateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
