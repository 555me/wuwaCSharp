using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballItemSyncMonsterGridViewData : IPinballItemSyncMonsterGridViewData
{
	public IPinballItemDataMonster ItemData { get; set; }

	public bool IsSelected { get; set; }

	public Action<IPinballItemToggleCallback> OnStateChangeDelegate { get; set; }
}
