using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FormationEditItem : GridProxyAbstract<int>
{
	private enum EItemChildType
	{
		TogItem,
		TxtName,
		BtnEditName,
		SpriteNum,
		BtnState,
		PanelArrowState,
		SpriteTeam,
		PanelHead,
		PanelHeadItem,
		DragItem,
		SpriteArrowDown,
		SpriteArrowUp
	}

	public bool IsDragOverlay;

	public Func<int, int, bool>? OnToggleSelect;

	public Action<int>? OnRenameSuccess;

	public Action<FormationEditItem, ULGUIPointerEventData?>? OnDragHandleBegin;

	public Action<ULGUIPointerEventData?>? OnDragHandleMove;

	public Action? OnDragHandleEnd;

	private GenericLayout<FormationEditHeadItem, int>? HeadLayout;

	private int FormationId;

	private bool IsSelectedItem;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickEditName));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(7);
		Func<FormationEditHeadItem> gridProxyCreateFunction = CreateHeadItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		HeadLayout = new GenericLayout<FormationEditHeadItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(IsDragOverlay);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(IsDragOverlay);
		}
		if (!IsDragOverlay)
		{
			GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
			UUIDraggableComponent draggable = GetDraggable(9);
			if (draggable != null)
			{
				draggable.NeedInterruptDelegate.Bind((Func<ULGUIBaseEventData, bool>)OnDragNeedInterrupt);
				draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnHandlePointerDown);
				draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnHandlePointerUp);
				draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnHandleBeginDrag);
				draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnHandleDrag);
				draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnHandleDragFinish);
				draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnHandleDragFinish);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChange);
		}
		UUIDraggableComponent draggable = GetDraggable(9);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.NeedInterruptDelegate).Unbind();
			((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerCancelCallBack).Unbind();
		}
	}

	public override void Refresh(int formationId, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		FormationId = formationId;
		FormationModel instance = FormationModel.Instance;
		RefreshFormationName();
		string resourceId = FormationDefine.FormationIndexSprites[formationId - 1];
		UUISprite spriteNum = GetSprite(3);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, spriteNum, setSize: false, null, (bool _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			UActorComponent componentByClass = ((UActorComponent)spriteNum).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
			UActorComponent obj = ((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null);
			if (obj != null)
			{
				((UUIExtendToggleSpriteTransition)obj).SetAllStateSprite(((UUISpriteBase)spriteNum).GetSprite());
			}
		});
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(formationId == instance.CurrentFormationId);
		}
		List<int> list = new List<int>();
		for (int num = 1; num <= 3; num++)
		{
			list.Add(instance.GetEditingRoleId(formationId, num));
		}
		HeadLayout?.RefreshByData(list);
		SetToggleChecked(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleChecked(isChecked: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleChecked(isChecked: false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	public void SetArrowVisible(bool canMoveUp, bool canMoveDown)
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(canMoveUp);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(canMoveDown);
		}
	}

	private static FormationEditHeadItem CreateHeadItem()
	{
		return new FormationEditHeadItem();
	}

	private void RefreshFormationName()
	{
		string text = FormationModel.Instance.GetFormationData(FormationId)?.Name;
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "PrefabTextItem_3608949261_Text");
		}
	}

	private void OnClickEditName()
	{
		int formationId = FormationId;
		FormationController.Instance.OpenRenameFormationInputView(formationId, () =>
		{
			if (FormationId == formationId)
			{
				RefreshFormationName();
			}
			OnRenameSuccess?.Invoke(formationId);
		});
	}

	private bool OnDragNeedInterrupt(ULGUIBaseEventData? eventData)
	{
		return false;
	}

	private void OnHandlePointerDown(ULGUIPointerEventData? eventData)
	{
		int maxFormationId = FormationConfig.Instance.GetMaxFormationId();
		SetArrowVisible(GridIndex > 0, GridIndex < maxFormationId - 1);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void OnHandlePointerUp(ULGUIPointerEventData? eventData)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnHandleBeginDrag(ULGUIPointerEventData? eventData)
	{
		OnDragHandleBegin?.Invoke(this, eventData);
	}

	private void OnHandleDrag(ULGUIPointerEventData? eventData)
	{
		OnDragHandleMove?.Invoke(eventData);
	}

	private void OnHandleDragFinish(ULGUIPointerEventData? eventData)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		OnDragHandleEnd?.Invoke();
	}

	private void SetToggleChecked(bool isChecked)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IsSelectedItem = isChecked;
		EToggleState val = (EToggleState)(isChecked ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (!IsDragOverlay)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(isChecked);
			}
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (!IsSelectedItem)
			{
				Func<int, int, bool>? onToggleSelect = OnToggleSelect;
				if (onToggleSelect == null || !onToggleSelect(FormationId, GridIndex))
				{
					SetToggleChecked(isChecked: false);
				}
			}
		}
		else if (IsSelectedItem)
		{
			SetToggleChecked(isChecked: true);
		}
	}
}
