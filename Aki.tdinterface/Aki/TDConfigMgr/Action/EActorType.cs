using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EActorType
{
	MeshActor,
	SoundActor,
	EffectActor,
	TriggerVolume,
	WorldPartitionTriggerVolumeWrapper,
	LightsGroup,
	PPVolume,
	CullDistanceVolume,
	Skybox,
	FloatingActor,
	GpuNpc,
	ToonDepth,
	DecalActor,
	NvClothPlacement,
	PhysicalActor,
	SmartLightActor,
	MediaPlayer,
	KuroAttachGroupActor,
	LoopTeleportVolume
}
