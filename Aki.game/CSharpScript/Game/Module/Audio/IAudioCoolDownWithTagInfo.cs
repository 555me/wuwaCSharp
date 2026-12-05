using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

public interface IAudioCoolDownWithTagInfo : IAudioCoolDownInfo
{
	TArray<SGameplayTagProbabilityCooldownInfo>? TagProbability { get; set; }
}
