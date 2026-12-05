using System;

public class RewardTabData
{
	public string? NameTextId;

	public int Index = -1;

	public Action<int>? ClickedCallback;

	public Func<int, bool>? RefreshRedDot;
}
