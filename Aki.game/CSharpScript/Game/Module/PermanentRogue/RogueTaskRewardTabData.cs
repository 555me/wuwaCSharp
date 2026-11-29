using System;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueTaskRewardTabData
{
	public string? NameTextId;

	public int Index = -1;

	public Action<int>? ClickedCallback;

	public Func<int, bool>? RefreshRedDot;
}
