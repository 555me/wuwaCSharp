using CSharpScript.Game.Module.Audio;

public class PendingEffectInfo : IPendingEffectInfo
{
	public IAudioInfo EffectModel { get; set; }

	public ERoleAudioPriorityType? Priority { get; set; }
}
