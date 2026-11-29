using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDestroySummonedEntitiesType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDestroySummonedEntitiesType_Union)typeId switch
		{
			IDestroySummonedEntitiesType_Union.IDestroySummonedEntitiesType => IDestroySummonedEntitiesTypeVerify.Verify(verifier, tablePos), 
			IDestroySummonedEntitiesType_Union.IDestroySummonedVehicle => IDestroySummonedVehicleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
