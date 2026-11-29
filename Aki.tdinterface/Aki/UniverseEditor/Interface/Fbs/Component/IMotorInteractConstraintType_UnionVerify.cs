using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMotorInteractConstraintType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMotorInteractConstraintType_Union)typeId switch
		{
			IMotorInteractConstraintType_Union.IMotorInteractConstraintType => IMotorInteractConstraintTypeVerify.Verify(verifier, tablePos), 
			IMotorInteractConstraintType_Union.IFaceToTargetMotorInteractConstraint => IFaceToTargetMotorInteractConstraintVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
