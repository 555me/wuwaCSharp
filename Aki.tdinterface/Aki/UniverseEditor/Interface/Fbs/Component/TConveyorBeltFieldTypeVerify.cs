using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TConveyorBeltFieldTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TConveyorBeltFieldType)typeId switch
		{
			TConveyorBeltFieldType.IDirectionalField => IDirectionalFieldVerify.Verify(verifier, tablePos), 
			TConveyorBeltFieldType.IPointField => IPointFieldVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
