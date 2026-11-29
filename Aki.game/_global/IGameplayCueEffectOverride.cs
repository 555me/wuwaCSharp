using System;

public interface IGameplayCueEffectOverride
{
	string? SocketName { get; set; }

	Nullable RelativePosition { get; set; }

	Nullable RelativeRotation { get; set; }

	Nullable Scale { get; set; }
}
