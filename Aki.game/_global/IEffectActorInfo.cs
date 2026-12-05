using System.Collections.Generic;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public interface IEffectActorInfo
{
	int ActorUid { get; set; }

	AActor Actor { get; set; }

	UAkComponent AkComponent { get; set; }

	TArray<FVector> Locations { get; set; }

	HashSet<int> EffectUidList { get; set; }

	int AudioHandle { get; set; }

	IAudioInfo EffectModel { get; set; }

	ERoleAudioPriorityType? Priority { get; set; }
}
