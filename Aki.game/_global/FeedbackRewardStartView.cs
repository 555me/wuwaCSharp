using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FeedbackRewardStartView : UiViewBase
{
	private enum ECompDefine
	{
		Button,
		PointText,
		RewardLayout
	}

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public FeedbackRewardStartView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		List<int> canFinishRewardId = FeedbackRewardModel.Instance.GetCanFinishRewardId();
		if (canFinishRewardId.Count <= 0)
		{
			return;
		}
		int id = canFinishRewardId[canFinishRewardId.Count - 1];
		Nullable givebackScoreRewardById = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		object[] array = new object[2]
		{
			FeedbackRewardModel.Instance.CurrentPointCount,
			null
		};
		int? num;
		GivebackScoreReward val;
		if (!givebackScoreRewardById.HasValue)
		{
			num = null;
		}
		else
		{
			val = givebackScoreRewardById.GetValueOrDefault();
			num = val.Target;
		}
		array[1] = num;
		instance.SetLocalTextNew(text, "FeedBackReward_StartView_Text", new _003C_003Ez__ReadOnlyArray<object>(array));
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), InitItem);
		List<TItem> list = new List<TItem>();
		foreach (int item2 in canFinishRewardId)
		{
			Nullable givebackScoreRewardById2 = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(item2);
			if (!givebackScoreRewardById2.HasValue)
			{
				continue;
			}
			RewardConfig instance2 = RewardConfig.Instance;
			val = givebackScoreRewardById2.Value;
			Nullable dropPackage = instance2.GetDropPackage(val.DropId);
			if (!dropPackage.HasValue)
			{
				continue;
			}
			DropPackage value = dropPackage.Value;
			using Dictionary<int, int>.Enumerator enumerator2 = value.DropPreview().GetEnumerator();
			if (enumerator2.MoveNext())
			{
				KeyValuePair<int, int> current2 = enumerator2.Current;
				int key = current2.Key;
				int value2 = current2.Value;
				TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value2);
				list.Add(item);
			}
		}
		RewardLayout.RefreshByData(list, () =>
		{
			foreach (CommonItemSmallItemGrid item3 in RewardLayout?.GetLayoutItemList() ?? new List<CommonItemSmallItemGrid>())
			{
				item3.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
				item3.SetAllowClickBack(isAllow: false);
			}
		});
	}

	protected override void OnBeforeShow()
	{
		SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.FeedbackReward);
	}

	private CommonItemSmallItemGrid InitItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickBtn()
	{
		CloseMe();
		UiManager.Instance.OpenView(EUiViewName.FeedbackRewardMainView);
	}
}
