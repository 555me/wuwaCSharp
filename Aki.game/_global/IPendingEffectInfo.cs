using CSharpScript.Game.Module.Audio;

public interface IPendingEffectInfo
{
	IAudioInfo EffectModel { get; set; }

	ERoleAudioPriorityType? Priority { get; set; }
}
