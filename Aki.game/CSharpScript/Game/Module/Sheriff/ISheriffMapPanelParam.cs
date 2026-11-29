using System;

namespace CSharpScript.Game.Module.Sheriff;

public interface ISheriffMapPanelParam
{
	ESheriffMainTabType? TabType { get; set; }

	int? TargetMarkId { get; set; }

	bool? IsError { get; set; }

	Action? OnPanelOpened { get; set; }
}
