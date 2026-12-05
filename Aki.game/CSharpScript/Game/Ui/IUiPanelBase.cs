using UnrealEngine;

namespace CSharpScript.Game.Ui;

public interface IUiPanelBase
{
	bool SkipDestroyActor { get; set; }

	void SetUiActive(bool visibility);

	UUIItem? GetRootItem();
}
