using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootViewOpenParam : IRoverlikeLootViewOpenParam
{
	public bool IsInGame { get; set; }

	public List<RoverRogueGainEntry>? Loots { get; set; }

	public bool? EnableUse { get; set; }

	public List<int>? EquippedLootIds { get; set; }

	public Action<int, int>? OnConfirmSelect { get; set; }

	public int DefaultSelectedLootId { get; set; }
}
