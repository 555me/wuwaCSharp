using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.ActivityListPanel;

public class ActivityListItem : GridProxyAbstract<ActivityListPanelItemData>
{
	public static class EChildType
	{
		public static readonly int Toggle = 0;

		public static readonly int ReadPoint = 1;

		public static readonly int TextTitle = 2;

		public static readonly int TextTime = 3;

		public static readonly int TextDescription = 4;

		public static readonly int Icon = 5;

		public static readonly int TextValue = 6;

		public static readonly int ActivityIcon = 7;

		public static readonly int FinishedIcon = 8;

		public static readonly int UpIcon = 9;

		public static readonly int DoubleUpIcon = 10;
	}

	private IActivityListItemData DataParam;

	private Action? OnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (EChildType.ReadPoint, typeof(UUIItem));
		num2++;
		span[num2] = (EChildType.TextTitle, typeof(UUIText));
		num2++;
		span[num2] = (EChildType.TextTime, typeof(UUIText));
		num2++;
		span[num2] = (EChildType.TextDescription, typeof(UUIText));
		num2++;
		span[num2] = (EChildType.Icon, typeof(UUIItem));
		num2++;
		span[num2] = (EChildType.TextValue, typeof(UUIText));
		num2++;
		span[num2] = (EChildType.ActivityIcon, typeof(UUISprite));
		num2++;
		span[num2] = (EChildType.FinishedIcon, typeof(UUISprite));
		num2++;
		span[num2] = (EChildType.UpIcon, typeof(UUIItem));
		num2++;
		span[num2] = (EChildType.DoubleUpIcon, typeof(UUIItem));
		num2++;
		span[num2] = (EChildType.Toggle, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (EChildType.Toggle, new Action<EToggleState>(OnToggleClickInternal));
		BtnBindInfo = list2;
	}

	public override void Refresh(ActivityListPanelItemData data, bool isSelected, int gridIndex)
	{
		DataParam = data.Data;
		OnClickCb = data.OnClickCb;
		RefreshReadPoint();
		RefreshInfo();
	}

	public void RefreshReadPoint()
	{
		GetItem(EChildType.ReadPoint).SetUIActive(DataParam.RedPoint);
	}

	public EMapPeriodicActivityId GetMapPeriodicActivityId()
	{
		return DataParam.Id;
	}

	public void RefreshInfo()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapPeriodicActivityConfig = MapConfig.Instance.GetMapPeriodicActivityConfig(DataParam.Id);
		UUIText? text = GetText(EChildType.TextTitle);
		object obj;
		MapPeriodicActivity val;
		if (!mapPeriodicActivityConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = mapPeriodicActivityConfig.GetValueOrDefault();
			obj = val.TitleKey;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		UUIText? text2 = GetText(EChildType.TextDescription);
		object obj2;
		if (!mapPeriodicActivityConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val = mapPeriodicActivityConfig.GetValueOrDefault();
			obj2 = val.DescriptionKey;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		text2.ShowTextNew((string)obj2);
		val = mapPeriodicActivityConfig.Value;
		SetSpriteByPath(val.IconPath, GetSprite(EChildType.ActivityIcon), setSize: true);
		GetText(EChildType.TextTime).SetText(DataParam.LeftTimeText, true);
		GetText(EChildType.TextValue).SetText($"{DataParam.CurrentNum}/{DataParam.TotalNum}", true);
		GetItem(EChildType.Icon).SetUIActive(false);
		((UUIItem)GetSprite(EChildType.FinishedIcon)).SetUIActive(DataParam.IsFinish);
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("MapPeriodicActivityTime").GetValueOrDefault();
		double leftTime = DataParam.LeftTime;
		UUIText text3 = GetText(EChildType.TextTime);
		bool num = leftTime > 0.0 && leftTime <= (double)valueOrDefault;
		Nullable val2 = ((UUIItem)text3).changeColor;
		((UUIItem)text3).SetChangeColor(num, ref val2);
	}

	private void OnToggleClickInternal(EToggleState toggleState)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		DataParam.OnClickCb?.Invoke();
		OnClickCb?.Invoke();
		GetExtendToggle(EChildType.Toggle).SetToggleState((EToggleState)0, false, false, false);
	}
}
