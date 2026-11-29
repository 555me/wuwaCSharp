using System;

public interface INpcSitOnChairParams
{
	int ChairEntityId { get; set; }

	string? MontagePath { get; set; }

	Func<bool> InterruptCondition { get; set; }

	Action? Finish { get; set; }

	Action? Abort { get; set; }

	int[]? TeleportEffect { get; set; }
}
