using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPreviewPersonalizedSubView : TotalTopUpPreviewSubViewBase
{
	[StaticVariableRuleIgnore]
	private static readonly int[] BUTTON_NODES = new int[3] { 0, 1, 2 };

	private List<int> ItemIdList = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent))
		};
	}

	public override void ShowPreview(ITotalTopUpPreviewViewParam param)
	{
		ItemIdList = new List<int>(param?.RewardData?.ItemIdList ?? new List<int>());
		for (int i = 0; i < BUTTON_NODES.Length; i++)
		{
			int name = BUTTON_NODES[i];
			bool flag = i < ItemIdList.Count;
			SetButtonUiActive(name, flag);
			if (!flag)
			{
				continue;
			}
			UUIButtonComponent button = GetButton(name);
			if (button != null)
			{
				int capturedI = i;
				button.OnClickCallBack.Bind((Action)(() =>
				{
					OnClick(capturedI);
				}));
			}
		}
	}

	private void OnClick(int index)
	{
		int num = ItemIdList[index];
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfig = InventoryConfig.Instance?.GetItemConfigData(num);
		if (itemConfig == null)
		{
			TotalTopUpUtil.Error("未找到个性化饰品道具配置", ("ItemId", (object)num));
			return;
		}
		foreach (var (func, action) in TotalTopUpDefine.itemTipsFunctionList)
		{
			if (func(num, itemConfig))
			{
				action(num, itemConfig);
				return;
			}
		}
		ItemController.Instance.OpenItemTipsByItemId(num, canSkip: false);
	}
}
