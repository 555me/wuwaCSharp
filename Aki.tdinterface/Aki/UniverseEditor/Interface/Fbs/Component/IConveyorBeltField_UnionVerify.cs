using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IConveyorBeltField_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IConveyorBeltField_Union)typeId switch
		{
			IConveyorBeltField_Union.IConveyorBeltField => IConveyorBeltFieldVerify.Verify(verifier, tablePos), 
			IConveyorBeltField_Union.IDirectionalField => IDirectionalFieldVerify.Verify(verifier, tablePos), 
			IConveyorBeltField_Union.IPointField => IPointFieldVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
