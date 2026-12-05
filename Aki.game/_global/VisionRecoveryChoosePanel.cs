using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRecoveryChoosePanel<T> : UiPanelBase where T : ItemDataBase
{
	private enum EComponent
	{
		Pad = 0,
		TipsPos = 1,
		Mask = 2,
		ItemTips = 3,
		FilterItem = 4,
		SortItem = 5,
		CloseBtn = 6,
		SelectAllToggle = 7,
		BtnPhantomManage = 9
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRecoveryChoosePanel<T> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRecoveryChoosePanel<T> visionRecoveryChoosePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRecoveryChoosePanel.TipsComponent = new ItemTipsComponentContentComponent();
					UniTask val = visionRecoveryChoosePanel.TipsComponent.CreateByActorAsync(((UActorComponent)visionRecoveryChoosePanel.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	public UiBehaviorLevelSequence? UiViewSequence;

	private CommonItemSelectView<T>? SelectComponent;

	private ItemTipsComponentContentComponent? TipsComponent;

	private SortEntrance<T>? SortEntrance;

	private FilterEntrance<T>? FilterEntrance;

	private Action? OnClickCloseCallBack;

	private Action<List<T>>? OnFilterSortRefreshCallBack;

	private Action<EToggleState>? OnClickSelectAllToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIExtendToggle)),
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickMask)),
			(6, new Action(OnClickCloseBtn)),
			(7, new Action<EToggleState>(OnClickSelectAllToggle)),
			(9, new Action(OnClickManageBtn))
		};
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	[AsyncStateMachine(typeof(VisionRecoveryChoosePanel<>._003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetButtonUiActive(9, value: true);
		SelectComponent = new CommonItemSelectView<T>(GetItem(0));
		SortEntrance = new SortEntrance<T>(GetItem(5), OnFilterRefresh);
		FilterEntrance = new FilterEntrance<T>(GetItem(4), OnFilterRefresh);
	}

	protected override void OnAfterShow()
	{
		OnAddEventListener();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnSelectItemAdd, OnSelectItem);
	}

	public void RefreshUi(CommonItemSelectViewOpenViewData<T> data)
	{
		SelectComponent.UpdateSelectableComponent(data.SelectableComponentType, data.ItemDataBaseList, data.SelectedDataList, data.SelectableComponentData, data.ExpData);
		SortEntrance.SetSortToggleState(data.InitSortToggleState);
		UpdateFilterComponent(data.UseWayId, data.ItemDataBaseList);
		if (data.SelectedDataList.Count <= 0)
		{
			GetExtendToggle(7).SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public void UpdateFilterComponent(EFilterSortGroupId useWayId, List<T> list)
	{
		bool flag = false;
		bool flag2 = false;
		if (useWayId != EFilterSortGroupId.None)
		{
			int? num = SortConfig.Instance.GetSortId(useWayId);
			if (num.HasValue && num > 0)
			{
				flag = true;
			}
			int? num2 = FilterConfig.Instance.GetFilterId(useWayId);
			if (num2.HasValue && num2 > 0)
			{
				flag2 = true;
			}
		}
		SortEntrance.GetRootItem().SetUIActive(flag);
		FilterEntrance.GetRootItem().SetUIActive(flag2);
		if (!flag && !flag2)
		{
			SelectComponent.UpdateByDataList(list);
			return;
		}
		if (flag)
		{
			int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(useWayId);
			SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
			SortEntrance.UpdateData(useWayId, list);
			int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(useWayId);
			FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
		}
		if (flag2)
		{
			int uniqueIdByGroupId3 = SortEntrance.GetUniqueIdByGroupId(useWayId);
			FilterEntrance.SetSortUniqueId(uniqueIdByGroupId3);
			FilterEntrance.UpdateData(useWayId, list);
			int uniqueIdByGroupId4 = FilterEntrance.GetUniqueIdByGroupId(useWayId);
			SortEntrance.SetFilterUniqueId(uniqueIdByGroupId4);
		}
	}

	public void SetAllSelectToggleVisible(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(7)).RootUIComp.Get().SetUIActive(state);
	}

	public void UpdatePartByIndex(int index)
	{
		SelectComponent.RefreshPartByIndex(index);
	}

	public void BindClickCloseCallBack(Action callback)
	{
		OnClickCloseCallBack = callback;
	}

	public void BindClickSelectAllToggleCallback(Action<EToggleState> callback)
	{
		OnClickSelectAllToggleCallBack = callback;
	}

	public void BindFilterSortRefresh(Action<List<T>> callback)
	{
		OnFilterSortRefreshCallBack = callback;
	}

	public void ShowTipsComponent(ItemTipsData data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TipsComponent.Refresh(data);
		GetItem(3).SetUIActive(true);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(true);
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectItemAdd, (Delegate)new Action<int, int>(OnSelectItem));
	}

	protected override void OnBeforeDestroy()
	{
		SelectComponent.Destroy();
		TipsComponent.Destroy();
	}

	protected void OnClickMask()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(false);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
	}

	protected void OnClickCloseBtn()
	{
		if (OnClickCloseCallBack != null)
		{
			OnClickCloseCallBack();
		}
		else
		{
			SetActive(visibility: false);
		}
	}

	protected void OnClickSelectAllToggle(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (OnClickSelectAllToggleCallBack != null)
		{
			OnClickSelectAllToggleCallBack(state);
		}
	}

	private void OnSelectItem(int itemId, int incId)
	{
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(itemId, incId);
		if (tipsDataById is TipsVisionData tipsVisionData)
		{
			int selectedCount = 0;
			foreach (ISelectedData currentSelectedDatum in SelectComponent.GetCurrentSelectedData())
			{
				if (currentSelectedDatum.IncId == incId)
				{
					selectedCount = currentSelectedDatum.SelectedCount;
					break;
				}
			}
			tipsVisionData.SelectedCount = selectedCount;
		}
		ShowTipsComponent(tipsDataById);
	}

	private void OnFilterRefresh(List<T> list, bool _1, EFilterSortType _2)
	{
		SelectComponent.UpdateByDataList(list);
		TipsComponent.SetActive(visibility: false);
		if (OnFilterSortRefreshCallBack != null)
		{
			OnFilterSortRefreshCallBack(list);
		}
	}

	private void OnClickManageBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomManageView);
	}

	public UUIItem GetFilterToggleItem()
	{
		return FilterEntrance.GetFilterToggleItem();
	}
}
