using System;
using CSharpScript.Game.Capability;

public class ScheduledEntry : IScheduledEntry
{
	public required Capability Cap { get; set; }

	public Nullable EffectiveGroup { get; set; }

	public required int EffectiveOrder { get; set; }
}
