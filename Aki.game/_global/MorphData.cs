using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using UnrealEngine;

public class MorphData : IMorphData
{
	public int ModelId { get; set; }

	public USkeletalMesh? SkeletalMesh { get; set; }

	public UClass? AnimClass { get; set; }

	public TSoftObjectPtr<UDataTable>? DtBaseMovementSetting { get; set; }

	public TSoftObjectPtr<UDataTable>? DtCameraConfig { get; set; }

	public FSoftClassPath? InputComponentClass { get; set; }

	public FSoftClassPath? ExtraInputComponentClass { get; set; }

	public UDataTable? BaseMovementSetting { get; set; }

	public UDataTable? CameraConfig { get; set; }

	public BP_InputBase_C? InputComponent { get; set; }

	public BP_InputBase_C? ExtraInputComponent { get; set; }

	public Dictionary<string, Dictionary<string, float>>? ComponentFloatParams { get; set; }

	public Dictionary<string, Dictionary<string, Vector>>? ComponentVectorParams { get; set; }

	public Dictionary<string, Dictionary<string, string>>? ComponentStringParams { get; set; }

	public Vector? CenterActorLocationOffset { get; set; }
}
