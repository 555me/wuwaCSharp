using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreBabelSuccessItem : UiPanelBase
{
	private class ESuccessItemComponent
	{
		public const int StarNumText = 0;

		public const int TipText = 1;

		public const int UnlockParentItem = 2;

		public const int BuffItemLayout = 3;
	}

	public class BabelTowerUnlockBuffItem : GridProxyAbstract<IBabelTowerBuffItemData>
	{
		private class EUnlockBuffItemComponent
		{
			public const int IconTexture = 0;

			public const int NameText = 1;

			public const int ItemButton = 2;

			public const int BuffBgItem = 3;

			public const int DeTermBgItem = 4;

			public const int CommonBgItem = 5;
		}

		private IBabelTowerBuffItemData? Data;

		protected override void OnRegisterComponent()
		{
			int num = 6;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUITexture));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (2, new Action(OnItemButtonClick));
			BtnBindInfo = list2;
		}

		public override void Refresh(IBabelTowerBuffItemData data, bool isSelected, int gridIndex)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			Data = data;
			string text = null;
			string text2 = null;
			bool isDeTerm = data.IsDeTerm;
			UUIItem item = GetItem(5);
			bool flag = !isDeTerm;
			Nullable val = item.changeColor;
			item.SetChangeColor(flag, ref val);
			if (isDeTerm)
			{
				BabelTowerDeTerm value = ConfigBabelTowerDeTermById.GetConfig(data.Id, true).Value;
				text = value.NameText;
				text2 = value.Texture;
			}
			else
			{
				BabelTowerBuff value2 = ConfigBabelTowerBuffById.GetConfig(data.Id, true).Value;
				text = value2.NameText;
				text2 = value2.Texture;
			}
			GetItem(3).SetUIActive(!isDeTerm);
			GetItem(4).SetUIActive(isDeTerm);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), text);
			SetTextureByPath(text2, GetTexture(0));
		}

		private void OnItemButtonClick()
		{
			BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
			{
				IsDeTerm = Data.IsDeTerm,
				ConfigId = Data.Id,
				ShowWays = false
			};
			UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
		}
	}

	private GenericLayout<BabelTowerUnlockBuffItem, IBabelTowerBuffItemData>? BuffItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BuffItemLayout = new GenericLayout<BabelTowerUnlockBuffItem, IBabelTowerBuffItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateBuffItem);
	}

	private BabelTowerUnlockBuffItem CreateBuffItem()
	{
		return new BabelTowerUnlockBuffItem();
	}

	public void Refresh(IBabelTowerSuccessData data)
	{
		TableTextArgNew starTextParam = data.StarTextParam;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), starTextParam.TextKey, starTextParam.Params);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TipTextId);
		List<int> newBabelBuffIds = data.NewBabelBuffIds;
		List<int> newBabelDeTermIds = data.NewBabelDeTermIds;
		((UUIItem)GetText(1)).SetUIActive(newBabelBuffIds.Count != 0 || newBabelDeTermIds.Count != 0);
		if (newBabelBuffIds.Count == 0 && newBabelDeTermIds.Count == 0)
		{
			GetItem(2).SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(true);
		List<IBabelTowerBuffItemData> list = new List<IBabelTowerBuffItemData>();
		foreach (int item3 in newBabelBuffIds)
		{
			BabelTowerBuffItemData item = new BabelTowerBuffItemData
			{
				Id = item3,
				IsDeTerm = false,
				CanClick = false
			};
			list.Add(item);
		}
		foreach (int item4 in newBabelDeTermIds)
		{
			BabelTowerBuffItemData item2 = new BabelTowerBuffItemData
			{
				Id = item4,
				IsDeTerm = true,
				CanClick = false
			};
			list.Add(item2);
		}
		list.Sort((IBabelTowerBuffItemData a, IBabelTowerBuffItemData b) =>
		{
			if (a.IsDeTerm == b.IsDeTerm)
			{
				return a.Id - b.Id;
			}
			return a.IsDeTerm ? 1 : (-1);
		});
		BuffItemLayout?.RefreshByData(list);
	}
}
