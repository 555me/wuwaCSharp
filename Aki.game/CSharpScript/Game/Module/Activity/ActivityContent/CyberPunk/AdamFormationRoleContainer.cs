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

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamFormationRoleContainer : UiPanelBase, IDynamicScrollItem<AdamFormationRoleGroupInfo>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamFormationRoleContainer _003C_003E4__this;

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
			AdamFormationRoleContainer adamFormationRoleContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = adamFormationRoleContainer.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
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

	public Action<RoleDataBase>? RefreshRole;

	public IReadOnlySet<int>? RecommendedRoleIdSet;

	private GenericLayout<WeeklyRogueRoleGridItem, RoleDataBase>? RoleLayout;

	private AdamFormationRoleGroupInfo Data;

	private RoleDataBase[] RoleDataList = Array.Empty<RoleDataBase>();

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
	}

	public AUIBaseActor? GetUsingItem(AdamFormationRoleGroupInfo data)
	{
		if (data.IsTitleType)
		{
			UUIItem? item = GetItem(2);
			AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
			return (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null);
		}
		UUIGridLayout? gridLayout = GetGridLayout(0);
		AActor obj2 = ((gridLayout != null) ? ((UActorComponent)gridLayout).GetOwner() : null);
		return (AUIBaseActor?)(object)((obj2 is AUIBaseActor) ? obj2 : null);
	}

	public void Update(AdamFormationRoleGroupInfo data, int index)
	{
		Data = data;
		if (data.IsTitleType)
		{
			RefreshTitle();
		}
		else
		{
			RefreshRoleList();
		}
	}

	public void InitData(AdamFormationRoleGroupInfo data)
	{
		Data = data;
	}

	public void Refresh()
	{
		if (Data.IsTitleType)
		{
			RefreshTitle();
		}
		else
		{
			RoleLayout?.RefreshWithoutDataSync();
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
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetGridLayout(0)).RootUIComp.Get().SetUIActive(false);
	}

	private void RefreshTitle()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetGridLayout(0)).RootUIComp.Get().SetUIActive(false);
		AdamFormationRoleGroupTitleInfo titleInfo = Data.TitleInfo;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), titleInfo.TitleTextId);
		GetItem(4).SetUIActive(titleInfo.IsEmpty);
		GetItem(2).SetUIActive(true);
	}

	private void RefreshRoleList()
	{
		GetItem(2).SetUIActive(false);
		if (RoleLayout == null)
		{
			RoleLayout = new GenericLayout<WeeklyRogueRoleGridItem, RoleDataBase>((UUILayoutBase)(object)GetGridLayout(0), OnCreateRole);
		}
		RoleDataBase[] newDataList = Data.DataList ?? Array.Empty<RoleDataBase>();
		Action callBack = () =>
		{
			Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
			foreach (RoleDataBase value in roleIndexMap.Values)
			{
				int num = Array.IndexOf(RoleDataList, value);
				int num2 = Array.IndexOf(newDataList, value);
				if (num != num2)
				{
					RoleSelectModel.Instance.SelectedRoleSet.Remove(value.GetDataId());
					RoleLayout.GetLayoutItemByKey(value.GetDataId())?.OnDeselected(fireEvent: false);
				}
			}
			foreach (RoleDataBase value2 in roleIndexMap.Values)
			{
				RoleSelectModel.Instance.SelectedRoleSet.Add(value2.GetDataId());
				RoleLayout.GetLayoutItemByKey(value2.GetDataId())?.OnForceSelected(bSelected: true);
			}
			RoleDataList = newDataList;
		};
		bool flag = newDataList.Length != 0;
		RoleLayout.GetRootUiItem().SetUIActive(flag);
		if (flag)
		{
			RoleLayout.RefreshByData(new List<RoleDataBase>(newDataList), callBack, playGridAnim: true);
		}
	}

	private AdamFormationRoleGridItem OnCreateRole()
	{
		AdamFormationRoleGridItem adamFormationRoleGridItem = new AdamFormationRoleGridItem();
		adamFormationRoleGridItem.BindOnExtendToggleStateChanged(ToggleFunction);
		adamFormationRoleGridItem.BindOnCanExecuteChange(CanExecuteChangeFunction);
		adamFormationRoleGridItem.RecommendedRoleIdSet = RecommendedRoleIdSet;
		return adamFormationRoleGridItem;
	}

	protected void ToggleFunction(MediumItemGridExtendCallback param)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		if (!(param.Data is RoleDataBase roleDataBase))
		{
			return;
		}
		if ((int)param.State == 0)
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
		else if ((int)param.State == 1)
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

	protected bool CanExecuteChangeFunction(object? data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			return true;
		}
		if (RoleSelectModel.Instance.RoleIndexMap.Count >= 3)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			return false;
		}
		if (!(data is RoleDataBase roleDataBase))
		{
			return true;
		}
		int roleId = roleDataBase.GetRoleId();
		foreach (RoleDataBase value in RoleSelectModel.Instance.RoleIndexMap.Values)
		{
			if (value.GetRoleId() == roleId)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_SameRole_Text");
				return false;
			}
		}
		return true;
	}
}
