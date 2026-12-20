using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerResetView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		RoleLayout,
		CurrentStarText,
		ChangeToStarText,
		CancelButton,
		ConfirmButton
	}

	private int TowerId = -1;

	private GenericLayout<TowerResetItem, int>? RoleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickCancelButton));
		num++;
		span2[num] = (4, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitView();
	}

	protected override void OnBeforeDestroy()
	{
		RoleLayout = null;
	}

	private void InitView()
	{
		TowerId = (int)OpenParam;
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerId);
		if (floorData == null)
		{
			Log.Instance.Error((ELogModule)174, (ELogAuthor)5, "重置爬塔成绩时，无法获取到爬塔数据", new ReadOnlySpan<(string, object)>(("TowerId", (object)TowerId)));
			return;
		}
		RoleLayout = new GenericLayout<TowerResetItem, int>((UUILayoutBase)(object)GetVerticalLayout(0), RefreshItem);
		List<int> list = new List<int>();
		foreach (TowerRolePb item in floorData.Formation)
		{
			list.Add(item.RoleId);
		}
		RoleLayout.RefreshByData(list);
		int difficultyStars = TowerModel.Instance.GetDifficultyStars(floorData.Difficulties);
		GetText(1).SetText(difficultyStars.ToString(), true);
		GetText(2).SetText((difficultyStars - floorData.Star).ToString(), true);
	}

	private TowerResetItem RefreshItem()
	{
		return new TowerResetItem();
	}

	private void OnClickCancelButton()
	{
		CloseMe();
	}

	private void OnClickConfirmButton()
	{
		TowerController.Instance.TowerResetRequest(TowerId);
		CloseMe();
	}
}
