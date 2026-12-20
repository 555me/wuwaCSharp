using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerBurnRoleGrid : LoopScrollMediumItemGrid<WheelTowerBurnRoleGridData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadFlameAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBurnRoleGrid _003C_003E4__this;

		private UiPanelBase _003CflameItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBurnRoleGrid wheelTowerBurnRoleGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CflameItem_003E5__2 = new UiPanelBase();
					UniTask val = _003CflameItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_ItemHotEntry", wheelTowerBurnRoleGrid.GetItem(4) ?? wheelTowerBurnRoleGrid.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadFlameAsync_003Ed__13>(ref val2, ref this);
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
				wheelTowerBurnRoleGrid.FlameItem = _003CflameItem_003E5__2;
				wheelTowerBurnRoleGrid.FlameItem.SetActive(wheelTowerBurnRoleGrid.IsShowFlame);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CflameItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CflameItem_003E5__2 = null;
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

	private WheelTowerBurnRoleGridData? RoleData;

	private UiPanelBase? FlameItem;

	private bool IsShowFlame;

	private const int PNL_ADDITION_ITEM = 4;

	public Func<int, int>? GetSelectOrder { get; set; }

	public Action<WheelTowerBurnRoleGridData>? OnClicked { get; set; }

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		UniTaskExtensions.Forget(LoadFlameAsync());
	}

	[AsyncStateMachine(typeof(_003CLoadFlameAsync_003Ed__13))]
	private UniTask LoadFlameAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadFlameAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadFlameAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetFlame(bool isShow)
	{
		IsShowFlame = isShow;
		FlameItem?.SetActive(isShow);
	}

	protected override void OnRefresh(WheelTowerBurnRoleGridData data, bool isSelected, int gridIndex)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		RoleData = data;
		RoleDataBase role = data.GetRole();
		if (role != null)
		{
			int dataId = role.GetDataId();
			EWheelTowerRoleBurnState burnState = data.GetBurnState();
			int num = GetSelectOrder?.Invoke(dataId) ?? 0;
			int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(dataId);
			int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(dataId, roleSkillBranchIdInCurrentGamePlay);
			SetUseFixedAsync(bUseFixedAsync: true);
			CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
			{
				Data = role,
				ItemConfigId = dataId,
				SkinId = role.GetRoleSkinId(),
				BottomTextId = "Text_LevelShow_Text",
				BottomTextParameter = new object[1] { role.GetLevelData().GetLevel() }
			};
			RoleInfo roleConfig = role.GetRoleConfig();
			characterMediumItemGrid.ElementId = roleConfig.ElementId;
			characterMediumItemGrid.ShowCostData = data.GetShowCostData();
			characterMediumItemGrid.Index = ((num > 0) ? new int?(num) : ((int?)null));
			characterMediumItemGrid.IsDisable = burnState != EWheelTowerRoleBurnState.Burnable;
			characterMediumItemGrid.SkillBranchIndex = ((roleBranchIndexById == -1) ? ((int?)null) : new int?(roleBranchIndexById));
			Apply(characterMediumItemGrid);
			SetFlame(burnState == EWheelTowerRoleBurnState.Burned);
			SetUpgradeArrow(WheelTowerModel.Instance.IsEnhanceRole(WheelTowerModel.Instance.TryGetRealRoleId(dataId)));
			GetItemGridExtendToggle().SetToggleStateForce((EToggleState)(num > 0), false, false, false);
		}
	}

	protected override void OnExtendToggleClicked()
	{
		if (RoleData != null)
		{
			OnClicked?.Invoke(RoleData);
		}
	}
}
