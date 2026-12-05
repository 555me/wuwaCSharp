using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

public class ImportantRewardItem : SignRewardItemBase
{
	private class EImportantRewardItemComponents
	{
		public const int SprBg = 0;

		public const int SprBgDesc = 1;

		public const int TexPix = 2;

		public const int TxtDay = 3;

		public const int TxtReward = 4;

		public const int Toggle = 5;

		public const int PnlReward = 6;

		public const int SprFrame = 7;

		public const int RewardEffect = 8;

		public const int LockItem = 9;
	}

	public string BigIconPath = "";

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public void SetDayText(int day)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "DayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(day));
	}

	public void SetStateText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textId);
	}

	public override void RefreshByData(OneItemConfig data, SignState state, int index)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Index = index;
		SetDayText(index + 1);
		SetStateText(GetRewardStateTextId(state));
		bool flag = (int)state == 2;
		bool flag2 = (CanGetReward = (int)state == 1);
		UUIText text = GetText(4);
		if (text != null)
		{
			bool flag3 = (int)state == 0;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag3, ref val);
		}
		GetItem(6).SetUIActive(flag);
		GetItem(9).SetUIActive(!flag2 && !flag);
		((UUIItem)GetSprite(7)).SetUIActive(flag2);
		((UUIItem)GetSprite(1)).SetUIActive(flag2);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(flag2 ? "SP_NewSignInBigItemBg_Reward" : "SP_NewSignInBigItemBg_Normal");
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
		GetItem(8).SetUIActive(flag2);
		if (!StringUtils.IsEmpty(BigIconPath))
		{
			SetTextureByPath(BigIconPath, GetTexture(2));
		}
	}
}
