using System;
using UnrealEngine;

public class IPlayMontageParam : IActionParamMap
{
	public string? MontagePath { get; set; }

	public UAnimMontage? MontageAsset { get; set; }

	public bool? IsLoop { get; set; }

	public Action<int, EPerformGroup>? OnStartCallback { get; set; }

	public Action<UAnimMontage?, bool>? OnEndCallback { get; set; }

	public Action<UAnimMontage?>? OnPlayCallback { get; set; }

	public Nullable InSectionToStartMontageAt { get; set; }

	public float? Duration { get; set; }

	public bool? KeepOtherMontage { get; set; }

	public IAnimStateParam? AnimStateParam { get; set; }

	public bool? DisableBlinkCurve { get; set; }

	public Action<UAnimMontage?, bool>? OnBlendOutCallback { get; set; }

	public bool? EndActionOnBlendOut { get; set; }

	public IMontageLoopControl? LoopControl { get; set; }
}
