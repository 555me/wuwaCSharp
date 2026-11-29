public interface IAudioInfo
{
	bool Start { get; set; }

	object GetCompare();

	string? GetName();

	string? GetAudioEvent();

	bool IsValid();

	bool IsAudioEventValid();
}
