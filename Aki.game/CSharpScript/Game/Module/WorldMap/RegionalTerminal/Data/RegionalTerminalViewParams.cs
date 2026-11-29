using System;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;

public class RegionalTerminalViewParams : IRegionalTerminalViewParams
{
	public bool ShowLockPanel { get; set; }

	public bool ShowButton { get; set; }

	public Action? LockClickFunc { get; set; }

	public string? LockTxtId { get; set; }

	public string? ButtonTxtId { get; set; }
}
