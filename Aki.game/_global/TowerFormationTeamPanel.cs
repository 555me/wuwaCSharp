using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerFormationTeamPanel : UiPanelBase
{
	private enum EChildType
	{
		TabScroll,
		TabItem,
		RoleScrollItem,
		PresetsTeamItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerFormationTeamPanel _003C_003E4__this;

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
			TowerFormationTeamPanel towerFormationTeamPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = towerFormationTeamPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerFormationTeamPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerFormationTeamPanel CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals17.RoleScrollItem = new TowerFormationRoleScrollItem();
					val2 = CS_0024_003C_003E8__locals17.RoleScrollItem.Init(CS_0024_003C_003E8__locals17.GetItem(2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_008e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011a:
					val.GetResult();
					CS_0024_003C_003E8__locals17.PresetsTeamItem.TeamSelectCallBack = (FormationData formationData) =>
					{
						CS_0024_003C_003E8__locals17.TeamSelectCallBack?.Invoke(formationData);
					};
					CS_0024_003C_003E8__locals17.TabLayout = new GenericLayout<TowerFormationTeamTabItem, string>((UUILayoutBase)(object)CS_0024_003C_003E8__locals17.GetHorizontalLayout(0), CS_0024_003C_003E8__locals17.OnTabProxyCreate);
					val2 = CS_0024_003C_003E8__locals17.TabLayout.RefreshByDataAsync(CS_0024_003C_003E8__locals17.TabTitleList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_008e:
					val.GetResult();
					CS_0024_003C_003E8__locals17.RoleScrollItem.RoleSelectCallBack = (RoleDataBase roleData) =>
					{
						CS_0024_003C_003E8__locals17.RoleSelectCallBack?.Invoke(roleData);
					};
					CS_0024_003C_003E8__locals17.PresetsTeamItem = new TowerFormationPresetsTeamItem();
					val2 = CS_0024_003C_003E8__locals17.PresetsTeamItem.Init(CS_0024_003C_003E8__locals17.GetItem(3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_011a;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals17.TabLayout.SelectGridProxy(0, fireEvent: true);
				CS_0024_003C_003E8__locals17.IsTabInited = true;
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

	private GenericLayout<TowerFormationTeamTabItem, string>? TabLayout;

	private TowerFormationRoleScrollItem? RoleScrollItem;

	private TowerFormationPresetsTeamItem? PresetsTeamItem;

	private readonly List<string> TabTitleList = new List<string> { "GhostShipRoleList_Text", "GhostShipPreTeam_Text" };

	private bool IsTabInited;

	public Action<RoleDataBase>? RoleSelectCallBack;

	public Action<FormationData>? TeamSelectCallBack;

	public Action? TabSwitchCallBack;

	[AsyncStateMachine(typeof(_003CInit_003Ed__9))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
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

	private TowerFormationTeamTabItem OnTabProxyCreate()
	{
		return new TowerFormationTeamTabItem
		{
			OnSelectCallback = OnTabSelect
		};
	}

	private void OnTabSelect(int index)
	{
		bool flag = index == 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			RoleScrollItem?.UpdateRoleListFilter();
		}
		else
		{
			PresetsTeamItem?.Refresh();
		}
		if (IsTabInited)
		{
			TabSwitchCallBack?.Invoke();
		}
	}

	public void RefreshRole(int roleId)
	{
		RoleScrollItem?.RefreshRole(roleId);
	}

	public void RefreshRoleList()
	{
		RoleScrollItem?.UpdateRoleListFilter();
	}

	public void RebuildRoleList()
	{
		RoleScrollItem?.RebuildRoleList();
	}

	public bool IsRoleListStale()
	{
		return RoleScrollItem?.IsRoleListStale() ?? false;
	}

	public void RefreshPresetRoleState()
	{
		PresetsTeamItem?.RefreshRoleSelectState();
	}

	public List<int> GetRoleIdList()
	{
		return RoleScrollItem?.GetRoleIdList() ?? new List<int>();
	}

	protected override void OnBeforeDestroy()
	{
		TabLayout = null;
		RoleScrollItem = null;
		PresetsTeamItem = null;
	}
}
