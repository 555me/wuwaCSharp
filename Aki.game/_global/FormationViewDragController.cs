using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FormationViewDragController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareDragVisualsAndRefresh_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationDragData dragData;

		public int editPosition;

		public bool isGamepad;

		public int configId;

		public int roleSkinId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_002c;
				}
				Func<UniTask> prepareDragVisuals = dragData.PrepareDragVisuals;
				if (prepareDragVisuals != null && dragData.DragRoleItem == null)
				{
					goto IL_002c;
				}
				goto end_IL_0007;
				IL_002c:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = prepareDragVisuals();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareDragVisualsAndRefresh_003Ed__28>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "编队拖拽节点动态创建失败", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
					goto end_IL_0007;
				}
				if (DragData == dragData && dragData.DragItemPosition == editPosition)
				{
					FormationRoleDragItem dragRoleItem = dragData.DragRoleItem;
					if (dragRoleItem != null)
					{
						UUIItem? rootItem = dragRoleItem.GetRootItem();
						FVector val3 = (isGamepad ? GamePadDragWorldPos : dragData.TempPointerPosition.ToUeVectorOld());
						rootItem.SetUIWorldLocation(ref val3);
						dragRoleItem.RefreshRoleIcon(configId, roleSkinId);
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public static int DraggingIndex;

	public static bool DragStartMoveFirstRelease;

	public static bool GamePadSelectModel;

	private static FormationDragData? DragData;

	private static bool IsGamepad;

	private static int PendingSelectPosition;

	private static FVector GamePadDragWorldPos;

	private static FormationViewDragController? _Instance;

	public static FormationViewDragController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
	}

	private void InputControllerChange(EInputControllerType eInputControllerType, EInputControllerType inputControllerType)
	{
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "Formation-InputControllerChange", default(ReadOnlySpan<(string, object)>));
		bool flag = Info.Instance.IsInGamepad();
		if (IsGamepad != flag && DragData != null)
		{
			if (IsGamepad)
			{
				CancelDrag();
			}
			else if (DragData.DragItemPosition > 0 && DragData.DragItemPosition <= DragData.DraggableSlots.Count)
			{
				DragData.DraggableSlots[DragData.DragItemPosition - 1]?.MouseCancelDrag();
			}
		}
		IsGamepad = flag;
	}

	public static void InitDragData(FormationDragData data)
	{
		DragData = data;
		IsGamepad = Info.Instance.IsInGamepad();
		DraggingIndex = 0;
		GamePadSelectModel = false;
	}

	public static void ClearDragData(FormationDragData? owner = null)
	{
		if (owner == null || DragData == owner)
		{
			DragData?.ClearData();
			DragData = null;
		}
	}

	public static void AddCustomShieldHotKeyComponentSetData(int index)
	{
		DragData?.CustomShieldHotKeyComponentSet.Add(index);
	}

	public static void SetCustomShield(bool active)
	{
		if (DragData != null)
		{
			UiNavigationModel.Instance.CustomShieldHotKeyComponent(DragData.CustomShieldHotKeyComponentSet, active);
		}
	}

	public static void OnFormationRoleViewPointDown(ULGUIPointerEventData? eventData, int configId, int roleSkinId, int editPosition)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		FormationDragData dragData = DragData;
		if (dragData != null && eventData != null)
		{
			LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(eventData.pointerPosition, dragData.LastDragPos);
			dragData.TempPointerPosition.Set(dragData.LastDragPos.X, 0.0, dragData.LastDragPos.Y);
			FormationRoleDragItem? dragRoleItem = dragData.DragRoleItem;
			if (dragRoleItem != null)
			{
				UUIItem? rootItem = dragRoleItem.GetRootItem();
				FVector val = dragData.TempPointerPosition.ToUeVectorOld();
				rootItem.SetUIWorldLocation(ref val);
			}
			dragData.DragRoleItem?.RefreshRoleIcon(configId, roleSkinId);
			dragData.DragItemPosition = editPosition;
			EndOtherSlotsDragItem(dragData, editPosition);
			UniTaskExtensions.Forget(PrepareDragVisualsAndRefresh(dragData, configId, roleSkinId, editPosition, isGamepad: false));
		}
	}

	public static void OnFormationRoleViewGamePadDown(UUIItem item, int configId, int roleSkinId, int editPosition)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		FormationDragData dragData = DragData;
		if (dragData != null)
		{
			FVector uIWorldPosition = item.GetUIWorldPosition();
			GamePadDragWorldPos.Set(uIWorldPosition.X + 30f, uIWorldPosition.Y, uIWorldPosition.Z + -50f);
			dragData.DragRoleItem?.RefreshRoleIcon(configId, roleSkinId);
			dragData.DragItemPosition = editPosition;
			EndOtherSlotsDragItem(dragData, editPosition);
			UniTaskExtensions.Forget(PrepareDragVisualsAndRefresh(dragData, configId, roleSkinId, editPosition, isGamepad: true));
		}
	}

	public static bool CanFormationRoleViewStartDrag()
	{
		return DragData?.DragRoleItem != null;
	}

	public static void OnFormationRoleViewStartDrag()
	{
		FormationDragData dragData = DragData;
		if (dragData == null)
		{
			return;
		}
		FormationRoleDragItem? dragRoleItem = dragData.DragRoleItem;
		if (dragRoleItem != null)
		{
			dragRoleItem.GetRootItem().SetUIActive(true);
		}
		foreach (IDraggableSlot draggableSlot in dragData.DraggableSlots)
		{
			draggableSlot.RefreshLockItemState(isDrag: true);
		}
		RefreshDragRoleItemState(dragData, notInOtherSlot: true, hoverExchangeable: false);
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
		if (Info.Instance.IsInGamepad())
		{
			DragStartMoveFirstRelease = true;
			SetGamePadSelectModel(isSelect: true);
		}
	}

	public static void OnFormationRoleViewMoveDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		FormationDragData dragData = DragData;
		if (dragData == null || eventData == null)
		{
			return;
		}
		LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(eventData.pointerPosition, dragData.CurDragPos);
		if (Vector2D.Create(dragData.CurDragPos.X, dragData.CurDragPos.Y).SubtractionEqual(dragData.LastDragPos).IsNearlyZero(0.0))
		{
			return;
		}
		FormationRoleDragItem dragRoleItem = dragData.DragRoleItem;
		if (dragRoleItem == null)
		{
			return;
		}
		UUIItem rootItem = dragRoleItem.GetRootItem();
		dragData.TempAnchorOffset.FromUeVector2D((IVector2D)(object)rootItem.GetAnchorOffset());
		Vector2D tempAnchorOffset = dragData.TempAnchorOffset;
		tempAnchorOffset.X += dragData.CurDragPos.X - dragData.LastDragPos.X;
		Vector2D tempAnchorOffset2 = dragData.TempAnchorOffset;
		tempAnchorOffset2.Y += dragData.CurDragPos.Y - dragData.LastDragPos.Y;
		rootItem.SetAnchorOffset(dragData.TempAnchorOffset.ToUeVector2D(false));
		dragData.LastDragPos.DeepCopy(dragData.CurDragPos);
		int? id = PlayerInfoModel.Instance.GetId();
		bool flag = false;
		bool hoverExchangeable = false;
		for (int i = 0; i < dragData.DraggableSlots.Count; i++)
		{
			IDraggableSlot draggableSlot = dragData.DraggableSlots[i];
			bool flag2 = draggableSlot.GetConfigId().GetValueOrDefault() > 0;
			bool positionInRange = GetPositionInRange(draggableSlot.GetRootItem());
			if ((i + 1 != dragData.DragItemPosition) & positionInRange)
			{
				flag = true;
			}
			if (flag2 & positionInRange)
			{
				draggableSlot.ShowOtherItemUpState();
				if (i + 1 != dragData.DragItemPosition && draggableSlot.GetPlayerId() == id)
				{
					hoverExchangeable = true;
				}
			}
			else
			{
				draggableSlot.EndShowDragItem();
			}
		}
		RefreshDragRoleItemState(dragData, !flag, hoverExchangeable);
	}

	public static void OnFormationRoleViewEndDrag(bool isCancel = false)
	{
		FormationDragData dragData = DragData;
		if (dragData == null)
		{
			return;
		}
		foreach (IDraggableSlot draggableSlot2 in dragData.DraggableSlots)
		{
			draggableSlot2.RefreshLockItemState(isDrag: false);
		}
		FormationRoleDragItem? dragRoleItem = dragData.DragRoleItem;
		if (dragRoleItem != null)
		{
			dragRoleItem.GetRootItem().SetUIActive(false);
		}
		RefreshDragRoleItemState(dragData, notInOtherSlot: false, hoverExchangeable: false);
		int? id = PlayerInfoModel.Instance.GetId();
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < dragData.DraggableSlots.Count; i++)
		{
			IDraggableSlot draggableSlot = dragData.DraggableSlots[i];
			int valueOrDefault = draggableSlot.GetConfigId().GetValueOrDefault();
			if (valueOrDefault > 0 && draggableSlot.GetPlayerId() == id && GetPositionInRange(draggableSlot.GetRootItem()))
			{
				num = i + 1;
				num2 = valueOrDefault;
				break;
			}
		}
		foreach (IDraggableSlot draggableSlot3 in dragData.DraggableSlots)
		{
			draggableSlot3.EndShowDragItem();
		}
		int dragItemPosition = dragData.DragItemPosition;
		if (!((num <= 0 || num2 <= 0 || num == dragItemPosition) | isCancel))
		{
			int valueOrDefault2 = dragData.DraggableSlots[dragItemPosition - 1].GetConfigId().GetValueOrDefault();
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "编队角色更换-拖拽", default(ReadOnlySpan<(string, object)>));
			dragData.ExchangeRoleCallBack?.Invoke(num, dragItemPosition, valueOrDefault2, num2);
		}
	}

	public static void OnGamePadPress()
	{
		((DragData != null) ? DragData.DraggableSlots[DragData.DragItemPosition - 1] : null)?.GamePadPress();
	}

	public static void OnGamePadRelease()
	{
		((DragData != null) ? DragData.DraggableSlots[DragData.DragItemPosition - 1] : null)?.GamePadRelease();
	}

	public void DragConfirm()
	{
		FormationDragData dragData = DragData;
		if (dragData != null)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "Formation-GamePad-DragConfirm", default(ReadOnlySpan<(string, object)>));
			dragData.DraggableSlots[dragData.DragItemPosition - 1].GamePadUp();
			SetGamePadSelectModel(isSelect: false);
		}
	}

	public void CancelDrag()
	{
		FormationDragData dragData = DragData;
		if (dragData != null && GamePadSelectModel)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "Formation-GamePad-CancelDrag", default(ReadOnlySpan<(string, object)>));
			dragData.DraggableSlots[dragData.DragItemPosition - 1].GamePadUp(isCancel: true);
			SetGamePadSelectModel(isSelect: false);
		}
	}

	public static void SetGamePadSelectPosition(int position)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		FormationDragData dragData = DragData;
		if (dragData == null)
		{
			return;
		}
		if (GamePadSelectModel)
		{
			PendingSelectPosition = position;
		}
		else
		{
			dragData.DragItemPosition = position;
			foreach (IDraggableSlot draggableSlot2 in dragData.DraggableSlots)
			{
				draggableSlot2.GamePadUp();
			}
		}
		FVector uIWorldPosition = dragData.DraggableSlots[position - 1].GetRootItem().GetUIWorldPosition();
		GamePadDragWorldPos.Set(uIWorldPosition.X + 30f, uIWorldPosition.Y, uIWorldPosition.Z + -50f);
		FormationRoleDragItem dragRoleItem = dragData.DragRoleItem;
		if (dragRoleItem == null)
		{
			return;
		}
		dragRoleItem.GetRootItem().SetUIWorldLocation(ref GamePadDragWorldPos);
		if (!dragRoleItem.GetRootItem().IsUIActiveSelf())
		{
			return;
		}
		int? id = PlayerInfoModel.Instance.GetId();
		bool hoverExchangeable = false;
		for (int i = 0; i < dragData.DraggableSlots.Count; i++)
		{
			IDraggableSlot draggableSlot = dragData.DraggableSlots[i];
			if (i == position - 1)
			{
				draggableSlot.ShowOtherItemUpState();
				if (position != dragData.DragItemPosition && draggableSlot.GetConfigId().GetValueOrDefault() > 0 && draggableSlot.GetPlayerId() == id)
				{
					hoverExchangeable = true;
				}
			}
			else
			{
				draggableSlot.EndShowDragItem();
			}
		}
		RefreshDragRoleItemState(dragData, position == dragData.DragItemPosition, hoverExchangeable);
	}

	public static void SetGamePadSelectModel(bool isSelect)
	{
		GamePadSelectModel = isSelect;
		FormationDragData dragData = DragData;
		if (dragData != null)
		{
			if (GamePadSelectModel)
			{
				PendingSelectPosition = dragData.DragItemPosition;
			}
			else
			{
				dragData.DragItemPosition = PendingSelectPosition;
			}
			UiNavigationModel.Instance.CustomShieldHotKeyComponent(dragData.CustomShieldHotKeyComponentSet, !GamePadSelectModel);
		}
	}

	public static bool GetDragItemUiActive()
	{
		FormationDragData? dragData = DragData;
		bool? flag;
		if (dragData == null)
		{
			flag = null;
		}
		else
		{
			FormationRoleDragItem? dragRoleItem = dragData.DragRoleItem;
			flag = ((dragRoleItem != null) ? new bool?(dragRoleItem.GetRootItem().IsUIActiveSelf()) : ((bool?)null));
		}
		bool? flag2 = flag;
		return flag2 == true;
	}

	public static bool GetPositionInRange(UUIItem item)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		FormationDragData? dragData = DragData;
		FormationRoleDragItem formationRoleDragItem = dragData?.DragRoleItem;
		if (dragData == null || formationRoleDragItem == null)
		{
			return false;
		}
		FVector lGUISpaceAbsolutePosition = item.GetLGUISpaceAbsolutePosition();
		float num = item.GetWidth() / 2f;
		float num2 = item.GetHeight() / 2f;
		FVector lGUISpaceAbsolutePosition2 = formationRoleDragItem.GetRootItem().GetLGUISpaceAbsolutePosition();
		if (lGUISpaceAbsolutePosition2.X >= lGUISpaceAbsolutePosition.X - num && lGUISpaceAbsolutePosition2.X <= lGUISpaceAbsolutePosition.X + num && lGUISpaceAbsolutePosition2.Y >= lGUISpaceAbsolutePosition.Y - num2)
		{
			return lGUISpaceAbsolutePosition2.Y <= lGUISpaceAbsolutePosition.Y + num2;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CPrepareDragVisualsAndRefresh_003Ed__28))]
	private static UniTask PrepareDragVisualsAndRefresh(FormationDragData dragData, int configId, int roleSkinId, int editPosition, bool isGamepad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareDragVisualsAndRefresh_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.dragData = dragData;
		obj.configId = configId;
		obj.roleSkinId = roleSkinId;
		obj.editPosition = editPosition;
		obj.isGamepad = isGamepad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareDragVisualsAndRefresh_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void RefreshDragRoleItemState(FormationDragData dragData, bool notInOtherSlot, bool hoverExchangeable)
	{
		if (dragData.DragRoleItem is FormationRoleDragAvatarItem formationRoleDragAvatarItem)
		{
			formationRoleDragAvatarItem.SetDraggingState(notInOtherSlot);
			formationRoleDragAvatarItem.SetBgLightState(hoverExchangeable);
		}
	}

	private static void EndOtherSlotsDragItem(FormationDragData dragData, int exceptPosition)
	{
		for (int i = 0; i < dragData.DraggableSlots.Count; i++)
		{
			if (i + 1 != exceptPosition)
			{
				dragData.DraggableSlots[i].EndShowDragItem();
			}
		}
	}

	public static FormationViewDragController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FormationViewDragController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		DragData = null;
		DraggingIndex = 0;
		DragStartMoveFirstRelease = false;
		GamePadSelectModel = false;
		IsGamepad = false;
		PendingSelectPosition = 0;
		GamePadDragWorldPos = default;
	}

	private static void OnResetStaticDefaultValue()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		DragData = null;
		DraggingIndex = 0;
		DragStartMoveFirstRelease = false;
		GamePadSelectModel = false;
		IsGamepad = false;
		PendingSelectPosition = 0;
		GamePadDragWorldPos = default;
	}

	static FormationViewDragController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
