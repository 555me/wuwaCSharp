using System;

namespace CSharpScript.Game.Module.Item;

public class ItemConvertTipsParam
{
	public TItem? BeforeItemData;

	public TItem? AfterItemData;

	public string ShowText = "";

	public Action OnCancelCallBack = () =>
	{
	};

	public Action OnConfirmCallBack = () =>
	{
	};
}
