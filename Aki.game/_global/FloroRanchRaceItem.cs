using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchRaceItem : GridProxyAbstract<FloroRanchSelectRaceData>
{
	private class EComponents
	{
		public const int Button = 0;

		public const int SpriteAdd = 1;

		public const int TextureRaceIcon = 2;

		public const int SpriteFixed = 3;

		public const int ItemRedDot = 4;
	}

	private FloroRanchSubDungeonData SubDungeonData;

	private EFloroRanchActivityDataType ActivityDataType;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(FloroRanchSelectRaceData data, bool isSelected, int gridIndex)
	{
		SubDungeonData = data.SubDungeonData;
		ActivityDataType = data.ActivityDataType;
		int[] raceList = SubDungeonData.RaceList;
		int raceId = data.RaceId;
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(raceId == 0);
		}
		if (raceId == 0)
		{
			UUISprite? sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(data.ActivityDataType);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(activityData?.IsOtherRaceHasRedDot(new List<int>(raceList)) ?? false);
			}
			return;
		}
		bool uIActive = Array.IndexOf(raceList, raceId) >= 0;
		UUISprite? sprite3 = GetSprite(3);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(uIActive);
		}
		FloroRanchRaceData floroRanchRaceData = FloroRanchModel.Instance.GetFloroRanchRaceData(raceId);
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		SetTextureByPath(floroRanchRaceData.Icon, GetTexture(2));
		FloroRanchActivityData activityData2 = FloroRanchModel.Instance.GetActivityData(data.ActivityDataType);
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(activityData2?.IsRaceItemHasRedDot(data.RaceId) ?? false);
		}
	}

	private void OnClickToggle()
	{
		FloroRanchRaceSelectViewParam floroRanchRaceSelectViewParam = new FloroRanchRaceSelectViewParam
		{
			SubDungeonData = SubDungeonData,
			ActivityDataType = ActivityDataType
		};
		UiManager.Instance.OpenView(EUiViewName.FloroRanchRaceSelectView, floroRanchRaceSelectViewParam);
	}
}
