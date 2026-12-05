using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityInstanceEntranceMonsterTipsItem : UiPanelBase
{
	private enum EComponent
	{
		BuffText,
		BtnMonsterPreView
	}

	private ActivityInstanceEntranceData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnMonster));
		BtnBindInfo = list2;
	}

	public void RefreshView(ActivityInstanceEntranceData data)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		int selectDataIndex = CurrentData.GetActivityEntranceSelectItemData().GetCurrentSelectData().GetSelectDataIndex();
		ActivityEntranceMonsterPreviewData? activityEntranceMonsterPreviewData = CurrentData.GetActivityEntranceMonsterPreviewData();
		string monsterTips = activityEntranceMonsterPreviewData.GetMonsterTips(selectDataIndex);
		bool monsterPreviewState = activityEntranceMonsterPreviewData.GetMonsterPreviewState(selectDataIndex);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(monsterTips, true);
		}
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(monsterPreviewState);
		}
	}

	private void OnClickBtnMonster()
	{
		int selectDataIndex = CurrentData.GetActivityEntranceSelectItemData().GetCurrentSelectData().GetSelectDataIndex();
		CurrentData.GetActivityEntranceMonsterPreviewData().GetPreviewCallBack()?.Invoke(selectDataIndex);
	}
}
