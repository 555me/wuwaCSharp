using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class QuickNavigateLoopScrollAreaGridItem : GridProxyAbstract<QuickNavigateLoopScrollAreaGridItemData>
{
	private QuickNavigateLoopScrollAreaGridItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(3).bLockStateOnSelect = false;
		((UUIItem)GetSprite(5)).SetUIActive(false);
		((UUIItem)GetSprite(6)).SetUIActive(false);
	}

	public override void Refresh(QuickNavigateLoopScrollAreaGridItemData data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		int areaId = data.AreaNavigateInfo.AreaId;
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		Area value = areaInfo.Value;
		SetNameLocalText(value.Title);
		if (data.RefreshType == ERefreshNavigateType.AreaOnly || data.RefreshType == ERefreshNavigateType.StateAndAreaBoth || data.RefreshType == ERefreshNavigateType.All)
		{
			UpdateToggleSetState();
		}
		if (MapUtil.GetWorldMapLevelOneAreaId() == areaId)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_IconCommonPlayer");
			((UUIItem)GetSprite(0)).SetUIActive(true);
			SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
		}
		else
		{
			int trackTaskAreaId = ExploreProgressModel.Instance.TrackTaskAreaId;
			((UUIItem)GetSprite(0)).SetUIActive(trackTaskAreaId == areaId);
			if (trackTaskAreaId == areaId)
			{
				string trackTaskIconPath = ExploreProgressModel.Instance.TrackTaskIconPath;
				SetSpriteByPath(trackTaskIconPath, GetSprite(0), setSize: false);
			}
		}
		List<int> onlinePlayerIndexListByAreaId = ExploreProgressModel.Instance.GetOnlinePlayerIndexListByAreaId(areaId);
		int[] array = new int[2] { 5, 6 };
		foreach (int name in array)
		{
			int num = ((onlinePlayerIndexListByAreaId.Count > 0) ? onlinePlayerIndexListByAreaId[onlinePlayerIndexListByAreaId.Count - 1] : (-1));
			if (onlinePlayerIndexListByAreaId.Count > 0)
			{
				onlinePlayerIndexListByAreaId.RemoveAt(onlinePlayerIndexListByAreaId.Count - 1);
			}
			UUISprite sprite = GetSprite(name);
			bool flag = num != -1;
			((UUIItem)sprite).SetUIActive(flag);
			if (flag)
			{
				string resourceId = WorldMapDefine.OnlinePlayerIconPathList2[num - 1];
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId);
				SetSpriteByPath(resourcePath2, sprite, setSize: false);
			}
		}
	}

	private void SetNameLocalText(string localTextId)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, localTextId);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		UpdateToggleSetState();
		EventSystem.Instance.Emit(EEventName.WorldMapSecondNavigateSelect, GridIndex);
	}

	private void UpdateToggleSetState()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		if (Data.IsSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
