using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryInteractController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryInteractController _003C_003E4__this;

		public UUIItem attachPanel;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryInteractController honamiStoryInteractController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					honamiStoryInteractController.AttachPanel = attachPanel;
					honamiStoryInteractController.DragItem = new HonamiStoryGridItemBase(needItem: false);
					honamiStoryInteractController.DragItem.SetIsForDrag(value: true);
					list.Add(honamiStoryInteractController.DragItem.CreateByResourceIdAsync("UiItem_HonamiStoryGrid", honamiStoryInteractController.AttachPanel));
					honamiStoryInteractController.HoverGridUiItem = new UiPanelBase();
					honamiStoryInteractController.HoverItemUiItem = new UiPanelBase();
					honamiStoryInteractController.SelectedItemUiItem = new UiPanelBase();
					list.Add(honamiStoryInteractController.HoverGridUiItem.CreateByResourceIdAsync("UiItem_HonamiStoryGridState", honamiStoryInteractController.AttachPanel));
					list.Add(honamiStoryInteractController.HoverItemUiItem.CreateByResourceIdAsync("UiItem_HonamiStoryItemState", honamiStoryInteractController.AttachPanel));
					list.Add(honamiStoryInteractController.SelectedItemUiItem.CreateByResourceIdAsync("UiItem_HonamiStoryItemState", honamiStoryInteractController.AttachPanel));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__12>(ref val2, ref this);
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
				honamiStoryInteractController.DragItem.SetUiActive(visibility: false);
				honamiStoryInteractController.HoverGridUiItem.SetUiActive(visibility: false);
				honamiStoryInteractController.HoverItemUiItem.SetUiActive(visibility: false);
				honamiStoryInteractController.SelectedItemUiItem.SetUiActive(visibility: false);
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

	private UUIItem AttachPanel;

	private HonamiStoryGridItemBase DragItem;

	private UiPanelBase HoverGridUiItem;

	private UiPanelBase HoverItemUiItem;

	private UiPanelBase SelectedItemUiItem;

	private int SelectedIncId = -1;

	private HonamiStoryItemGridItem? SelectedItem;

	public List<HonamiStoryBackpackPanelBase> PanelBaseList = new List<HonamiStoryBackpackPanelBase>();

	public HonamiStoryBackpackView? BackpackView;

	public HonamiStoryPickUpBackpackView? PickUpBackpackView;

	public bool IsSellDragging;

	private readonly HonamiStoryInteractOperateAgent OperateAgent = new HonamiStoryInteractOperateAgent();

	[AsyncStateMachine(typeof(_003CInit_003Ed__12))]
	public UniTask Init(UUIItem attachPanel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.attachPanel = attachPanel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnBeforeShow()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DragItem.GetRootItem().SetPivot(new FVector2D(0.5f, 0.5f));
		DragItem.GetOriginalItem().SetUIParent(AttachPanel, false);
	}

	public void RegisterPanel(HonamiStoryBackpackPanelBase panel)
	{
		PanelBaseList.Add(panel);
	}

	public void RegisterBackpackView(HonamiStoryBackpackView view)
	{
		BackpackView = view;
	}

	public void RegisterPickUpView(HonamiStoryPickUpBackpackView view)
	{
		PickUpBackpackView = view;
	}

	public void ClearPanel()
	{
		PanelBaseList = new List<HonamiStoryBackpackPanelBase>();
	}

	public void RefreshDragItem(HonamiStoryInteractOperateAgent agent, bool isDragCross)
	{
		HonamiStoryItemDataBase operateData = agent.OperateData;
		HonamiStoryItemDataBase data = DragItem.GetData();
		bool? flag = data?.GetIsDragCross();
		if (operateData != data || isDragCross != flag)
		{
			operateData.SetIsDragCross(isDragCross);
			DragItem.Refresh(operateData, -1);
			float width = (isDragCross ? agent.BaseHeight : agent.BaseWidth);
			float height = (isDragCross ? agent.BaseWidth : agent.BaseHeight);
			UUIItem? rootItem = DragItem.GetRootItem();
			rootItem.SetWidth(width);
			rootItem.SetHeight(height);
		}
	}

	public void SetDragItemPositionByItem(HonamiStoryGridItemBase item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FVector dragItemLocation = ((USceneComponent)item.GetRootItem()).K2_GetComponentLocation();
		SetDragItemLocation(dragItemLocation);
	}

	public void SetDragItemLocation(FVector location)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItemDataBase? data = DragItem.GetData();
		bool isDragCross = data.GetIsDragCross();
		bool flag = HonamiStoryUtil.IsMobileView();
		int num = (flag ? 134 : 86);
		int num2 = (flag ? 134 : 86);
		int num3 = data.GetBaseGridWidth(isDragCross) * num;
		int num4 = data.GetBaseGridHeight(isDragCross) * num2;
		location.X -= (float)(num3 / 2);
		location.Z += (float)(num4 / 2);
		FHitResult val = new FHitResult();
		((USceneComponent)DragItem.GetRootItem()).K2_SetWorldLocation(location, false, ref val, false);
	}

	public UUIItem GetDragTipsRoot()
	{
		return DragItem.GetItemGridItem().GetTipsRoot();
	}

	public FVector GetDragItemLocation()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FTransform val = ((USceneComponent)DragItem.GetRootItem()).K2_GetComponentToWorld();
		return val.GetLocation();
	}

	public int GetDragItemIncId()
	{
		return DragItem.GetIncId();
	}

	public bool DragBegin(HonamiStoryBackpackPanelBase backpackPanel, HonamiStoryGridItemBase item)
	{
		OperateAgent.Clear();
		OperateAgent.BaseWidth = 0f;
		OperateAgent.BaseHeight = 0f;
		OperateAgent.StartOperateBackpack = backpackPanel;
		OperateAgent.OperateData = item.GetData();
		RefreshDragItem(OperateAgent, isDragCross: false);
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == 4)
			{
				panelBase.OnDragBegin(null, item);
				break;
			}
		}
		if (BackpackView != null)
		{
			BackpackView.OnDragBegin();
		}
		if (PickUpBackpackView != null)
		{
			PickUpBackpackView.OnDragBegin();
		}
		return true;
	}

	public void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null)
		{
			return;
		}
		bool flag = DragItem.IsUiActiveInHierarchy();
		DragItem.SetUiActive(visibility: true);
		if (!flag && HonamiStoryUtil.IsMobileView())
		{
			DragItem.PlayMoveItemSeq();
		}
		SetDragItemLocation(eventData.GetWorldPointInPlane());
		HonamiStoryBackpackPanelBase honamiStoryBackpackPanelBase = null;
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.CheckDragItemInViewport(eventData))
			{
				if (!HonamiStoryUtil.IsMobileView())
				{
					honamiStoryBackpackPanelBase = panelBase;
					break;
				}
				if (panelBase.GetBackpackType() != 3)
				{
					honamiStoryBackpackPanelBase = panelBase;
					break;
				}
				honamiStoryBackpackPanelBase = panelBase;
			}
		}
		if (honamiStoryBackpackPanelBase == null)
		{
			OperateAgent.TargetOperateBackpack?.OnHoverEnd();
			OperateAgent.TargetOperateBackpack = null;
			OperateAgent.TargetPosition = -1;
		}
		else if (OperateAgent.TargetOperateBackpack != honamiStoryBackpackPanelBase)
		{
			OperateAgent.TargetOperateBackpack?.OnHoverEnd();
			OperateAgent.TargetOperateBackpack = honamiStoryBackpackPanelBase;
			OperateAgent.TargetOperateBackpack?.OnHover(eventData, OperateAgent);
		}
		else
		{
			OperateAgent.TargetOperateBackpack.OnHover(eventData, OperateAgent);
		}
	}

	public void DragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		DragItem.SetUiActive(visibility: false);
		ExecuteOperate(eventData, item);
		if (OperateAgent.TargetOperateBackpack != null)
		{
			OperateAgent.TargetOperateBackpack.OnHoverEnd();
		}
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == 4)
			{
				panelBase.OnDragEnd(null, item);
				break;
			}
		}
		if (BackpackView != null)
		{
			BackpackView.OnDragEnd();
		}
		if (PickUpBackpackView != null)
		{
			PickUpBackpackView.OnDragEnd();
		}
	}

	private void ExecuteOperate(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null)
		{
			return;
		}
		if (OperateAgent.TargetOperateBackpack == null || OperateAgent.StartOperateBackpack == null)
		{
			HonamiStoryItemDataBase operateData = OperateAgent.OperateData;
			operateData?.SetIsDragCross(operateData.GetIsCross());
		}
		else
		{
			if (item.GetIsUseCancel())
			{
				return;
			}
			List<HonamiStoryBagUpdateContext> list = new List<HonamiStoryBagUpdateContext>();
			if (OperateAgent.TargetOperateBackpack.GetBackpackType() == 4)
			{
				if (OperateAgent.OperateData.IsLock())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_TryDiscardLockItem");
					return;
				}
				if (!HonamiStoryModel.Instance.GetBackpackLogic().IsBackpackView())
				{
					int num;
					switch (OperateAgent.StartOperateBackpack.GetBackpackType())
					{
					case 2:
						return;
					default:
						num = 2;
						break;
					case 3:
						num = 4;
						break;
					}
					EHonamiStoryBackpack curBackpack = (EHonamiStoryBackpack)num;
					HonamiStoryModel.Instance.SetItemIntoBag(OperateAgent.OperateData, curBackpack, EHonamiStoryBackpack.PickUpBox);
				}
				else
				{
					HashSet<HonamiStoryItemDataBase> exchangeItemSet = OperateAgent.TargetOperateBackpack.GetExchangeItemSet(eventData, OperateAgent.OperateData);
					if (exchangeItemSet == null)
					{
						return;
					}
					HonamiStoryBagUpdateContext updateInfoInSendBackpack = OperateAgent.StartOperateBackpack.GetUpdateInfoInSendBackpack(eventData, OperateAgent.OperateData, exchangeItemSet);
					if (updateInfoInSendBackpack == null)
					{
						return;
					}
					HonamiStoryController.Instance.SendHonamiStoryDiscardItemRequest(updateInfoInSendBackpack);
				}
				AudioSystem.Instance.PostEvent("play_ui_honamistory_backpack_discard");
				return;
			}
			if (OperateAgent.TargetOperateBackpack == OperateAgent.StartOperateBackpack)
			{
				HonamiStoryBagUpdateContext updateInfoInSameBackpack = OperateAgent.TargetOperateBackpack.GetUpdateInfoInSameBackpack(eventData, OperateAgent.OperateData);
				if (updateInfoInSameBackpack == null)
				{
					return;
				}
				list.Add(updateInfoInSameBackpack);
			}
			else
			{
				HashSet<HonamiStoryItemDataBase> exchangeItemSet2 = OperateAgent.TargetOperateBackpack.GetExchangeItemSet(eventData, OperateAgent.OperateData);
				if (exchangeItemSet2 == null)
				{
					return;
				}
				if (OperateAgent.StartOperateBackpack.GetBackpackType() == 0 && exchangeItemSet2.Count > 0)
				{
					int capacity = HonamiStoryModel.Instance.GetBackPackData(1).GetCapacity();
					if (OperateAgent.OperateData.GetPosition() >= capacity)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoSpaceForQuickAll");
						return;
					}
				}
				if (!CheckOperateOnPickUpValid(exchangeItemSet2))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_TryDiscardLockItem");
					return;
				}
				HonamiStoryBagUpdateContext updateInfoInReceiveBackpack = OperateAgent.TargetOperateBackpack.GetUpdateInfoInReceiveBackpack(eventData, OperateAgent.OperateData, exchangeItemSet2);
				if (updateInfoInReceiveBackpack == null)
				{
					return;
				}
				list.Add(updateInfoInReceiveBackpack);
				HonamiStoryBagUpdateContext updateInfoInSendBackpack2 = OperateAgent.StartOperateBackpack.GetUpdateInfoInSendBackpack(eventData, OperateAgent.OperateData, exchangeItemSet2);
				if (updateInfoInSendBackpack2 == null)
				{
					return;
				}
				list.Add(updateInfoInSendBackpack2);
			}
			HonamiStoryController.Instance.SendHonamiStoryBagOperateRequest(list);
		}
	}

	private bool CheckOperateOnPickUpValid(HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		bool flag = OperateAgent.StartOperateBackpack.GetBackpackType() == 2;
		bool flag2 = OperateAgent.TargetOperateBackpack.GetBackpackType() == 2;
		if (!flag && !flag2)
		{
			return true;
		}
		if (flag2)
		{
			if (OperateAgent.OperateData.IsLock())
			{
				return false;
			}
			HonamiStoryModel.Instance.ShowDiscardTips(OperateAgent.OperateData);
		}
		else
		{
			foreach (HonamiStoryItemDataBase item in exchangeItemSet)
			{
				if (item.IsLock())
				{
					return false;
				}
			}
		}
		return true;
	}

	public void OnHoverItem(bool isEmptyGrid, UUIItem attachParent)
	{
		if (!HonamiStoryUtil.IsMobileView() && (SelectedItem == null || attachParent != SelectedItem.GetPanelForHover()))
		{
			if (isEmptyGrid)
			{
				HoverGridUiItem.GetOriginalItem().SetUIParent(attachParent, false);
			}
			else
			{
				HoverItemUiItem.GetOriginalItem().SetUIParent(attachParent, false);
			}
			HoverGridUiItem.SetUiActive(isEmptyGrid);
			HoverItemUiItem.SetUiActive(!isEmptyGrid);
		}
	}

	public void OnUnHover()
	{
		if (!HonamiStoryUtil.IsMobileView())
		{
			HoverGridUiItem.SetUiActive(visibility: false);
			HoverItemUiItem.SetUiActive(visibility: false);
		}
	}

	public void OnClickedItem(bool isSelected, int incId, HonamiStoryItemGridItem? attachParent)
	{
		SelectedIncId = incId;
		SelectedItemUiItem.SetUiActive(isSelected);
		SelectedItem = attachParent;
		if (isSelected && attachParent != null)
		{
			SelectedItemUiItem.GetOriginalItem().SetUIParent(attachParent.GetPanelForHover(), false);
		}
	}

	public void RefreshSelectedUiItem()
	{
		if (SelectedItem == null || !SelectedItem.IsUiActiveInHierarchy() || SelectedIncId <= 0)
		{
			SelectedItemUiItem.SetUiActive(visibility: false);
			return;
		}
		HonamiStoryItemDataBase data = SelectedItem.GetData();
		if (data == null)
		{
			SelectedItemUiItem.SetUiActive(visibility: false);
		}
		else
		{
			SelectedItemUiItem.SetUiActive(data.GetIncId() == SelectedIncId);
		}
	}
}
