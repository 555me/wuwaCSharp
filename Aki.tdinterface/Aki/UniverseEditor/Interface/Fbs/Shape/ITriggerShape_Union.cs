namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public enum ITriggerShape_Union : byte
{
	NONE,
	ITriggerShape,
	IBoxTriggerShape,
	ISphereTriggerShape,
	IHollowSphereTriggerShape,
	ICylinderTriggerShape,
	IHollowCylinderTriggerShape,
	IConeTriggerShape,
	IVolumeTriggerShape,
	IActorRefVolume,
	IActorCollisionTriggerShape,
	ICombinationTriggerShape,
	ISpotlightTriggerShape
}
