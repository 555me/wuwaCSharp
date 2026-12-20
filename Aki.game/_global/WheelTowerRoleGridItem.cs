using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRoleGridItem : LoopScrollMediumItemGrid<RoleDataWithBranch>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadFlameAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRoleGridItem _003C_003E4__this;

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
			WheelTowerRoleGridItem wheelTowerRoleGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CflameItem_003E5__2 = new UiPanelBase();
					UniTask val = _003CflameItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_ItemHotEntry", wheelTowerRoleGridItem.GetItem(4) ?? wheelTowerRoleGridItem.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadFlameAsync_003Ed__6>(ref val2, ref this);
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
				wheelTowerRoleGridItem.FlameItem = _003CflameItem_003E5__2;
				wheelTowerRoleGridItem.FlameItem.SetActive(wheelTowerRoleGridItem.ShowFlame);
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

	private int RoleId;

	private Action<int>? ToggleClickCallback;

	private UiPanelBase? FlameItem;

	private bool ShowFlame;

	private const int PnlAdditionItem = 4;

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		UniTaskExtensions.Forget(LoadFlameAsync());
	}

	[AsyncStateMachine(typeof(_003CLoadFlameAsync_003Ed__6))]
	private UniTask LoadFlameAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadFlameAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadFlameAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetFlame(bool show)
	{
		ShowFlame = show;
		FlameItem?.SetActive(show);
	}

	protected override void OnRefresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		int roleId = data.RoleId;
		if (roleId == 0)
		{
			Apply(new OnlyEmptyItemGrid
			{
				IsClickable = false
			});
			SetSelected(bSelected: false, bForce: true);
			SetFlame(show: false);
			return;
		}
		RoleId = roleId;
		int num = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById == null)
		{
			return;
		}
		int roleEnergy = WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(roleId);
		int roleSlot = WheelTowerModel.Instance.GetRoleSlot(roleId);
		int? index = ((roleSlot == -1) ? ((int?)null) : new int?(roleSlot + 1));
		bool flag = WheelTowerModel.Instance.IsTemplateRole(roleId);
		bool flag2 = WheelTowerModel.Instance.IsRoleInAssistanceBurnDraft(roleId);
		bool flag3 = (roleEnergy <= 0) | flag2;
		bool value = !flag && !flag3 && WheelTowerModel.Instance.CheckConflict(roleId) != null;
		int num2;
		if (!flag)
		{
			num2 = roleDataById.GetLevelData().GetLevel();
		}
		else
		{
			Nullable trialRoleConfig = TrialRoleConfig.Instance.GetTrialRoleConfig(roleId);
			if (!trialRoleConfig.HasValue)
			{
				num2 = 90;
			}
			else
			{
				TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
				num2 = valueOrDefault.Level;
			}
		}
		int num3 = num2;
		SetUseFixedAsync(bUseFixedAsync: true);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = roleDataById,
			ItemConfigId = num,
			SkinId = roleDataById.GetRoleSkinId(),
			BottomTextId = "Text_LevelShow_Text",
			BottomTextParameter = new object[1] { num3 }
		};
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.ShowCostData = new MediumItemGridCostComponentData
		{
			Cost = roleEnergy,
			Color = ((roleEnergy > 0) ? TowerData.highColor.Value : TowerData.redColor.Value)
		};
		characterMediumItemGrid.Index = index;
		characterMediumItemGrid.IsDisable = flag3;
		characterMediumItemGrid.SkillBranchIndex = ((data.SkillBranchIndex > -1) ? new int?(data.SkillBranchIndex) : ((int?)null));
		Apply(characterMediumItemGrid);
		bool flag4 = WheelTowerModel.Instance.IsRoleUsedBySpecialBuff(roleId);
		SetFlame(flag4);
		SetWarningTips(value);
		SetTemplateIcon(flag && !flag4);
		SetUpgradeArrow(WheelTowerModel.Instance.IsEnhanceRole(num));
		GetItemGridExtendToggle().SetToggleStateForce((EToggleState)(WheelTowerModel.Instance.IsSelectRole(roleId) ? 1 : 0), false, false, false);
	}

	public void SetToggleClickCallback(Action<int> callback)
	{
		ToggleClickCallback = callback;
	}

	protected override void OnExtendToggleClicked()
	{
		ToggleClickCallback?.Invoke(RoleId);
	}
}
