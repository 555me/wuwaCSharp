using System;

public interface IEffectAudioInfo
{
	int ActorUid { get; set; }

	object? EffectActor { get; set; }

	bool? IsTransform { get; set; }

	Action? Callback { get; set; }
}
