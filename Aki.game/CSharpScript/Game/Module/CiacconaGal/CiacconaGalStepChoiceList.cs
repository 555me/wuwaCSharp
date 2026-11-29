using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepChoiceList : UiPanelBase
{
	private class EComponentDefine
	{
		public const int LayoutList = 0;

		public const int ItemChoice = 1;
	}

	private List<CiacconaGalChoiceData> ChoicesDataList = new List<CiacconaGalChoiceData>();

	private CiacconaGalStepData? StepData;

	private GenericLayout<GridProxyAbstract<CiacconaGalChoiceData>, CiacconaGalChoiceData>? LayoutList;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LayoutList = new GenericLayout<GridProxyAbstract<CiacconaGalChoiceData>, CiacconaGalChoiceData>((UUILayoutBase)(object)GetVerticalLayout(0), GetChoiceItem);
		EventSystem.Instance.Add(EEventName.OnCiacconaChapterDataUpdate, (Action)OnDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaChapterDataUpdate, (Action)OnDataUpdate);
	}

	public void Refresh(CiacconaGalStepData stepData)
	{
		StepData = stepData;
		ChoicesDataList.Clear();
		bool flag = false;
		int[] choiceIds = stepData.ChoiceIds;
		foreach (int id in choiceIds)
		{
			CiacconaGalChoiceData choiceDataById = CiacconaGalModel.Instance.GetChoiceDataById(id);
			ChoicesDataList.Add(choiceDataById);
			if (choiceDataById.NeedInspiration)
			{
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaAvgInspirationChoiceShow, p1: true);
		}
		LayoutList.RefreshByData(ChoicesDataList);
	}

	private CiacconaGalStepChoiceItem GetChoiceItem()
	{
		return new CiacconaGalStepChoiceItem();
	}

	private void OnDataUpdate()
	{
		if (StepData != null)
		{
			Refresh(StepData);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstChoice" && ChoicesDataList.Count > 1)
		{
			UUIItem val = LayoutList?.GetGridByDisplayIndex(0);
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}
}
