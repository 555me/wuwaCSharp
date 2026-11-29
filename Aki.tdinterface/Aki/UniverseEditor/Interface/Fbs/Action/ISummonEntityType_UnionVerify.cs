using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISummonEntityType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISummonEntityType_Union)typeId switch
		{
			ISummonEntityType_Union.ISummonEntityType => ISummonEntityTypeVerify.Verify(verifier, tablePos), 
			ISummonEntityType_Union.ISummonVehicle => ISummonVehicleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
