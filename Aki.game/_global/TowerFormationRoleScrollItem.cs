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

public class TowerFormationRoleScrollItem : UiPanelBase
{
	private enum EChildType
	{
		RoleScroll,
		FilterItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerFormationRoleScrollItem _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerFormationRoleScrollItem towerFormationRoleScrollItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = towerFormationRoleScrollItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__5>(ref val2, ref this);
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

	private FilterSortEntrance<RoleDataBase>? FilterComponent;

	private GenericScrollViewNew<TowerFormationRoleGrid, RoleDataBase>? RoleScrollView;

	private List<RoleDataBase> RoleList = new List<RoleDataBase>();

	public Action<RoleDataBase>? RoleSelectCallBack;

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		RoleList = new List<RoleDataBase>(RoleModel.Instance.GetRoleList());
		RoleScrollView = new GenericScrollViewNew<TowerFormationRoleGrid, RoleDataBase>(GetScrollViewWithScrollbar(0), OnGridProxyCreate);
		FilterComponent = new FilterSortEntrance<RoleDataBase>(GetItem(1), OnFilterSort);
		FilterComponent?.UpdateData(EFilterSortGroupId.TowerFormation, RoleList);
	}

	public void RebuildRoleList()
	{
		RoleList = new List<RoleDataBase>(RoleModel.Instance.GetRoleList());
		FilterComponent?.UpdateData(EFilterSortGroupId.TowerFormation, RoleList);
	}

	public bool IsRoleListStale()
	{
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		if (roleList.Length != RoleList.Count)
		{
			return true;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (RoleDataBase role in RoleList)
		{
			hashSet.Add(role.GetDataId());
		}
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (!hashSet.Contains(roleInstance.GetDataId()))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateRoleListFilter()
	{
		int filterId = FilterConfig.Instance.GetFilterId(EFilterSortGroupId.TowerFormation);
		if (filterId > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnFilterDataUpdate, filterId);
			return;
		}
		RoleList = SortSelectedFirst(RoleList);
		RoleScrollView?.RefreshByData(RoleList);
	}

	private void OnFilterSort(List<RoleDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		RoleList = SortSelectedFirst(dataList);
		RoleScrollView?.RefreshByData(RoleList);
	}

	private List<RoleDataBase> SortSelectedFirst(List<RoleDataBase> list)
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		Dictionary<int, int> slotOfRole = new Dictionary<int, int>();
		foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
		{
			slotOfRole[item.Value.GetDataId()] = item.Key;
		}
		TowerModel instance = TowerModel.Instance;
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		List<RoleDataBase> list3 = new List<RoleDataBase>();
		List<RoleDataBase> list4 = new List<RoleDataBase>();
		foreach (RoleDataBase item2 in list)
		{
			if (slotOfRole.ContainsKey(item2.GetDataId()))
			{
				list2.Add(item2);
			}
			else if (instance.IsRoleCostEnough(item2.GetDataId()))
			{
				list3.Add(item2);
			}
			else
			{
				list4.Add(item2);
			}
		}
		list2.Sort((RoleDataBase a, RoleDataBase b) => slotOfRole[a.GetDataId()] - slotOfRole[b.GetDataId()]);
		list2.AddRange(list3);
		list2.AddRange(list4);
		return list2;
	}

	private TowerFormationRoleGrid OnGridProxyCreate()
	{
		TowerFormationRoleGrid towerFormationRoleGrid = new TowerFormationRoleGrid();
		towerFormationRoleGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		towerFormationRoleGrid.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return towerFormationRoleGrid;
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
				if (!roleIndexMap.ContainsKey(i))
				{
					roleIndexMap[i] = roleDataBase;
					selectedRoleSet.Add(roleDataBase.GetDataId());
					break;
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
			{
				if (item.Value == roleDataBase)
				{
					roleIndexMap.Remove(item.Key);
					selectedRoleSet.Remove(roleDataBase.GetDataId());
					break;
				}
			}
		}
		int num = RoleList.IndexOf(roleDataBase);
		RoleSelectCallBack?.Invoke(roleDataBase);
		RoleScrollView.GetScrollItemByIndex(num)?.Refresh(roleDataBase, flag, num);
	}

	protected bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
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
			if (!RoleSelectModel.Instance.RoleIndexMap.ContainsKey(i))
			{
				return false;
			}
		}
		return true;
	}

	public void RefreshRole(int roleId)
	{
		int num = RoleList.FindIndex((RoleDataBase roleData) => roleData.GetDataId() == roleId);
		if (num >= 0)
		{
			RoleScrollView.GetScrollItemByIndex(num)?.Refresh(RoleList[num], isSelected: false, num);
		}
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

	protected override void OnBeforeDestroy()
	{
		FilterComponent = null;
		RoleScrollView = null;
	}
}
