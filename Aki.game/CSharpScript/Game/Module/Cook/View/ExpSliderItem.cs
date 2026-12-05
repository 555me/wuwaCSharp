using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class ExpSliderItem : UiPanelBase
{
	public ExpSliderItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Update()
	{
		ICookerInfoData cookerInfo = CookModel.Instance.GetCookerInfo();
		int sumExpByLevel = CookModel.Instance.GetSumExpByLevel(CookModel.Instance.GetCookerInfo().CookingLevel);
		double floatPointFloor = MathUtils.Instance.GetFloatPointFloor((double)cookerInfo.TotalProficiencys / (double)sumExpByLevel, 3);
		floatPointFloor = ((floatPointFloor > 1.0) ? 1.0 : floatPointFloor);
		GetSprite(0).SetFillAmount((float)floatPointFloor);
		GetText(1).SetText(cookerInfo.AddExp.ToString(), true);
		GetText(2).SetText(cookerInfo.AddExp.ToString(), true);
		LguiUtil.Instance.SetLocalText(GetText(2), "CookProgressText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { cookerInfo.TotalProficiencys, sumExpByLevel }));
	}
}
