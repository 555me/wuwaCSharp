using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfluenceSearchView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EInfluenceSearchView
	{
		InputText,
		RefreshButton,
		ScrollView,
		NoSearchText,
		MaskButton
	}

	protected int CurrentCountryId;

	private string InputText = "";

	private GenericScrollView<InfluenceSearchGrid>? ScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(RefreshClick));
		num++;
		span2[num] = (4, new Action(CloseClick));
		BtnBindInfo = list2;
	}

	private void RefreshClick()
	{
		GetInputText(0).SetText("", true);
	}

	private void CloseClick()
	{
		CloseMe();
	}

	protected override void OnBeforeCreate()
	{
		CurrentCountryId = (int)OpenParam;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollView<InfluenceSearchGrid>(GetScrollViewWithScrollbar(2), InitItem);
		GetInputText(0).OnTextChange.Bind((Action<string>)InputTextChange);
	}

	protected override void OnAfterShow()
	{
		RefreshSearchResult();
	}

	protected void RefreshSearchResult()
	{
		int[] array;
		if (string.IsNullOrEmpty(InputText))
		{
			array = new int[1] { CurrentCountryId };
		}
		else
		{
			array = InfluenceReputationModel.Instance.GetUnLockCountry();
			Array.Sort(array, (int aCountryId, int bCountryId) =>
			{
				if (aCountryId == CurrentCountryId)
				{
					return -1;
				}
				return (bCountryId == CurrentCountryId) ? 1 : (aCountryId - bCountryId);
			});
		}
		InfluenceSearchData influenceSearchData = InfluenceReputationModel.Instance.FilterUnLockInfluenceList(array, InputText);
		bool hasResult = influenceSearchData.HasResult;
		GetItem(3).SetUIActive(!hasResult);
		ScrollView.SetActive(hasResult);
		if (hasResult)
		{
			ScrollView.RefreshByData(influenceSearchData.InfluenceList);
		}
	}

	private ILayoutItem<InfluenceSearchGrid>? InitItem(object tempData, UUIItem uiItem, int index)
	{
		(int, int[]) tuple = ((int, int[]))tempData;
		if (CurrentCountryId == tuple.Item1)
		{
			InfluenceSearchGrid influenceSearchGrid = new InfluenceSearchGrid(uiItem);
			influenceSearchGrid.UpdateGrid(tuple.Item1, tuple.Item2);
			return new LayoutItem<InfluenceSearchGrid>
			{
				Key = index,
				Value = influenceSearchGrid
			};
		}
		if (tuple.Item2.Length == 0)
		{
			uiItem.SetUIActive(false);
			return null;
		}
		InfluenceSearchGrid influenceSearchGrid2 = new InfluenceSearchGrid(uiItem);
		influenceSearchGrid2.UpdateGrid(tuple.Item1, tuple.Item2);
		return new LayoutItem<InfluenceSearchGrid>
		{
			Key = index,
			Value = influenceSearchGrid2
		};
	}

	private void InputTextChange(string inString)
	{
		InputText = inString;
		RefreshSearchResult();
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView.ClearChildren();
		ScrollView = null;
	}
}
