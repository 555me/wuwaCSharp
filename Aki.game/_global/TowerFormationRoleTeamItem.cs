using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerFormationRoleTeamItem : GridProxyAbstract<FormationData>
{
	private static class EChildType
	{
		public const int ToggleRoot = 0;

		public const int TxtTeamIndex = 1;

		public const int ItemRole1 = 2;

		public const int ItemRole2 = 3;

		public const int ItemRole3 = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerFormationRoleTeamItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerFormationRoleTeamItem towerFormationRoleTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)towerFormationRoleTeamItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				for (int i = 2; i <= 4; i++)
				{
					MediumItemGrid mediumItemGrid = new MediumItemGrid();
					mediumItemGrid.SetUseFixedAsync(bUseFixedAsync: true);
					mediumItemGrid.Initialize(((UActorComponent)towerFormationRoleTeamItem.GetItem(i)).GetOwner());
					mediumItemGrid.SetToggleInteractive(state: false);
					towerFormationRoleTeamItem.RoleList.Add(mediumItemGrid);
				}
				towerFormationRoleTeamItem.GetItemToggle().bLockStateOnSelect = false;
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

	private readonly List<MediumItemGrid> RoleList = new List<MediumItemGrid>();

	private FormationData ItemData;

	public Action<FormationData>? OnClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggleRoot)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIExtendToggle? GetItemToggle()
	{
		return GetExtendToggle(0);
	}

	private void OnClickToggleRoot(EToggleState state)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
	}

	public override void Refresh(FormationData data, bool isSelected, int gridIndex)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		List<int> roleIdListWithTrial = data.GetRoleIdListWithTrial(includeTrial: false);
		for (int i = 0; i < RoleList.Count; i++)
		{
			MediumItemGrid mediumItemGrid = RoleList[i];
			int num = ((i < roleIdListWithTrial.Count) ? roleIdListWithTrial[i] : 0);
			if (num != 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
				int roleCurrentBranchIndex = RoleModel.Instance.GetRoleCurrentBranchIndex(num);
				TowerModel instance = TowerModel.Instance;
				int roleRemainCost = instance.GetRoleRemainCost(num, instance.CurrentSelectDifficulties);
				Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(instance.CurrentSelectFloor);
				int num2;
				if (!towerInfo.HasValue)
				{
					num2 = 0;
				}
				else
				{
					TowerConfig valueOrDefault = towerInfo.GetValueOrDefault();
					num2 = valueOrDefault.Cost;
				}
				int num3 = num2;
				bool floorIncludeRole = instance.GetFloorIncludeRole(num, instance.CurrentSelectFloor);
				int num4 = (floorIncludeRole ? roleRemainCost : (roleRemainCost - num3));
				int teamSlot = GetTeamSlot(num);
				int? index = ((teamSlot > 0) ? new int?(teamSlot) : ((int?)null));
				bool flag = instance.IsRoleCostEnough(num);
				CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
				characterMediumItemGrid.ItemConfigId = num;
				characterMediumItemGrid.SkinId = data.GetRoleDataById(num)?.RoleSkinId ?? 0;
				characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
				characterMediumItemGrid.BottomTextParameter = new object[1] { roleDataById.GetLevelData().GetLevel() };
				RoleInfo roleConfig = roleDataById.GetRoleConfig();
				characterMediumItemGrid.ElementId = roleConfig.ElementId;
				characterMediumItemGrid.IsTrialRoleVisible = roleDataById.IsTrialRole();
				characterMediumItemGrid.Index = index;
				characterMediumItemGrid.IsDisable = !flag;
				characterMediumItemGrid.SkillBranchIndex = ((roleCurrentBranchIndex > -1) ? new int?(roleCurrentBranchIndex) : ((int?)null));
				characterMediumItemGrid.ShowCostData = new MediumItemGridCostComponentData
				{
					Cost = num4,
					Color = ((num4 >= 4) ? TowerData.highColor : TowerData.lowColor).Value,
					BeforeCost = (floorIncludeRole ? ((int?)null) : new int?(roleRemainCost)),
					BeforeColor = (floorIncludeRole ? ((Nullable)null) : ((roleRemainCost >= 4) ? TowerData.highColor : TowerData.lowColor))
				};
				CharacterMediumItemGrid parameters = characterMediumItemGrid;
				mediumItemGrid.Apply(parameters);
				mediumItemGrid.SetSelected(RoleSelectModel.Instance.SelectedRoleSet.Contains(num), bForce: true);
			}
			else
			{
				mediumItemGrid.Apply(new OnlyEmptyItemGrid());
			}
		}
		GetText(1).SetText(data.FormationId.ToString(), true);
	}

	private int GetTeamSlot(int roleId)
	{
		foreach (KeyValuePair<int, RoleDataBase> item in RoleSelectModel.Instance.RoleIndexMap)
		{
			if (item.Value.GetDataId() == roleId)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public void RefreshRoleState()
	{
		if (ItemData != null)
		{
			Refresh(ItemData, isSelected: false, GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		OnClickCallback?.Invoke(ItemData);
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}
}
