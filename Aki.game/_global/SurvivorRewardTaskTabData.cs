using System;

public class SurvivorRewardTaskTabData
{
	public string? NameTextId;

	public int Index = -1;

	public int Type;

	public Action<SurvivorRewardTaskTabData>? ClickedCallback;

	public Func<SurvivorRewardTaskTabData, bool>? RefreshRedDot;
}
