using System;

public class NpcSitOnChairParams : INpcSitOnChairParams
{
	public int ChairEntityId { get; set; }

	public string? MontagePath { get; set; }

	public Func<bool> InterruptCondition { get; set; }

	public Action? Finish { get; set; }

	public Action? Abort { get; set; }

	public int[]? TeleportEffect { get; set; }
}
