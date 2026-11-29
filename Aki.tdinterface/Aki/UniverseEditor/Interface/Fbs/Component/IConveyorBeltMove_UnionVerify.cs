using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IConveyorBeltMove_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IConveyorBeltMove_Union)typeId switch
		{
			IConveyorBeltMove_Union.IConveyorBeltMove => IConveyorBeltMoveVerify.Verify(verifier, tablePos), 
			IConveyorBeltMove_Union.IFixSpeed => IFixSpeedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
