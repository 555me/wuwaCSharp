using System;

public class EffectAudioInfo : IEffectAudioInfo
{
	public int ActorUid { get; set; }

	public object? EffectActor { get; set; }

	public bool? IsTransform { get; set; }

	public Action? Callback { get; set; }
}
