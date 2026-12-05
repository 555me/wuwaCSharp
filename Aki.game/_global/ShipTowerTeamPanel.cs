using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerTeamPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int ItemTabComponent = 0;

		public const int ScrollBarTeam = 1;

		public const int ScrollBarRole = 2;

		public const int ItemFilter = 3;

		public const int TeamEditButton = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerTeamPanel _003C_003E4__this;

		public ShipTowerStageData data;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerTeamPanel shipTowerTeamPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerTeamPanel.StageData = data;
					UniTask val = shipTowerTeamPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerTeamPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerTeamPanel shipTowerTeamPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerTeamPanel.TabComponent = new TabComponent<ShipTowerTeamTabItem>(shipTowerTeamPanel.GetItem(0), shipTowerTeamPanel.TabItemProxyCreate, shipTowerTeamPanel.ToggleTwoTabCallBack, null);
					RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
					shipTowerTeamPanel.RoleList = new List<RoleDataBase>();
					RoleInstance[] array = roleList;
					foreach (RoleInstance item in array)
					{
						shipTowerTeamPanel.RoleList.Add(item);
					}
					shipTowerTeamPanel.FilterComponent = new FilterSortEntrance<RoleDataBase>(shipTowerTeamPanel.GetItem(3), shipTowerTeamPanel.OnFilterSort);
					List<object> list = new List<object>();
					for (int j = 0; j < shipTowerTeamPanel.RoleList.Count; j++)
					{
						list.Add(shipTowerTeamPanel.RoleList[j]);
					}
					shipTowerTeamPanel.FilterComponent?.UpdateData(EFilterSortGroupId.ShipTower, shipTowerTeamPanel.RoleList);
					shipTowerTeamPanel.RoleScrollView = new GenericScrollViewNew<ShipTowerRoleGrid, RoleDataBase>(shipTowerTeamPanel.GetScrollViewWithScrollbar(2), shipTowerTeamPanel.OnGridProxyCreate);
					shipTowerTeamPanel.TeamScrollView = new GenericScrollViewNew<ShipTowerRoleTeamItem, FormationData>(shipTowerTeamPanel.GetScrollViewWithScrollbar(1), shipTowerTeamPanel.OnTeamGridProxyCreate);
					shipTowerTeamPanel.TeamTabList = ShipTowerModel.Instance.GetTeamTabList();
					UniTask val = shipTowerTeamPanel.TabComponent.RefreshTabItemByLengthAsync(shipTowerTeamPanel.TeamTabList.Count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				shipTowerTeamPanel.TeamTabFinish();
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

	private TabComponent<ShipTowerTeamTabItem>? TabComponent;

	private int CurSelectTabIndex;

	private FilterSortEntrance<RoleDataBase>? FilterComponent;

	private GenericScrollViewNew<ShipTowerRoleGrid, RoleDataBase>? RoleScrollView;

	private GenericScrollViewNew<ShipTowerRoleTeamItem, FormationData>? TeamScrollView;

	private List<RoleDataBase> RoleList = new List<RoleDataBase>();

	private List<FormationData>? TeamList;

	private ShipTowerStageData StageData;

	private List<ShipTowerTeamTab> TeamTabList;

	public Action<RoleDataBase>? RoleSelectCallBack;

	public Action<FormationData>? TeamSelectCallBack;

	private ShipTowerTeamData? CurTeamData;

	public UUIItem? EmptyStateItem;

	public Action? RoleListUpdateCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__15))]
	public UniTask Init(UUIItem item, ShipTowerStageData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnTeamEditClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TeamTabFinish()
	{
		foreach (KeyValuePair<int, ShipTowerTeamTabItem> item in TabComponent.GetTabItemMap())
		{
			int key = item.Key;
			item.Value.UpdateName(TeamTabList[key].Title);
		}
		TabComponent.SelectToggleByIndex(0, bIgnored: true);
	}

	protected override void OnBeforeShow()
	{
		ToggleTwoTabCallBack(CurSelectTabIndex);
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.ShipTowerTeamPanelShown);
	}

	public void UpdateViewAndShow(ShipTowerTeamData teamData)
	{
		CurTeamData = teamData;
		if (GetActive())
		{
			ToggleTwoTabCallBack(CurSelectTabIndex);
		}
		else
		{
			SetActive(visibility: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TabComponent = null;
		FilterComponent = null;
	}

	private ShipTowerTeamTabItem TabItemProxyCreate(UUIItem? item, int? index)
	{
		return new ShipTowerTeamTabItem();
	}

	private void ToggleTwoTabCallBack(int index)
	{
		if (!IsStartOrStarting)
		{
			CurSelectTabIndex = index;
			Log.Instance.Info((ELogModule)260, (ELogAuthor)70, "二级页签点击回调: " + CurSelectTabIndex, default(ReadOnlySpan<(string, object)>));
			switch (CurSelectTabIndex)
			{
			case 0:
				UpdateRoleList();
				break;
			case 1:
				UpdateTeamList();
				break;
			}
		}
	}

	public void UpdateRoleListByMainRoleChange()
	{
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<RoleDataBase> list = new List<RoleDataBase>();
		RoleInstance[] array = roleList;
		foreach (RoleInstance item in array)
		{
			list.Add(item);
		}
		FilterComponent?.UpdateData(EFilterSortGroupId.ShipTower, list);
		if (TeamList != null)
		{
			TeamList = ShipTowerModel.Instance.GetPlayerTeamList();
		}
	}

	private void UpdateRoleList()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetScrollViewWithScrollbar(2)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp.Get().SetUIActive(false);
		FilterComponent?.SetActive(visibility: true);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
		UpdateRoleListFilter();
	}

	public void UpdateRoleListFilter()
	{
		int filterId = FilterConfig.Instance.GetFilterId(EFilterSortGroupId.ShipTower);
		EventSystem.Instance.Emit(EEventName.OnFilterDataUpdate, filterId);
	}

	private void UpdateTeamList()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetScrollViewWithScrollbar(2)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp.Get().SetUIActive(true);
		FilterComponent?.SetActive(visibility: false);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(true);
		TeamList = ShipTowerModel.Instance.GetPlayerTeamList();
		TeamScrollView?.SelectGridProxy();
		OnlyUpdateTeamList();
	}

	public void OnlyUpdateTeamList()
	{
		TeamScrollView?.RefreshByData(TeamList);
		UUIItem? emptyStateItem = EmptyStateItem;
		if (emptyStateItem != null)
		{
			emptyStateItem.SetUIActive(false);
		}
	}

	public void UpdateTeamListByIndex(int index)
	{
		TeamScrollView?.GetScrollItemByIndex(index)?.Refresh(TeamList[index], isSelected: false, index);
	}

	private void OnFilterSort(List<RoleDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		RoleList = dataList;
		RoleScrollView?.RefreshByData(RoleList);
		UUIItem? emptyStateItem = EmptyStateItem;
		if (emptyStateItem != null)
		{
			emptyStateItem.SetUIActive(RoleList.Count <= 0);
		}
		RoleListUpdateCallback?.Invoke();
	}

	private ShipTowerRoleGrid OnGridProxyCreate()
	{
		ShipTowerRoleGrid shipTowerRoleGrid = new ShipTowerRoleGrid();
		shipTowerRoleGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		shipTowerRoleGrid.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return shipTowerRoleGrid;
	}

	private ShipTowerRoleTeamItem OnTeamGridProxyCreate()
	{
		return new ShipTowerRoleTeamItem
		{
			OnClickCallback = TeamSelectCallBack,
			StageData = StageData
		};
	}

	protected void ToggleFunction(MediumItemGridExtendCallback params_)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		RoleDataBase roleDataBase = (RoleDataBase)params_.Data;
		bool flag = (int)params_.State == 1;
		if (flag)
		{
			for (int i = 1; i <= 3; i++)
			{
				int roleIndexInAllTeam = CurTeamData.GetRoleIndexInAllTeam(i);
				if (!roleIndexMap.ContainsKey(roleIndexInAllTeam))
				{
					roleIndexMap[roleIndexInAllTeam] = roleDataBase;
					selectedRoleSet.Add(roleDataBase.GetDataId());
					break;
				}
			}
		}
		else
		{
			int? num = null;
			foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
			{
				if (item.Value == roleDataBase)
				{
					num = item.Key;
					break;
				}
			}
			if (num.HasValue)
			{
				roleIndexMap.Remove(num.Value);
				selectedRoleSet.Remove(roleDataBase.GetDataId());
			}
		}
		int num2 = RoleList.IndexOf(roleDataBase);
		RoleSelectCallBack?.Invoke(roleDataBase);
		RoleScrollView.GetScrollItemByIndex(num2)?.Refresh(roleDataBase, flag, num2);
	}

	protected bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = (RoleDataBase)data;
		if (ShipTowerModel.Instance.IsOtherTeamRoleData(roleDataBase.GetDataId()))
		{
			return true;
		}
		if ((int)state != 0)
		{
			return true;
		}
		if (RoleIsFull())
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			return false;
		}
		return true;
	}

	private bool RoleIsFull()
	{
		for (int i = 1; i <= 3; i++)
		{
			int roleIndexInAllTeam = CurTeamData.GetRoleIndexInAllTeam(i);
			if (!RoleSelectModel.Instance.RoleIndexMap.ContainsKey(roleIndexInAllTeam))
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetRoleIdList()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < RoleList.Count; i++)
		{
			list.Add(RoleList[i].GetDataId());
		}
		return list;
	}

	private void OnTeamEditClick()
	{
		bool flag = false;
		FormationController.Instance.OpenFormationView(flag);
	}

	public void RefreshRole(int roleId)
	{
		int num = RoleList.FindIndex((RoleDataBase roleData) => roleData.GetDataId() == roleId);
		if (num >= 0)
		{
			RoleScrollView.GetScrollItemByIndex(num)?.Refresh(RoleList[num], isSelected: false, num);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem val = (TabComponent?.GetTabItemByIndex(1))?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
