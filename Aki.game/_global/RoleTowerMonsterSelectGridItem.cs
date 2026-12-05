using System;
using Aki.Config;
using CSharpScript.Game.Module.Item;

public class RoleTowerMonsterSelectGridItem : LoopScrollSmallItemGrid<RoleTowerMonsterInfoData>
{
	private int TipsItemId;

	protected override void OnRefresh(RoleTowerMonsterInfoData data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(data.TokenId);
		int tipsItemId;
		if (!tokenCfg.HasValue)
		{
			tipsItemId = 0;
		}
		else
		{
			RoleTowerToken value = tokenCfg.Value;
			tipsItemId = value.ItemId;
		}
		TipsItemId = tipsItemId;
		Apply(new PropSmallItemGrid
		{
			ItemConfigId = TipsItemId,
			Data = data,
			BottomText = ((data.TokenCount > 0) ? $"{data.TokenCount}" : "")
		});
	}

	protected override void OnExtendToggleClicked()
	{
		if (TipsItemId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(TipsItemId);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	public override object GetKey(RoleTowerMonsterInfoData data, int displayIndex)
	{
		return displayIndex;
	}
}
