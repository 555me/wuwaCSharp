using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class TAreaConflictCheckTriggerShapeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAreaConflictCheckTriggerShape)typeId switch
		{
			TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape => IBoxTriggerShapeVerify.Verify(verifier, tablePos), 
			TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape => ICylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape => ISphereTriggerShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
