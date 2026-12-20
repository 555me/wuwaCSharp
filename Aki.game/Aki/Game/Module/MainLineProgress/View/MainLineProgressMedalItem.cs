using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressMedalItem : UiPanelBase
{
	private enum EComponents
	{
		TxtMedalsTitle,
		TxtMedalDescTitle,
		TxtMedalsDesc,
		TxtTipsName,
		TxtTipsDesc,
		PnlMedal,
		PnlLight,
		PnlDark
	}

	private const string FinishedColor = "#73ec8c";

	private const string UnfinishedColor = "#779a8f";

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int regionId, bool needChangeStateColor = true)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(regionId);
		if (!regionById.HasValue)
		{
			return;
		}
		bool flag = MainLineProgressModel.Instance.IsBadgeUnlocked(regionId);
		MainLineRegion value = regionById.Value;
		string text;
		if (!value.IsFinalRegion)
		{
			value = regionById.Value;
			text = value.NotFinalBadgeDetailHint;
		}
		else
		{
			value = regionById.Value;
			text = value.FinalBadgeDetailHint;
		}
		string textStringId = text;
		string text2;
		if (!flag)
		{
			value = regionById.Value;
			text2 = value.BadgeLockDesc;
		}
		else
		{
			value = regionById.Value;
			text2 = value.BadgeDesc;
		}
		string textStringId2 = text2;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text3 = GetText(0);
		value = regionById.Value;
		instance.SetLocalTextNew(text3, value.BadgeName);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId2);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
		string textStringId3;
		if (flag)
		{
			textStringId3 = "TraveLogue_10001_text";
		}
		else
		{
			value = regionById.Value;
			if (value.IsFinalRegion)
			{
				value = regionById.Value;
				if (value.BadgeChapterIdsLength != 0)
				{
					textStringId3 = "TraveLogue_10003_text";
					goto IL_0111;
				}
			}
			textStringId3 = "TraveLogue_10002_text";
		}
		goto IL_0111;
		IL_0111:
		UUIText text4 = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text4, textStringId3);
		if (needChangeStateColor && text4 != null)
		{
			((UUIItem)text4).SetColor(FColor.FromHex(flag ? "#73ec8c" : "#779a8f"));
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}
}
