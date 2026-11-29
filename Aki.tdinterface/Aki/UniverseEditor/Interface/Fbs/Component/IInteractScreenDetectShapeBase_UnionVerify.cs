using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInteractScreenDetectShapeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractScreenDetectShapeBase_Union)typeId switch
		{
			IInteractScreenDetectShapeBase_Union.IInteractScreenDetectShapeBase => IInteractScreenDetectShapeBaseVerify.Verify(verifier, tablePos), 
			IInteractScreenDetectShapeBase_Union.IInteractScreenDetectShapeCircle => IInteractScreenDetectShapeCircleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
