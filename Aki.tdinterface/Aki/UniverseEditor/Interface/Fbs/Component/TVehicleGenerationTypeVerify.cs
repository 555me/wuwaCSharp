using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TVehicleGenerationTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVehicleGenerationType)typeId switch
		{
			TVehicleGenerationType.IVehicleGenerateByVehicleEntityTemplate => IVehicleGenerateByVehicleEntityTemplateVerify.Verify(verifier, tablePos), 
			TVehicleGenerationType.IVehicleGenerateByVehicleTeamTemplate => IVehicleGenerateByVehicleTeamTemplateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
