using System;

namespace CSharpScript.Game.Module.Item;

internal class ItemSelectRewardItemData
{
	public int Index;

	public int ItemId;

	public bool SelectState;

	public ResonantChainOptionLimitInfo? LimitInfo;

	public Action<int> OnClickToggleCallBack = (int _) =>
	{
	};
}
