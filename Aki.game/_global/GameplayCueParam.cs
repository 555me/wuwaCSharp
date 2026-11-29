using System;
using Aki.Config;

public struct GameplayCueParam
{
	public IActiveBuff? Buff;

	public Action? BeginCallback;

	public Action? EndCallback;

	public bool? Sync;

	public EntityHandle? Instigator;

	public bool Instant;

	public string? SocketNameOverride;

	public Nullable RelativePositionOverride;

	public Nullable RelativeRotationOverride;

	public Nullable ScaleOverride;

	public GameplayCue CueConfig;

	public EntityHandle EntityHandle;

	public BaseGameplayCueComponent CueComp;
}
