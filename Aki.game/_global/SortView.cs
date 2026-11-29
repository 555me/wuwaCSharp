using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.FilterSort.Sort.AttributeSort;
using CSharpScript.Game.Module.FilterSort.Sort.BaseSortGroup;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SortView : UiViewBase
{
	private static class ECompDefine
	{
		public const int ClearButton = 0;

		public const int ConfirmButton = 1;

		public const int BaseLayoutItem = 2;

		public const int AttributeLayoutItem = 3;
	}

	private BaseSortGroup? BaseSortGroup;

	private AttributeSortGroup? AttributeSortGroup;

	private SortViewData? ViewData;

	public SortView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(ResetView)),
			(1, new Action(SaveDataAndCloseView))
		};
	}

	private void ResetView()
	{
		BaseSortGroup.Reset();
		AttributeSortGroup.Reset();
	}

	private void SaveDataAndCloseView()
	{
		SortResultData? sortResultData = SortModel.Instance.GetSortResultData(ViewData.UniqueId);
		(int, string)? tempSelect = BaseSortGroup.GetTempSelect();
		sortResultData.SetSelectBaseSort(new SortViewBaseSort(tempSelect.Value.Item1, tempSelect.Value.Item2));
		sortResultData.SetSelectAttributeSort(AttributeSortGroup.GetTempSelectMap());
		ViewData.ConfirmFunction?.Invoke();
		CloseMe();
	}

	protected override void OnStart()
	{
		BaseSortGroup = new BaseSortGroup(GetItem(2));
		AttributeSortGroup = new AttributeSortGroup(GetItem(3));
		ViewData = OpenParam as SortViewData;
		InitSort();
	}

	protected override void OnBeforeDestroy()
	{
		BaseSortGroup.Destroy();
		AttributeSortGroup.Destroy();
	}

	private void InitSort()
	{
		BaseSortGroup.Init(ViewData.UniqueId);
		AttributeSortGroup.Init(ViewData.UniqueId);
	}
}
