using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeLootUnlockViewOpenParam
{
	List<RoverRogueGainEntry> Loots { get; set; }

	Action? OnClosed { get; set; }
}
