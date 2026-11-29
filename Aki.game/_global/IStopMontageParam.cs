using UnrealEngine;

public class IStopMontageParam : IActionParamMap
{
	public EStopMethod? Method { get; set; }

	public UAnimMontage? Montage { get; set; }

	public int? HandleId { get; set; }

	public float? BlendOutTime { get; set; }

	public float? Delay { get; set; }

	public bool? ImmediatelyCallback { get; set; }
}
