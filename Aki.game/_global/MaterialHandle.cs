using UnrealEngine;

public class MaterialHandle : IMaterialHandle
{
	public string? EffectId { get; set; }

	public string? EffectPath { get; set; }

	public int HandleId { get; set; }

	public int RenderingId { get; set; }

	public UObject? MaterialAssetData { get; set; }

	public bool? WithAnimObject { get; set; }

	public USkeletalMeshComponent? AnimMeshComp { get; set; }

	public bool? IsGroup { get; set; }
}
