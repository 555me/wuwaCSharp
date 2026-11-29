using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TCombinationTriggerShapeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCombinationTriggerShape)typeId switch
		{
			TCombinationTriggerShape.IBoxTriggerShape => IBoxTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.ISphereTriggerShape => ISphereTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.IHollowSphereTriggerShape => IHollowSphereTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.ICylinderTriggerShape => ICylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.IHollowCylinderTriggerShape => IHollowCylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.IConeTriggerShape => IConeTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.IVolumeTriggerShape => IVolumeTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.IActorRefVolume => IActorRefVolumeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.IActorCollisionTriggerShape => IActorCollisionTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.ICombinationTriggerShape => ICombinationTriggerShapeVerify.Verify(verifier, tablePos), 
			TCombinationTriggerShape.ISpotlightTriggerShape => ISpotlightTriggerShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
