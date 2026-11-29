using System;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBuffItemData : MultiTemplateGridDataBase<BossPilingBuffCountInfo, BossPilingBuffItem>
{
	public Action<BossPilingBuffCountInfo>? OnToggleClicked;

	public Func<int, bool>? IsSelectedCb;

	public BossPilingBuffItemData(BossPilingBuffCountInfo data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override BossPilingBuffItem CreateProxy()
	{
		return new BossPilingBuffItem
		{
			OnToggleClicked = OnToggleClicked,
			IsSelectedCb = IsSelectedCb
		};
	}
}
