using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using UnrealEngine;

public interface IMorphData
{
	int ModelId { get; set; }

	USkeletalMesh? SkeletalMesh { get; set; }

	UClass? AnimClass { get; set; }

	TSoftObjectPtr<UDataTable>? DtBaseMovementSetting { get; set; }

	TSoftObjectPtr<UDataTable>? DtCameraConfig { get; set; }

	FSoftClassPath? InputComponentClass { get; set; }

	FSoftClassPath? ExtraInputComponentClass { get; set; }

	UDataTable? BaseMovementSetting { get; set; }

	UDataTable? CameraConfig { get; set; }

	BP_InputBase_C? InputComponent { get; set; }

	BP_InputBase_C? ExtraInputComponent { get; set; }

	Dictionary<string, Dictionary<string, float>>? ComponentFloatParams { get; set; }

	Dictionary<string, Dictionary<string, Vector>>? ComponentVectorParams { get; set; }

	Dictionary<string, Dictionary<string, string>>? ComponentStringParams { get; set; }

	Vector? CenterActorLocationOffset { get; set; }
}
