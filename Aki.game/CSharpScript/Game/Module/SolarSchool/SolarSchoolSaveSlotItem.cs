using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSaveSlotItem : GridProxyAbstract<SolarSchoolSaveSlotData>
{
	private class EComponents
	{
		public const int PnlNull = 0;

		public const int PnlContent = 1;

		public const int TxtTitle = 2;

		public const int PnlTips = 3;

		public const int TxtPro = 4;

		public const int TxtTime = 5;

		public const int PnlItemLayout = 6;

		public const int PnlItem = 7;

		public const int TexSeason = 8;

		public const int BtnSlot = 9;

		public const int TexBgAuto = 10;

		public const int PnlLastSavedTag = 11;
	}

	private SolarSchoolSaveSlotData? Data;

	private GenericLayout<SolarSchoolSaveAttrItem, SolarSchoolSaveAttrData>? AttrLayout;

	public Action<SolarSchoolSaveSlotData>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnBtnSlotClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(6);
		UUIItem? item = GetItem(7);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout != null && val != null)
		{
			AttrLayout = new GenericLayout<SolarSchoolSaveAttrItem, SolarSchoolSaveAttrData>((UUILayoutBase)(object)horizontalLayout, () => new SolarSchoolSaveAttrItem(), val);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AttrLayout?.ClearChildren();
		AttrLayout = null;
		ClickCallback = null;
		Data = null;
	}

	public override void Refresh(SolarSchoolSaveSlotData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(data.IsEmpty);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsEmpty);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(data.CanClick);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(data.IsAutoSlot);
		}
		UUITexture? texture = GetTexture(10);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.IsAutoSlot);
		}
		UUIItem? item4 = GetItem(11);
		if (item4 != null)
		{
			item4.SetUIActive(data.IsLastSaved);
		}
		if (data.IsEmpty)
		{
			AttrLayout?.RefreshByData(Array.Empty<SolarSchoolSaveAttrData>());
			return;
		}
		SolarSchoolSavePreviewPb preview = data.Preview;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(string.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_CycleNum", (string)null) ?? string.Empty, preview.CycleCount), true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(GetGameDateText(preview.GameDay), true);
		}
		TrySetTextureByPath(GetSeasonTexPath(data.ActivityId, preview.GameDay), GetTexture(8));
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText(TimeUtil.Instance.DateFormatString(preview.LastSaveTime), true);
		}
		AttrLayout?.RefreshByData(BuildAttrList(preview));
	}

	public override void Clear()
	{
		Data = null;
	}

	public UUIItem? GetGuideSlotItem()
	{
		UUIButtonComponent? button = GetButton(9);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	private string GetGameDateText(int dayIndex)
	{
		(int Month, int Day) monthDay = SolarSchoolUtils.GetMonthDay(dayIndex);
		int item = monthDay.Month;
		int item2 = monthDay.Day;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("SolarSchool_Day", (string)null);
		if (!string.IsNullOrEmpty(localTextNew))
		{
			return string.Format(localTextNew, item.ToString("D2"), item2.ToString("D2"));
		}
		return $"{item:D2}/{item2:D2}";
	}

	private string? GetSeasonTexPath(int activityId, int dayIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable datePeriod = SolarSchoolConfig.Instance.GetDatePeriod(activityId, dayIndex);
		object obj;
		if (!datePeriod.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolDatePeriod valueOrDefault = datePeriod.GetValueOrDefault();
			obj = valueOrDefault.SaveSlotTex;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	private List<SolarSchoolSaveAttrData> BuildAttrList(SolarSchoolSavePreviewPb preview)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = new Dictionary<ESolarSchoolSecondAttr, int>();
		foreach (SolarSchoolAttrPb item in preview.Attr)
		{
			dictionary[(ESolarSchoolSecondAttr)item.AttrType] = item.Value;
		}
		List<SolarSchoolSaveAttrData> list = new List<SolarSchoolSaveAttrData>();
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		foreach (ESolarSchoolSecondAttr eSolarSchoolSecondAttr in attrsShowList)
		{
			dictionary.TryGetValue(eSolarSchoolSecondAttr, out var value);
			list.Add(new SolarSchoolSaveAttrData(Data.ActivityId, eSolarSchoolSecondAttr, value));
		}
		return list;
	}

	private void OnBtnSlotClick()
	{
		if (Data != null && Data.CanClick)
		{
			ClickCallback?.Invoke(Data);
		}
	}
}
