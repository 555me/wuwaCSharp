using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class WheelTowerBurnRoleItem : GridProxyAbstract<WheelTowerBurnRoleItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshMediumItemGrid_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBurnRoleItem _003C_003E4__this;

		public WheelTowerBurnRoleItemData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBurnRoleItem wheelTowerBurnRoleItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (wheelTowerBurnRoleItem._loadPromise == null)
					{
						wheelTowerBurnRoleItem._loadPromise = new CustomPromise();
						wheelTowerBurnRoleItem._mediumItemGrid = new MediumItemGrid();
						val2 = wheelTowerBurnRoleItem._mediumItemGrid.CreateByActorAsync(((UActorComponent)wheelTowerBurnRoleItem.GetRootItem()).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMediumItemGrid_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_00ae;
					}
					val2 = wheelTowerBurnRoleItem._loadPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMediumItemGrid_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01a0;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ae;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a0;
					}
					IL_01a0:
					val.GetResult();
					break;
					IL_012c:
					val.GetResult();
					wheelTowerBurnRoleItem._loadPromise.SetResult();
					break;
					IL_00ae:
					val.GetResult();
					wheelTowerBurnRoleItem._flameItem = new UiPanelBase();
					val2 = wheelTowerBurnRoleItem._flameItem.CreateThenShowByResourceIdAsync("UiItem_ItemHotEntry", wheelTowerBurnRoleItem.GetRootItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMediumItemGrid_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_012c;
				}
				wheelTowerBurnRoleItem._mediumItemGrid.SetActive(visibility: true);
				wheelTowerBurnRoleItem._flameItem?.SetActive(visibility: false);
				if (data.Data != null && data.Data.GetRole() != null)
				{
					RoleDataBase role = data.Data.GetRole();
					EWheelTowerRoleBurnState burnState = data.Data.GetBurnState();
					RoleLevelData levelData = role.GetLevelData();
					int dataId = role.GetDataId();
					bool value = role.IsTrialRole();
					bool isHighlight = data.Data.GetIsHighlight();
					bool isRecommend = data.Data.GetIsRecommend();
					int num2 = Array.IndexOf(data.CurrentSelectedRoleList, dataId);
					bool isLock = data.Data.GetIsLock();
					int roleBranchIndexById;
					if (data.CurrentTagBranchId != -1)
					{
						roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(dataId, data.CurrentTagBranchId);
					}
					else
					{
						int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(dataId);
						roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(dataId, roleSkillBranchIdInCurrentGamePlay);
					}
					CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
					{
						ItemConfigId = dataId,
						SkinId = role.GetRoleSkinId(),
						IsTrialRoleVisible = value,
						BottomTextId = "Text_LevelShow_Text",
						BottomTextParameter = new object[1] { levelData.GetLevel().ToString() },
						HighlightIndex = isHighlight
					};
					RoleInfo roleConfig = role.GetRoleConfig();
					characterMediumItemGrid.ElementId = roleConfig.ElementId;
					characterMediumItemGrid.Data = data.Data;
					characterMediumItemGrid.IsRecommendVisible = isRecommend;
					characterMediumItemGrid.Index = ((num2 >= 0) ? new int?(num2 + 1) : ((int?)null));
					characterMediumItemGrid.IsShowLock = isLock;
					characterMediumItemGrid.IsUnRecommendVisible = data.Data?.GetIsUnRecommend() ?? false;
					characterMediumItemGrid.SkillBranchIndex = ((roleBranchIndexById == -1) ? ((int?)null) : new int?(roleBranchIndexById));
					characterMediumItemGrid.ShowCostData = data.Data?.GetShowCostData();
					characterMediumItemGrid.IsDisable = ((burnState == EWheelTowerRoleBurnState.Burnable) ? ((bool?)null) : new bool?(true));
					CharacterMediumItemGrid parameters = characterMediumItemGrid;
					wheelTowerBurnRoleItem._flameItem?.SetActive(burnState == EWheelTowerRoleBurnState.Burned);
					wheelTowerBurnRoleItem._mediumItemGrid.Apply(parameters);
					wheelTowerBurnRoleItem._mediumItemGrid.BindOnExtendToggleStateChanged(data.OnToggleCallBack);
					wheelTowerBurnRoleItem._mediumItemGrid.UnBindOnCanExecuteChange();
					wheelTowerBurnRoleItem._mediumItemGrid.SetSelected(num2 >= 0);
					wheelTowerBurnRoleItem._mediumItemGrid.BindOnCanExecuteChange(data.CanExecuteChangeCallBack);
				}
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

	private CustomPromise? _loadPromise;

	private MediumItemGrid? _mediumItemGrid;

	private UiPanelBase? _flameItem;

	protected override void OnStart()
	{
	}

	public override void Refresh(WheelTowerBurnRoleItemData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshMediumItemGrid(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshMediumItemGrid_003Ed__5))]
	private UniTask RefreshMediumItemGrid(WheelTowerBurnRoleItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMediumItemGrid_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMediumItemGrid_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
