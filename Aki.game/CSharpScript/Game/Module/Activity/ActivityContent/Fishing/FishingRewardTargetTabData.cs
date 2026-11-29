using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRewardTargetTabData
{
	public string? NameTextId;

	public int Index = -1;

	public Action<int>? ClickedCallback;

	public Func<int, bool>? RefreshRedDot;
}
