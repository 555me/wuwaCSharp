using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerHardLevelRoleTeamPanel : UiPanelBase
{
	private class EComp
	{
		public const int TabLayout = 0;

		public const int TabItem = 1;

		public const int RoleSelect = 2;

		public const int TeamSelect = 3;

		public const int MaskBtn = 5;

		public const int BlurTex = 6;
	}

	private class ETabItem
	{
		public const int Toggle = 0;

		public const int Name = 1;

		public const int RedDot = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerHardLevelRoleTeamPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerHardLevelRoleTeamPanel babelTowerHardLevelRoleTeamPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					babelTowerHardLevelRoleTeamPanel.RoleSelectPanel = new BabelTowerRoleSelectPanel();
					list.Add(babelTowerHardLevelRoleTeamPanel.RoleSelectPanel.CreateByActorAsync(((UActorComponent)babelTowerHardLevelRoleTeamPanel.GetItem(2)).GetOwner()));
					babelTowerHardLevelRoleTeamPanel.TeamSelectPanel = new BabelTowerTeamSelectPanel();
					list.Add(babelTowerHardLevelRoleTeamPanel.TeamSelectPanel.CreateByActorAsync(((UActorComponent)babelTowerHardLevelRoleTeamPanel.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				babelTowerHardLevelRoleTeamPanel.RoleSelectPanel.OnRoleSelect = babelTowerHardLevelRoleTeamPanel.OnRoleSelect;
				babelTowerHardLevelRoleTeamPanel.TeamSelectPanel.OnTeamSelect = babelTowerHardLevelRoleTeamPanel.OnTeamSelect;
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

	public Action? OnRefreshCallBack;

	public Action<EBabelTowerTeamTabType>? OnSelectModeChange;

	public Action? OnPanelClose;

	private GenericLayout<BabelTowerTeamTabItem, string>? TabComponent;

	private BabelTowerRoleSelectPanel? RoleSelectPanel;

	private BabelTowerTeamSelectPanel? TeamSelectPanel;

	private EBabelTowerTeamTabType CurSelectTabIndex;

	private IBabelTowerLevelInfo? LevelInfo;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnMaskBtnClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		TabComponent = new GenericLayout<BabelTowerTeamTabItem, string>((UUILayoutBase)(object)GetHorizontalLayout(0), () =>
		{
			BabelTowerTeamTabItem babelTowerTeamTabItem = new BabelTowerTeamTabItem();
			babelTowerTeamTabItem.SetToggleClickCallback(OnTabClick);
			return babelTowerTeamTabItem;
		});
		TabComponent.RefreshByData(new List<string> { "GhostShipRoleList_Text", "GhostShipPreTeam_Text" }, () =>
		{
			OnTabClick(EBabelTowerTeamTabType.RoleList);
		});
	}

	private void OnMaskBtnClick()
	{
		SetUiActive(visibility: false);
		OnPanelClose?.Invoke();
	}

	private void OnTabClick(EBabelTowerTeamTabType index)
	{
		CurSelectTabIndex = index;
		RefreshCurrentTab();
	}

	private void RefreshCurrentTab()
	{
		if (LevelInfo != null)
		{
			EBabelTowerTeamTabType curSelectTabIndex = CurSelectTabIndex;
			TabComponent?.SelectGridProxy((int)curSelectTabIndex);
			RoleSelectPanel?.SetUiActive(curSelectTabIndex == EBabelTowerTeamTabType.RoleList);
			TeamSelectPanel?.SetUiActive(curSelectTabIndex == EBabelTowerTeamTabType.UseTeam);
			switch (curSelectTabIndex)
			{
			case EBabelTowerTeamTabType.RoleList:
				SyncLevelInfoToSelectModel();
				RoleSelectPanel?.RefreshWithSelectedState(GetRoleListWithTrial());
				break;
			case EBabelTowerTeamTabType.UseTeam:
				TeamSelectPanel?.RefreshTeamList();
				break;
			}
			OnSelectModeChange?.Invoke(curSelectTabIndex);
		}
	}

	private List<RoleDataBase> GetRoleListWithTrial()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDataBase> list = new List<RoleDataBase>();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance item in roleList)
		{
			list.Add(item);
		}
		if (LevelInfo == null)
		{
			return list;
		}
		int instanceId = LevelInfo.InstanceId;
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		int fightFormationId = value.FightFormationId;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		if (!fightFormationConfig.HasValue)
		{
			return list;
		}
		FightFormation value2 = fightFormationConfig.Value;
		int[] trialRoleArray = value2.GetTrialRoleArray();
		foreach (int id in trialRoleArray)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			if (trialRoleConfigByGroupId.HasValue)
			{
				RoleModel instance = RoleModel.Instance;
				TrialRoleInfo value3 = trialRoleConfigByGroupId.Value;
				RoleDataBase roleDataById = instance.GetRoleDataById(value3.Id);
				if (roleDataById != null)
				{
					list.Add(roleDataById);
				}
			}
		}
		return list;
	}

	public void SetLevelInfo(IBabelTowerLevelInfo levelInfo)
	{
		LevelInfo = levelInfo;
	}

	public void Refresh()
	{
		RefreshCurrentTab();
	}

	private void SyncLevelInfoToSelectModel()
	{
		if (LevelInfo == null)
		{
			return;
		}
		RoleSelectModel instance = RoleSelectModel.Instance;
		instance.ClearData();
		int num = 1;
		foreach (int role in LevelInfo.RoleList)
		{
			if (role > 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(role);
				if (roleDataById != null)
				{
					instance.SelectedRoleSet.Add(role);
					instance.RoleIndexMap[num] = roleDataById;
					num++;
				}
			}
		}
	}

	private void SyncSelectModelToLevelInfo()
	{
		if (LevelInfo != null)
		{
			LevelInfo.RoleList = new List<int>(RoleSelectModel.Instance.SelectedRoleSet);
		}
	}

	private void OnRoleSelect(RoleDataBase roleData, bool isSelected)
	{
		SyncSelectModelToLevelInfo();
		TeamSelectPanel?.RefreshTeamList();
		int dataId = roleData.GetDataId();
		if (isSelected)
		{
			RoleSelectPanel?.RefreshRoleGridProxy(dataId);
		}
		else
		{
			RoleSelectPanel?.RefreshRoleGridProxy(dataId);
			RoleSelectPanel?.RefreshSelectedRoleGridProxies();
		}
		OnRefreshCallBack?.Invoke();
	}

	private void OnTeamSelect(FormationData teamData)
	{
		if (LevelInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (FormationRoleData value in teamData.GetRoleDataMapWithTrial(includeTrial: false).Values)
		{
			list.Add(value.ConfigId);
		}
		LevelInfo.RoleList = list;
		RoleSelectModel instance = RoleSelectModel.Instance;
		instance.ClearData();
		int num = 1;
		foreach (int item in list)
		{
			if (item > 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(item);
				if (roleDataById != null)
				{
					instance.SelectedRoleSet.Add(item);
					instance.RoleIndexMap[num] = roleDataById;
					num++;
					RoleController.Instance.SynRoleSkillBranchNormalToGamePlay(item, ESkillBranchCacheType.BabelTower);
				}
			}
		}
		OnRefreshCallBack?.Invoke();
	}

	public void RefreshPanel()
	{
		int selectedGridIndex = TabComponent.GetSelectedGridIndex();
		if (selectedGridIndex >= 0)
		{
			switch ((EBabelTowerTeamTabType)selectedGridIndex)
			{
			case EBabelTowerTeamTabType.RoleList:
				SyncLevelInfoToSelectModel();
				RoleSelectPanel?.RefreshSelectedRoleGridProxies();
				break;
			case EBabelTowerTeamTabType.UseTeam:
				TeamSelectPanel?.RefreshTeamList();
				break;
			}
		}
	}

	public void RefreshRoleSkillBranch(int roleId)
	{
		RoleSelectPanel?.RefreshRole(roleId);
	}
}
