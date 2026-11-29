using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FormationEditView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		ScrollInfo,
		ScrollItem,
		CaptionItem,
		BtnQuickSelect,
		BtnConfirm,
		BtnClose,
		DragItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationEditView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationEditView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals13.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals13.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012a:
					val.GetResult();
					CS_0024_003C_003E8__locals13.BtnConfirm.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals13.OnClickConfirm();
					});
					CS_0024_003C_003E8__locals13.DragOverlayItem = new FormationEditItem
					{
						IsDragOverlay = true
					};
					val2 = CS_0024_003C_003E8__locals13.DragOverlayItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
						return;
					}
					break;
					IL_0096:
					val.GetResult();
					CS_0024_003C_003E8__locals13.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals13.OnClickClose);
					CS_0024_003C_003E8__locals13.BtnConfirm = new ButtonItem();
					val2 = CS_0024_003C_003E8__locals13.BtnConfirm.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_012a;
				}
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestReorderFormation_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationEditView _003C_003E4__this;

		public int formationId;

		public int targetId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationEditView formationEditView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					formationEditView.IsReorderRequesting = true;
					val = FormationNetHandler.ReorderFormationRequest(formationId, targetId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestReorderFormation_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				formationEditView.IsReorderRequesting = false;
				UUIItem? rootItem = formationEditView.RootItem;
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					if (result)
					{
						formationEditView.SelectFormationId = GetReorderedId(formationEditView.SelectFormationId, formationId, targetId);
						formationEditView.SwitchFormationCallback?.Invoke(formationEditView.SelectFormationId);
					}
					formationEditView.DisplayFormationIds = BuildFormationIdList();
					formationEditView.RefreshFormationList();
					formationEditView.RefreshConfirmButton();
				}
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

	private const double DRAG_SHIFT_SMOOTH_TIME = 0.06;

	private const double DRAG_SHIFT_SNAP_DISTANCE = 0.5;

	private const float DRAG_SOURCE_ALPHA = 0f;

	private const double AUTO_SCROLL_EDGE_SIZE = 100.0;

	private const double AUTO_SCROLL_SPEED = 800.0;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? BtnConfirm;

	private GenericScrollViewNew<FormationEditItem, int>? FormationScrollView;

	private int SelectFormationId;

	private bool CanUseSpecialTrailRole = true;

	private Func<int, bool>? SwitchFormationCallback;

	private Action<int>? RenameFormationCallback;

	private Action? CloseCallback;

	private Action? ConfirmCallback;

	private bool IsConfirming;

	private List<int> DisplayFormationIds = new List<int>();

	private bool IsReorderRequesting;

	private FormationEditItem? DragOverlayItem;

	private FormationEditItem? DraggingItem;

	private int DragCurSlot;

	private readonly List<double> DragSlotCenters = new List<double>();

	private double DragContentStartZ;

	private readonly List<double> DragSlotOffsetYs = new List<double>();

	private readonly Dictionary<int, int> DragGridIndexByFormationId = new Dictionary<int, int>();

	private int AutoScrollDir;

	private UUIScrollViewWithScrollbarComponent? ScrollComp;

	private UUILayoutBase? ContentLayout;

	private readonly Vector2D DragPointerPos = Vector2D.Create();

	private double DragPointerWorldZ;

	private double DragOverlayGrabOffsetZ;

	private readonly Vector2D DragTempOffset = Vector2D.Create();

	public bool IsGamePadSort;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickQuickSelect));
		num++;
		span2[num] = (5, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override bool OnCheckIfNeedScene()
	{
		return UiManager.Instance.IsViewOpen(EUiViewName.Formation3DView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__36))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		IFormationEditViewData formationEditViewData = OpenParam as IFormationEditViewData;
		IsConfirming = false;
		SwitchFormationCallback = formationEditViewData?.SwitchFormationCallback;
		RenameFormationCallback = formationEditViewData?.RenameFormationCallback;
		CloseCallback = formationEditViewData?.CloseCallback;
		ConfirmCallback = formationEditViewData?.ConfirmCallback;
		SelectFormationId = formationEditViewData?.InitialFormationId ?? FormationModel.Instance.CurrentFormationId ?? 1;
		bool flag = InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Default;
		CanUseSpecialTrailRole = RoleModel.Instance.CanUseSpecialTrialRole() && !flag;
		ScrollComp = GetScrollViewWithScrollbar(0);
		UUIScrollViewWithScrollbarComponent? scrollComp = ScrollComp;
		Func<FormationEditItem> gridProxyCreateFunction = CreateFormationItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		FormationScrollView = new GenericScrollViewNew<FormationEditItem, int>(scrollComp, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)ScrollComp).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		ContentLayout = (UUILayoutBase?)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
		GetItem(6).SetUIActive(false);
		DisplayFormationIds = BuildFormationIdList();
		RefreshFormationList(hideUntilScrolled: true);
		RefreshConfirmButton();
		RefreshUiBlurBehaviour();
	}

	private FormationEditItem CreateFormationItem()
	{
		return new FormationEditItem
		{
			OnToggleSelect = OnFormationItemSelect,
			OnRenameSuccess = RenameFormationCallback,
			OnDragHandleBegin = OnItemDragBegin,
			OnDragHandleMove = OnItemDragMove,
			OnDragHandleEnd = OnItemDragEnd
		};
	}

	protected override void OnBeforeDestroy()
	{
		if (IsGamePadSort)
		{
			FormationEditSortController.ReleaseInputBlock();
		}
		if (DraggingItem != null || IsGamePadSort)
		{
			UUIScrollViewWithScrollbarComponent? scrollComp = ScrollComp;
			if (scrollComp != null)
			{
				((FScriptDelegate)((ULGUIBehaviour)scrollComp).OnLateUpdate).Unbind();
			}
			UUILayoutBase? contentLayout = ContentLayout;
			if (contentLayout != null)
			{
				((ULGUIBehaviour)contentLayout).SetEnable(true);
			}
			DraggingItem = null;
			IsGamePadSort = false;
		}
	}

	protected override void OnAfterDestroy()
	{
		CloseCallback?.Invoke();
		CloseCallback = null;
		if (IsConfirming)
		{
			ConfirmCallback?.Invoke();
		}
		ConfirmCallback = null;
	}

	private void RefreshFormationList(bool hideUntilScrolled = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<int> formationIdList = DisplayFormationIds;
		UUIItem contentItem = ((UUIScrollViewComponent)ScrollComp).ContentUIItem.Get();
		float contentAlpha = contentItem.GetAlpha();
		if (hideUntilScrolled)
		{
			contentItem.SetAlpha(0f);
		}
		FormationScrollView.RefreshByData(formationIdList, () =>
		{
			int num = formationIdList.IndexOf(SelectFormationId);
			if (num >= 0)
			{
				FormationScrollView.SelectGridProxy(num);
				UUIItem itemByIndex = FormationScrollView.GetItemByIndex(num);
				if (itemByIndex != null)
				{
					FormationScrollView.LateScrollTo(itemByIndex, FinishScroll);
					return;
				}
			}
			FinishScroll();
		});
		void FinishScroll()
		{
			if (hideUntilScrolled)
			{
				contentItem.SetAlpha(contentAlpha);
			}
		}
	}

	private static List<int> BuildFormationIdList()
	{
		List<int> list = new List<int>();
		int maxFormationId = FormationConfig.Instance.GetMaxFormationId();
		for (int i = 1; i <= maxFormationId; i++)
		{
			list.Add(i);
		}
		return list;
	}

	private bool OnFormationItemSelect(int formationId, int gridIndex)
	{
		if (SwitchFormationCallback != null && !SwitchFormationCallback(formationId))
		{
			return false;
		}
		SelectFormationId = formationId;
		FormationScrollView.SelectGridProxy(gridIndex);
		RefreshConfirmButton();
		return true;
	}

	private void OnItemDragBegin(FormationEditItem item, ULGUIPointerEventData? eventData)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (DraggingItem == null && !IsReorderRequesting && eventData != null && FormationScrollView != null && SnapshotDragSlots())
		{
			DragContentStartZ = ((UUIScrollViewComponent)ScrollComp).ContentUIItem.Get().GetUIWorldPosition().Z;
			DraggingItem = item;
			DragCurSlot = item.GridIndex;
			AutoScrollDir = 0;
			UUILayoutBase? contentLayout = ContentLayout;
			if (contentLayout != null)
			{
				((ULGUIBehaviour)contentLayout).SetEnable(false);
			}
			((UUIScrollViewComponent)ScrollComp).StopMovement();
			((UUIScrollViewComponent)ScrollComp).SetCanScroll(false);
			item.GetRootItem().SetAlpha(0f);
			RefreshDragPointerWorldZ(eventData);
			UUIItem? item2 = GetItem(6);
			FVector uIWorldPosition = item2.GetUIWorldPosition();
			FVector uIWorldPosition2 = item.GetRootItem().GetUIWorldPosition();
			DragOverlayGrabOffsetZ = (double)uIWorldPosition2.Z - DragPointerWorldZ;
			FVector val = new FVector(uIWorldPosition2.X, uIWorldPosition.Y, uIWorldPosition2.Z);
			item2.SetUIWorldLocation(ref val);
			DragOverlayItem.Refresh(DisplayFormationIds[DragCurSlot], isSelected: true, DragCurSlot);
			RefreshDragOverlayArrow();
			item2.SetUIActive(true);
			((ULGUIBehaviour)ScrollComp).OnLateUpdate.Bind((Action<float>)OnDragTick);
		}
	}

	private void OnItemDragMove(ULGUIPointerEventData? eventData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (DraggingItem != null && eventData != null)
		{
			RefreshDragPointerWorldZ(eventData);
			UUIItem item = GetItem(6);
			UUIItem val = ((UUIScrollViewComponent)ScrollComp).ContentParentUIItem.Get();
			float num = (val.GetHeight() - item.GetHeight()) / 2f;
			float z = val.GetUIWorldPosition().Z;
			double num2 = MathUtils.Instance.Clamp(DragPointerWorldZ + DragOverlayGrabOffsetZ, (double)(z - num), (double)(z + num));
			DragTempOffset.FromUeVector2D((IVector2D)(object)item.GetAnchorOffset());
			Vector2D dragTempOffset = DragTempOffset;
			dragTempOffset.Y += num2 - (double)item.GetUIWorldPosition().Z;
			item.SetAnchorOffset(DragTempOffset.ToUeVector2D(false));
			RefreshAutoScrollDir();
			ApplyDragTargetSlot();
		}
	}

	private void OnItemDragEnd()
	{
		if (DraggingItem != null && FormationScrollView != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)ScrollComp).OnLateUpdate).Unbind();
			GetItem(6).SetUIActive(false);
			DraggingItem.GetRootItem().SetAlpha(1f);
			DraggingItem = null;
			((UUIScrollViewComponent)ScrollComp).SetCanScroll(true);
			RestoreDragSlotOffsets();
			UUILayoutBase? contentLayout = ContentLayout;
			if (contentLayout != null)
			{
				((ULGUIBehaviour)contentLayout).SetEnable(true);
			}
			RefreshFormationList();
			TryRequestReorder();
		}
	}

	private bool SnapshotDragSlots()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		DragSlotCenters.Clear();
		DragSlotOffsetYs.Clear();
		DragGridIndexByFormationId.Clear();
		for (int i = 0; i < DisplayFormationIds.Count; i++)
		{
			UUIItem itemByIndex = FormationScrollView.GetItemByIndex(i);
			if (itemByIndex == null)
			{
				return false;
			}
			DragSlotCenters.Add(itemByIndex.GetUIWorldPosition().Z);
			DragSlotOffsetYs.Add(itemByIndex.GetAnchorOffset().Y);
			DragGridIndexByFormationId[DisplayFormationIds[i]] = i;
		}
		return true;
	}

	private void RestoreDragSlotOffsets()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < DragSlotOffsetYs.Count; i++)
		{
			UUIItem itemByIndex = FormationScrollView.GetItemByIndex(i);
			if (itemByIndex != null)
			{
				FVector2D anchorOffset = itemByIndex.GetAnchorOffset();
				itemByIndex.SetAnchorOffset(new FVector2D(anchorOffset.X, (float)DragSlotOffsetYs[i]));
			}
		}
	}

	private void TryRequestReorder()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int num = DisplayFormationIds[DragCurSlot];
		int num2 = DragCurSlot + 1;
		if (num != num2)
		{
			RequestReorderFormation(num, num2);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestReorderFormation_003Ed__50))]
	private UniTask RequestReorderFormation(int formationId, int targetId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestReorderFormation_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.formationId = formationId;
		obj.targetId = targetId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestReorderFormation_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int GetReorderedId(int oldId, int fromId, int targetId)
	{
		if (oldId == fromId)
		{
			return targetId;
		}
		if (fromId < targetId && oldId > fromId && oldId <= targetId)
		{
			return oldId - 1;
		}
		if (targetId < fromId && oldId >= targetId && oldId < fromId)
		{
			return oldId + 1;
		}
		return oldId;
	}

	private void ApplyDragTargetSlot()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)((UUIScrollViewComponent)ScrollComp).ContentUIItem.Get().GetUIWorldPosition().Z - DragContentStartZ;
		int num2 = 0;
		double num3 = double.MaxValue;
		for (int i = 0; i < DragSlotCenters.Count; i++)
		{
			double num4 = Math.Abs(DragPointerWorldZ - (DragSlotCenters[i] + num));
			if (num4 < num3)
			{
				num3 = num4;
				num2 = i;
			}
		}
		if (num2 != DragCurSlot)
		{
			int item = DisplayFormationIds[DragCurSlot];
			DisplayFormationIds.RemoveAt(DragCurSlot);
			DisplayFormationIds.Insert(num2, item);
			DragCurSlot = num2;
			RefreshDragOverlayArrow();
		}
	}

	private void RefreshDragOverlayArrow()
	{
		DragOverlayItem?.SetArrowVisible(DragCurSlot > 0, DragCurSlot < DisplayFormationIds.Count - 1);
	}

	private void RefreshDragPointerWorldZ(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(eventData.pointerPosition, DragPointerPos);
		DragPointerWorldZ = DragPointerPos.Y + (double)UiLayer.Instance.UiRootItem.GetUIWorldPosition().Z;
	}

	private void RefreshAutoScrollDir()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AutoScrollDir = 0;
		if (FormationScrollView.IsExpand)
		{
			UUIItem val = ((UUIScrollViewComponent)ScrollComp).ContentParentUIItem.Get();
			float z = val.GetUIWorldPosition().Z;
			float num = val.GetHeight() / 2f;
			if (DragPointerWorldZ > (double)(z + num) - 100.0)
			{
				AutoScrollDir = -1;
			}
			else if (DragPointerWorldZ < (double)(z - num) + 100.0)
			{
				AutoScrollDir = 1;
			}
		}
	}

	private void OnDragTick(float deltaTime)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (DraggingItem == null)
		{
			return;
		}
		UpdateShiftAnimation(deltaTime);
		if (AutoScrollDir != 0)
		{
			float num = ((UUIScrollViewComponent)ScrollComp).ContentUIItem.Get().Height - ((UUIScrollViewComponent)ScrollComp).ContentParentUIItem.Get().Height;
			if (!(num <= 0f))
			{
				((UUIScrollViewComponent)ScrollComp).SetScrollProgressIncrement((float)((double)AutoScrollDir * 800.0 * (double)deltaTime / (double)num));
				ApplyDragTargetSlot();
			}
		}
	}

	private void UpdateShiftAnimation(float deltaTime)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.0 - Math.Exp((double)(0f - deltaTime) / 0.06);
		for (int i = 0; i < DisplayFormationIds.Count; i++)
		{
			if (!DragGridIndexByFormationId.TryGetValue(DisplayFormationIds[i], out var value))
			{
				continue;
			}
			UUIItem itemByIndex = FormationScrollView.GetItemByIndex(value);
			if (itemByIndex != null)
			{
				FVector2D anchorOffset = itemByIndex.GetAnchorOffset();
				double num2 = DragSlotOffsetYs[i];
				double num3 = num2 - (double)anchorOffset.Y;
				if (num3 != 0.0)
				{
					double num4 = ((Math.Abs(num3) < 0.5) ? num2 : ((double)anchorOffset.Y + num3 * num));
					itemByIndex.SetAnchorOffset(new FVector2D(anchorOffset.X, (float)num4));
				}
			}
		}
	}

	public bool CanBeginGamePadSort()
	{
		if (DraggingItem == null && !IsReorderRequesting)
		{
			return FormationScrollView?.GetScrollItemByKey(SelectFormationId) != null;
		}
		return false;
	}

	public void BeginGamePadSort()
	{
		FormationEditItem formationEditItem = FormationScrollView?.GetScrollItemByKey(SelectFormationId);
		if (formationEditItem != null && SnapshotDragSlots())
		{
			IsGamePadSort = true;
			DragCurSlot = formationEditItem.GridIndex;
			UUILayoutBase? contentLayout = ContentLayout;
			if (contentLayout != null)
			{
				((ULGUIBehaviour)contentLayout).SetEnable(false);
			}
			formationEditItem.GetRootItem().SetAlpha(0f);
			DragOverlayItem.Refresh(SelectFormationId, isSelected: true, DragCurSlot);
			RefreshDragOverlayArrow();
			GetItem(6).SetUIActive(true);
			RefreshSortOverlayPos();
			((ULGUIBehaviour)ScrollComp).OnLateUpdate.Bind((Action<float>)OnSortTick);
			UiNavigationNewController.Instance.SetNavigationFocusForView(GetItem(6), checkDirty: false, waitListenerActive: true);
		}
	}

	private void OnSortTick(float deltaTime)
	{
		UpdateShiftAnimation(deltaTime);
		SnapSortGridToCurSlot();
		ScrollToSortSlotIfNeeded();
		RefreshSortOverlayPos();
	}

	public void MoveGamePadSort(int delta)
	{
		if (IsGamePadSort)
		{
			int num = MathUtils.Instance.Clamp(DragCurSlot + delta, 0, DisplayFormationIds.Count - 1);
			if (num != DragCurSlot)
			{
				int item = DisplayFormationIds[DragCurSlot];
				DisplayFormationIds.RemoveAt(DragCurSlot);
				DisplayFormationIds.Insert(num, item);
				DragCurSlot = num;
				RefreshDragOverlayArrow();
				SnapSortGridToCurSlot();
				RefreshSortOverlayPos();
				UiNavigationModel.Instance.RepeatMove();
			}
		}
	}

	public void EndGamePadSort(bool isCancel)
	{
		if (IsGamePadSort)
		{
			IsGamePadSort = false;
			((FScriptDelegate)((ULGUIBehaviour)ScrollComp).OnLateUpdate).Unbind();
			GetItem(6).SetUIActive(false);
			UUIItem? sortGridItem = GetSortGridItem();
			if (sortGridItem != null)
			{
				sortGridItem.SetAlpha(1f);
			}
			RestoreDragSlotOffsets();
			UUILayoutBase? contentLayout = ContentLayout;
			if (contentLayout != null)
			{
				((ULGUIBehaviour)contentLayout).SetEnable(true);
			}
			if (isCancel)
			{
				DisplayFormationIds = BuildFormationIdList();
				RefreshFormationList();
			}
			else
			{
				RefreshFormationList();
				TryRequestReorder();
			}
			UUIItem val = FormationScrollView?.GetScrollItemByKey(SelectFormationId)?.GetRootItem();
			if (val != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
			}
		}
	}

	private void SnapSortGridToCurSlot()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem sortGridItem = GetSortGridItem();
		if (sortGridItem != null)
		{
			FVector2D anchorOffset = sortGridItem.GetAnchorOffset();
			sortGridItem.SetAnchorOffset(new FVector2D(anchorOffset.X, (float)DragSlotOffsetYs[DragCurSlot]));
		}
	}

	private UUIItem? GetSortGridItem()
	{
		if (!DragGridIndexByFormationId.TryGetValue(SelectFormationId, out var value))
		{
			return null;
		}
		return FormationScrollView?.GetItemByIndex(value);
	}

	private void ScrollToSortSlotIfNeeded()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIItem sortGridItem = GetSortGridItem();
		if (sortGridItem != null && (int)FormationScrollView.IsItemInViewport(sortGridItem, 1f) != 0)
		{
			FormationScrollView.ScrollTo(sortGridItem);
		}
	}

	private void RefreshSortOverlayPos()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUIItem sortGridItem = GetSortGridItem();
		if (sortGridItem != null)
		{
			UUIItem? item = GetItem(6);
			FVector uIWorldPosition = sortGridItem.GetUIWorldPosition();
			FVector uIWorldPosition2 = item.GetUIWorldPosition();
			FVector val = new FVector(uIWorldPosition.X, uIWorldPosition2.Y, uIWorldPosition.Z);
			item.SetUIWorldLocation(ref val);
		}
	}

	private void OnClickQuickSelect()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.QuickRoleSelectView))
		{
			return;
		}
		int[] editingRoleIdList = FormationModel.Instance.GetEditingRoleIdList(SelectFormationId);
		List<RoleDataBase> roleDataList = RoleModel.Instance.GetRoleDataList();
		QuickRoleSelectViewData param = new QuickRoleSelectViewData(EFilterSortGroupId.EditFormation, editingRoleIdList, roleDataList)
		{
			OnConfirm = OnQuickSelectConfirm,
			OnHideFinish = OnQuickSelectHideFinish
		};
		UiManager.Instance.OpenView(EUiViewName.QuickRoleSelectView, param, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnQuickSelectConfirm(int[] roleIdList)
	{
		FormationModel instance = FormationModel.Instance;
		for (int i = 0; i < 3; i++)
		{
			int roleId = ((i < roleIdList.Length) ? roleIdList[i] : 0);
			instance.SetEditingRoleId(SelectFormationId, i + 1, roleId, fillEmpty: false);
		}
		(OpenParam as IFormationEditViewData)?.QuickSelectConfirmCallback?.Invoke(SelectFormationId);
		SwitchFormationCallback?.Invoke(SelectFormationId);
		RefreshConfirmButton();
	}

	private void OnQuickSelectHideFinish()
	{
		RefreshFormationList();
	}

	private void OnClickConfirm()
	{
		if (!IsConfirming && IsAllowConfirm())
		{
			IsConfirming = true;
			OnClickClose();
		}
	}

	private void OnClickClose()
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void RefreshConfirmButton()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return;
		}
		FormationModel instance = FormationModel.Instance;
		bool flag = SelectFormationId != instance.CurrentFormationId;
		bool flag2 = flag;
		if (flag2 && !CanUseSpecialTrailRole)
		{
			int[] editingRoleIdList = instance.GetEditingRoleIdList(SelectFormationId);
			bool flag3 = false;
			for (int i = 0; i < editingRoleIdList.Length; i++)
			{
				if (RoleUtils.IsSpecialTrialRole(editingRoleIdList[i]))
				{
					flag3 = true;
					break;
				}
			}
			flag2 = !flag3;
		}
		BtnConfirm.SetEnableClick(flag2);
		BtnConfirm.SetLocalText(flag ? "EditBattleTeamFight" : "EditBattleTeamFighting");
	}

	private bool IsAllowConfirm()
	{
		FormationModel instance = FormationModel.Instance;
		int[] editingRoleIdList = instance.GetEditingRoleIdList(SelectFormationId);
		if (editingRoleIdList.Length == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamNoRole");
			return false;
		}
		bool flag = true;
		for (int i = 0; i < editingRoleIdList.Length; i++)
		{
			if (!instance.IsRoleDead(editingRoleIdList[i]))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditFormationAllDead");
			return false;
		}
		return true;
	}
}
