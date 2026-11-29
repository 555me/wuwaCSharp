using System;
using CSharpScript.Game.Ui;

public class VisionRefineItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (Array.IndexOf(commonItemData.GetConfig().ShowTypes, 54) < 0)
		{
			return false;
		}
		return true;
	}

	public override void OnUse(int itemId, int num)
	{
		VisionRefineTabViewParam param = new VisionRefineTabViewParam
		{
			ViewState = ERefineViewState.Choose,
			RefineType = EVisionRefineRefineType.Main
		};
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRefineTabView, param);
	}
}
