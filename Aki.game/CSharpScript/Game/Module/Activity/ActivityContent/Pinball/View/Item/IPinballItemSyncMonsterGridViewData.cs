using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public interface IPinballItemSyncMonsterGridViewData
{
	IPinballItemDataMonster ItemData { get; set; }

	bool IsSelected { get; set; }

	Action<IPinballItemToggleCallback> OnStateChangeDelegate { get; set; }
}
