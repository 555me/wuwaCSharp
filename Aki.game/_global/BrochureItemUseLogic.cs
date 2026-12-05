using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Ui;

public class BrochureItemUseLogic : ItemUseLogicBase
{
	private const int ITEM_ID_INDEX = 0;

	private const int ACTIVITY_ID_INDEX = 1;

	public override bool IsMatch(int itemId)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("SpringManorBrochureItemId");
		if (intArrayConfig == null || intArrayConfig.Count <= 0)
		{
			return false;
		}
		return itemId == intArrayConfig[0];
	}

	public override void OnUse(int itemId, int num)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("SpringManorBrochureItemId");
		if (intArrayConfig != null && intArrayConfig.Count > 1)
		{
			SpringManorBrochureViewOpenParam param = new SpringManorBrochureViewOpenParam
			{
				IsHideReward = true,
				ActivityId = intArrayConfig[1]
			};
			UiManager.Instance.OpenView(EUiViewName.SpringManorBrochureView, param);
		}
	}
}
