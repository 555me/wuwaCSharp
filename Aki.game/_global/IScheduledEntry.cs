using System;
using CSharpScript.Game.Capability;

public interface IScheduledEntry
{
	Capability Cap { get; set; }

	Nullable EffectiveGroup { get; set; }

	int EffectiveOrder { get; set; }
}
