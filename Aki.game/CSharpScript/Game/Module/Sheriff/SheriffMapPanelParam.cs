using System;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffMapPanelParam : ISheriffMapPanelParam
{
	public ESheriffMainTabType? TabType { get; set; }

	public int? TargetMarkId { get; set; }

	public bool? IsError { get; set; }

	public Action? OnPanelOpened { get; set; }
}
