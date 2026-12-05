using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeLootViewOpenParam
{
	bool IsInGame { get; set; }

	List<RoverRogueGainEntry>? Loots { get; set; }

	bool? EnableUse { get; set; }

	List<int>? EquippedLootIds { get; set; }

	Action<int, int>? OnConfirmSelect { get; set; }

	int DefaultSelectedLootId { get; set; }
}
