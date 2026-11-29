using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class ITriggerShape_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITriggerShape_Union)typeId switch
		{
			ITriggerShape_Union.ITriggerShape => ITriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IBoxTriggerShape => IBoxTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.ISphereTriggerShape => ISphereTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IHollowSphereTriggerShape => IHollowSphereTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.ICylinderTriggerShape => ICylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IHollowCylinderTriggerShape => IHollowCylinderTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IConeTriggerShape => IConeTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IVolumeTriggerShape => IVolumeTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IActorRefVolume => IActorRefVolumeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.IActorCollisionTriggerShape => IActorCollisionTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.ICombinationTriggerShape => ICombinationTriggerShapeVerify.Verify(verifier, tablePos), 
			ITriggerShape_Union.ISpotlightTriggerShape => ISpotlightTriggerShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
