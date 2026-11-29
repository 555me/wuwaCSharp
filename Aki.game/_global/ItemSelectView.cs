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

public class ItemSelectView : UiViewBase
{
	private enum EComponent
	{
		Pad,
		TipsPos,
		Mask,
		ItemTips,
		FilterItem,
		SortItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemSelectView _003C_003E4__this;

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
			ItemSelectView itemSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					itemSelectView.ItemTipsComponentContentComponent = new ItemTipsComponentContentComponent();
					UniTask val = itemSelectView.ItemTipsComponentContentComponent.CreateByActorAsync(((UActorComponent)itemSelectView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private CommonItemSelectView<ItemDataBase>? SelectComponent;

	private ItemTipsComponentContentComponent? ItemTipsComponentContentComponent;

	private SortEntrance<ItemDataBase>? SortEntrance;

	private FilterEntrance<ItemDataBase>? FilterEntrance;

	public ItemSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickMask)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SelectComponent = new CommonItemSelectView<ItemDataBase>(GetItem(0));
		SortEntrance = new SortEntrance<ItemDataBase>(GetItem(5), OnFilterRefresh);
		FilterEntrance = new FilterEntrance<ItemDataBase>(GetItem(4), OnFilterRefresh);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnSelectItemAdd, OnSelectItem);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectItemAdd, (Delegate)new Action<int, int>(OnSelectItem));
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
	}

	protected override void OnBeforeShow()
	{
		CommonItemSelectViewOpenViewData<ItemDataBase> commonItemSelectViewOpenViewData = OpenParam as CommonItemSelectViewOpenViewData<ItemDataBase>;
		SelectComponent.UpdateSelectableComponent(commonItemSelectViewOpenViewData.SelectableComponentType, commonItemSelectViewOpenViewData.ItemDataBaseList, commonItemSelectViewOpenViewData.SelectedDataList, commonItemSelectViewOpenViewData.SelectableComponentData, commonItemSelectViewOpenViewData.ExpData);
		SortEntrance.SetSortToggleState(commonItemSelectViewOpenViewData.InitSortToggleState);
		UpdateFilterComponent(commonItemSelectViewOpenViewData.UseWayId, commonItemSelectViewOpenViewData.ItemDataBaseList);
	}

	private void OnClickMask()
	{
		GetItem(3).SetUIActive(false);
		CloseMe();
	}

	private void OnSelectItem(int itemId, int incId)
	{
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(itemId, incId);
		if (tipsDataById != null)
		{
			ItemTipsComponentContentComponent.Refresh(tipsDataById);
			GetItem(3).SetUIActive(true);
		}
	}

	private void OnFilterRefresh(List<ItemDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		SelectComponent.UpdateByDataList(dataList);
	}

	public void UpdateFilterComponent(EFilterSortGroupId useWayId, List<ItemDataBase> list)
	{
		bool flag = false;
		bool flag2 = false;
		if (useWayId != EFilterSortGroupId.None)
		{
			if (SortConfig.Instance.GetSortId(useWayId) > 0)
			{
				flag = true;
			}
			if (FilterConfig.Instance.GetFilterId(useWayId) > 0)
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
			SortEntrance.UpdateData(useWayId, list);
			int uniqueIdByGroupId = SortEntrance.GetUniqueIdByGroupId(useWayId);
			FilterEntrance.SetSortUniqueId(uniqueIdByGroupId);
		}
		if (flag2)
		{
			FilterEntrance.UpdateData(useWayId, list);
			int uniqueIdByGroupId2 = FilterEntrance.GetUniqueIdByGroupId(useWayId);
			SortEntrance.SetFilterUniqueId(uniqueIdByGroupId2);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SelectComponent.Destroy();
		ItemTipsComponentContentComponent.Destroy();
	}

	private void OnItemFuncValueChange(int uniqueId)
	{
		if (!(OpenParam is CommonItemSelectViewOpenViewData<ItemDataBase> { ItemDataBaseList: not null } commonItemSelectViewOpenViewData))
		{
			return;
		}
		int num = commonItemSelectViewOpenViewData.ItemDataBaseList.FindIndex((ItemDataBase itemData) => itemData.GetUniqueId() == uniqueId);
		if (num < 0)
		{
			return;
		}
		bool isLock = commonItemSelectViewOpenViewData.ItemDataBaseList[num].GetIsLock();
		if ((commonItemSelectViewOpenViewData.SelectedDataList != null) & isLock)
		{
			int num2 = commonItemSelectViewOpenViewData.SelectedDataList.FindIndex((ISelectedData selectData) => selectData.IncId == uniqueId);
			if (num2 >= 0)
			{
				commonItemSelectViewOpenViewData.SelectedDataList.RemoveAt(num2);
			}
		}
		SelectComponent.UpdateSelectableComponent(commonItemSelectViewOpenViewData.SelectableComponentType, commonItemSelectViewOpenViewData.ItemDataBaseList, commonItemSelectViewOpenViewData.SelectedDataList, commonItemSelectViewOpenViewData.SelectableComponentData, commonItemSelectViewOpenViewData.ExpData);
		SelectComponent.RefreshPartByIndex(num);
		SelectComponent.UpdateChangeItemSelectList();
	}
}
