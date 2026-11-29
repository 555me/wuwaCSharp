using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TTriggerShapeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTriggerShape)typeId switch
		{
			TTriggerShape.IActorCollisionTriggerShape => IActorCollisionTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.IActorRefVolume => IActorRefVolumeVerify.Verify(verifier, tablePos), 
			TTriggerShape.IBoxTriggerShape => IBoxTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.ICombinationTriggerShape => ICombinationTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.IConeTriggerShape => IConeTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.ICylinderTriggerShape => ICylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.IHollowCylinderTriggerShape => IHollowCylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.IHollowSphereTriggerShape => IHollowSphereTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.ISphereTriggerShape => ISphereTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.ISpotlightTriggerShape => ISpotlightTriggerShapeVerify.Verify(verifier, tablePos), 
			TTriggerShape.IVolumeTriggerShape => IVolumeTriggerShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
