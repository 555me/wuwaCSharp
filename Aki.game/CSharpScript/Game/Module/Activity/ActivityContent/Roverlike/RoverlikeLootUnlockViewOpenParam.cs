using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootUnlockViewOpenParam : IRoverlikeLootUnlockViewOpenParam
{
	public List<RoverRogueGainEntry> Loots { get; set; } = new List<RoverRogueGainEntry>();

	public Action? OnClosed { get; set; }
}
