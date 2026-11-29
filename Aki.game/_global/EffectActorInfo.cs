using System.Collections.Generic;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public class EffectActorInfo : IEffectActorInfo
{
	public int ActorUid { get; set; }

	public AActor Actor { get; set; }

	public UAkComponent AkComponent { get; set; }

	public TArray<FVector> Locations { get; set; }

	public HashSet<int> EffectUidList { get; set; }

	public int AudioHandle { get; set; }

	public IAudioInfo EffectModel { get; set; }

	public ERoleAudioPriorityType? Priority { get; set; }
}
