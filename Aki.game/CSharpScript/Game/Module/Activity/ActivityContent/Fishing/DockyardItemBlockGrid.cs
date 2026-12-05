using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardItemBlockGrid : GridProxyAbstract<IPanelPos>
{
	private class EComponentDefine
	{
		public const int BgSprite = 0;

		public const int DraggableItem = 1;
	}

	private UUIDraggableComponent DraggableComponent;

	private DockyardItemBlock ParentItem;

	private int Value;

	protected override void OnRegisterComponent()
	{
		ParentItem = OpenParam as DockyardItemBlock;
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIDraggableComponent));
		ComponentRegisterInfos = list;
	}

	private void InitDrag()
	{
		DraggableComponent = GetDraggable(1);
		DraggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)ParentItem.OnPointerDown);
		DraggableComponent.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)ParentItem.OnPointerUp);
		DraggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)ParentItem.OnPointerUp);
		DraggableComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)ParentItem.OnDragBegin);
		DraggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)ParentItem.OnDrag);
		DraggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)ParentItem.OnDragEnd);
	}

	protected override void OnStart()
	{
		InitDrag();
		((UUIItem)GetSprite(0)).SetUIActive(false);
	}

	public override void Refresh(IPanelPos data, bool isSelected, int gridIndex)
	{
		Value = ParentItem.GetValueByPanelPos(data);
		RefreshDragItemActive(isInSelectState: false);
	}

	public void RefreshDragItemActive(bool isInSelectState)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)DraggableComponent).RootUIComp.Get().SetUIActive((Value != 0) | isInSelectState);
	}
}
