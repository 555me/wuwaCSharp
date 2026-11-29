using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueRoleDynamicContainer : UiPanelBase, IDynamicScrollItem<IWeeklyRogueRoleGroupInfo>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueRoleDynamicContainer _003C_003E4__this;

		public UUIItem actor;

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
			WeeklyRogueRoleDynamicContainer weeklyRogueRoleDynamicContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = weeklyRogueRoleDynamicContainer.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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

	public Action<RoleDataBase>? RefreshRole;

	private GenericLayout<WeeklyRogueRoleGridItem, RoleDataBase>? RoleLayout;

	private IWeeklyRogueRoleGroupInfo Data;

	private List<RoleDataBase> RoleDataList = new List<RoleDataBase>();

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
	}

	public AUIBaseActor GetUsingItem(IWeeklyRogueRoleGroupInfo data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (!data.IsTitleType)
		{
			return (AUIBaseActor)((UActorComponent)GetGridLayout(0)).GetOwner();
		}
		return (AUIBaseActor)((UActorComponent)GetItem(2)).GetOwner();
	}

	public void Update(IWeeklyRogueRoleGroupInfo data, int index)
	{
		Data = data;
		if (data.IsTitleType)
		{
			RefreshTitle(Data);
		}
		else
		{
			RefreshRoleList(Data);
		}
	}

	public void InitData(IWeeklyRogueRoleGroupInfo data)
	{
		Data = data;
	}

	public void Refresh()
	{
		if (Data.IsTitleType)
		{
			RefreshTitle(Data);
		}
		else
		{
			RoleLayout?.RefreshWithoutDataSync();
		}
	}

	public void RefreshRoleByRoleId(int roleId)
	{
		if (Data.IsTitleType || RoleLayout == null)
		{
			return;
		}
		RoleDataBase roleDataBase = Data.DataList?.Find((RoleDataBase role) => role.GetDataId() == roleId);
		if (roleDataBase != null)
		{
			WeeklyRogueRoleGridItem layoutItemByKey = RoleLayout.GetLayoutItemByKey(roleId);
			if (layoutItemByKey != null)
			{
				bool isSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(roleId);
				int gridIndex = Data.DataList.IndexOf(roleDataBase);
				layoutItemByKey.Refresh(roleDataBase, isSelected, gridIndex);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIGridLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetGridLayout(0)).RootUIComp.Get().SetUIActive(false);
	}

	private void RefreshTitle(IWeeklyRogueRoleGroupInfo info)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetGridLayout(0)).RootUIComp.Get().SetUIActive(false);
		IWeeklyRogueRoleGroupTitleInfo titleInfo = info.TitleInfo;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), titleInfo.TitleId);
		GetItem(4).SetUIActive(titleInfo.IsUp);
		if (titleInfo.IsUp)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "WeRougeFormationIntegralMultiplier", new _003C_003Ez__ReadOnlySingleElementList<object>(titleInfo.ScoreRate));
		}
		GetItem(6).SetUIActive(titleInfo.IsEmpty);
		GetItem(2).SetUIActive(true);
	}

	private void RefreshRoleList(IWeeklyRogueRoleGroupInfo info)
	{
		GetItem(2).SetUIActive(false);
		if (RoleLayout == null)
		{
			RoleLayout = new GenericLayout<WeeklyRogueRoleGridItem, RoleDataBase>((UUILayoutBase)(object)GetGridLayout(0), OnCreateRole);
		}
		List<RoleDataBase> newDataList = info.DataList;
		bool flag = newDataList.Count > 0;
		RoleLayout.GetRootUiItem().SetUIActive(flag);
		if (flag)
		{
			RoleLayout.RefreshByData(newDataList, RefreshSelectOn, playGridAnim: true);
		}
		void RefreshSelectOn()
		{
			Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
			HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
			foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
			{
				RoleDataBase value = item.Value;
				int num = RoleDataList.IndexOf(value);
				int num2 = newDataList.IndexOf(value);
				if (num != num2)
				{
					selectedRoleSet.Remove(value.GetDataId());
					RoleLayout.GetLayoutItemByKey(value.GetDataId())?.OnDeselected(fireEvent: false);
				}
			}
			foreach (KeyValuePair<int, RoleDataBase> item2 in roleIndexMap)
			{
				RoleDataBase value2 = item2.Value;
				selectedRoleSet.Add(value2.GetDataId());
				RoleLayout.GetLayoutItemByKey(value2.GetDataId())?.OnForceSelected(bSelected: true);
			}
			RoleDataList = new List<RoleDataBase>(newDataList);
		}
	}

	private WeeklyRogueRoleGridItem OnCreateRole()
	{
		WeeklyRogueRoleGridItem weeklyRogueRoleGridItem = new WeeklyRogueRoleGridItem();
		weeklyRogueRoleGridItem.BindOnExtendToggleStateChanged(ToggleFunction);
		weeklyRogueRoleGridItem.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return weeklyRogueRoleGridItem;
	}

	protected void ToggleFunction(MediumItemGridExtendCallback @params)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		RoleDataBase roleDataBase = (RoleDataBase)@params.Data;
		if ((int)@params.State == 0)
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
		else if ((int)@params.State == 1)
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
		RoleLayout?.RefreshWithoutDataSync();
		RefreshRole?.Invoke(roleDataBase);
	}

	protected bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (((RoleDataBase)data).IsTrialRole())
		{
			return false;
		}
		if ((int)state != 0)
		{
			return true;
		}
		if (RoleSelectModel.Instance.RoleIndexMap.Count >= 3)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			return false;
		}
		return true;
	}
}
