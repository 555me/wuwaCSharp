using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class JumpToItem : GridProxyAbstract<IJumpToItemData>
{
	private class EJumpToItem
	{
		public const int BgItem = 0;

		public const int DoneItem = 1;

		public const int AreaText = 2;

		public const int Button = 3;

		public const int StarNumberText = 4;

		public const int StarItem = 5;

		public const int ArrowItem = 6;
	}

	private int LevelId;

	private bool IsUnlock;

	private bool IsCurrentLevel;

	public Action<int>? OnClickButtonCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	public override void Refresh(IJumpToItemData data, bool isSelected, int gridIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		LevelId = data.LevelId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(data.LevelId);
		IsUnlock = data.IsUnlock;
		GetItem(1).SetUIActive(data.Done);
		IsCurrentLevel = data.LevelId == BabelTowerModel.Instance.CurrentSelectLevel;
		if (IsCurrentLevel)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "BabelTowerCurrentLevel");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), babelTowerLevelConfig.NameText);
		}
		GetItem(6).SetUIActive(!IsCurrentLevel);
		GetItem(5).SetUIActive(data.StarNumber > 0);
		GetText(4).SetText(data.StarNumber.ToString(), true);
	}

	private void OnClickButton()
	{
		if (!IsUnlock)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerLevelUnlock");
		}
		else if (!IsCurrentLevel)
		{
			OnClickButtonCallBack?.Invoke(LevelId);
		}
	}
}
