using System;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;

public interface IRegionalTerminalViewParams
{
	bool ShowLockPanel { get; set; }

	bool ShowButton { get; set; }

	Action? LockClickFunc { get; set; }

	string? LockTxtId { get; set; }

	string? ButtonTxtId { get; set; }
}
