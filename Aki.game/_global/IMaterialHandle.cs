using UnrealEngine;

public interface IMaterialHandle
{
	string? EffectId { get; set; }

	string? EffectPath { get; set; }

	int HandleId { get; set; }

	int RenderingId { get; set; }

	UObject? MaterialAssetData { get; set; }

	bool? WithAnimObject { get; set; }

	USkeletalMeshComponent? AnimMeshComp { get; set; }

	bool? IsGroup { get; set; }
}
