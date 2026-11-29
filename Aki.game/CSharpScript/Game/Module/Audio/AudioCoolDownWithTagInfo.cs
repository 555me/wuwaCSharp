using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

public class AudioCoolDownWithTagInfo : AudioCoolDownInfo, IAudioCoolDownWithTagInfo, IAudioCoolDownInfo
{
	public TArray<SGameplayTagProbabilityCooldownInfo>? TagProbability { get; set; }
}
