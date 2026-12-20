using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressRegionItem : UiPanelBase
{
	private enum EComponents
	{
		BtnItem,
		PnlNor,
		PnlFinish,
		PnlIconNor,
		SprIconNor,
		PnlIconFinish,
		SprIconFinish,
		SprTxtFinishBg,
		TxtArea,
		TxtProgress,
		PnlGoing,
		PnlFinishPattern,
		TexBadge,
		ItemRedDot
	}

	private int RegionId;

	private const string ProgressColor = "b6c5ff";

	private const string ProgressFullColor = "ffffff";

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRegion));
		BtnBindInfo = list2;
	}

	public void RefreshRegion(MainLineProgressRegionItemData data)
	{
		RegionId = data.RegionId;
		bool isAllFinished = data.IsAllFinished;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isAllFinished);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!isAllFinished);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(isAllFinished);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(isAllFinished);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isAllFinished);
		}
		UUIItem? item5 = GetItem(11);
		if (item5 != null)
		{
			item5.SetUIActive(isAllFinished);
		}
		if (isAllFinished)
		{
			SetSpriteByPath(data.CrystalIconFinishPath, GetSprite(6), setSize: false);
			SetTextureByPath(data.BadgeIconPath, GetTexture(12));
		}
		else
		{
			SetSpriteByPath(data.CrystalIconNorPath, GetSprite(4), setSize: false);
		}
		UUIItem? item6 = GetItem(13);
		if (item6 != null)
		{
			item6.SetUIActive(MainLineProgressModel.Instance.HasRegionRedDot(RegionId));
		}
		UUIItem? item7 = GetItem(10);
		if (item7 != null)
		{
			item7.SetUIActive(data.IsContinuing);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), data.RegionName);
		RefreshProgress(data);
	}

	private void RefreshProgress(MainLineProgressRegionItemData data)
	{
		bool flag = !data.IsContinuing && data.Progress >= data.Total;
		string text = $"<color=#{(flag ? "ffffff" : "b6c5ff")}>{data.Progress}</color>";
		string text2 = (data.IsContinuing ? "??" : data.Total.ToString());
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "TraveLogue_10004_text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, text2 }));
	}

	private void OnClickRegion()
	{
		if (RegionId > 0)
		{
			MainLineProgressController.Instance.LogReportCountryClick(RegionId);
			MainLineProgressController.Instance.OpenRegionView(RegionId);
		}
	}
}
