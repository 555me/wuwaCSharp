using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

namespace CSharpScript.Game.Module.Functional;

public class FunctionAttachItemGrid : AutoAttachItem<int[]>
{
	private class ECompDefine
	{
		public const int LayoutItem = 0;

		public const int GridItem = 1;
	}

	protected GenericLayoutNew<FunctionItem> Layout;

	private bool NeedAnim;

	public FunctionAttachItemGrid(AActor? uiItem = null)
		: base(uiItem)
	{
	}

	protected override void OnRefreshItem(int[]? data)
	{
		if (data != null)
		{
			Layout?.SetNeedAnim(NeedAnim);
			Layout?.RebuildLayoutByDataNew(data);
			NeedAnim = false;
		}
	}

	public override void OnSelect()
	{
		EventSystem.Instance.Emit(EEventName.FunctionGridSelected, GetCurrentShowItemIndex());
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<FunctionItem>(GetLayoutBase(0), (object functionId, UUIItem uiItem, int index) => InitSubItem((int?)functionId, uiItem, index), GetItem(1));
	}

	private ILayoutItem<FunctionItem> InitSubItem(int? functionId, UUIItem uiItem, int index)
	{
		FunctionItem functionItem = new FunctionItem(uiItem);
		functionItem.UpdateItem(functionId.Value);
		return new LayoutItem<FunctionItem>
		{
			Key = functionId,
			Value = functionItem
		};
	}

	public void SetNeedAnim(bool value)
	{
		NeedAnim = value;
	}

	protected override void OnBeforeDestroy()
	{
		Layout.ClearGridController();
		foreach (FunctionItem layoutItem in Layout.GetLayoutItemList())
		{
			AddChild(layoutItem);
		}
	}

	public FunctionItem? GetFunctionItem(int functionId)
	{
		return Layout.GetLayoutItemByKey(functionId);
	}
}
