using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerChallengeFormationView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		CaptionItem,
		TeamItem,
		LevelInfoItem,
		QuickPassItem,
		ElementItem,
		ShowBuffLayout,
		TargetStarLayout,
		MonsterLayout,
		CurrentTeamRoleItem,
		CostText,
		ChallengeBtn,
		RoleDetailBtn,
		BtnSkillBranch,
		BgTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerChallengeFormationView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerChallengeFormationView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					RoleSelectModel.Instance.ClearData();
					CS_0024_003C_003E8__locals26.TowerId = (int)CS_0024_003C_003E8__locals26.OpenParam;
					RoleModel instance = RoleModel.Instance;
					instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Tower);
					TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(CS_0024_003C_003E8__locals26.TowerId);
					if (floorData != null)
					{
						List<TowerRolePb>.Enumerator enumerator = floorData.Formation.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								TowerRolePb current = enumerator.Current;
								instance.SetRoleSkillBranchGamePlayCache(current.RoleId, current.SkillBranchId, ESkillBranchCacheType.Tower);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(CS_0024_003C_003E8__locals26.TowerId).Value;
					val2 = CS_0024_003C_003E8__locals26.SetTextureAsync(value.BgPath, CS_0024_003C_003E8__locals26.GetTexture(13));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01af;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022e;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022e:
					val.GetResult();
					CS_0024_003C_003E8__locals26.CurrentTeamRolePanel = new TowerCurrentTeamRolePanel();
					val2 = CS_0024_003C_003E8__locals26.CurrentTeamRolePanel.Init(CS_0024_003C_003E8__locals26.GetItem(8));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_012f:
					val.GetResult();
					CS_0024_003C_003E8__locals26.ElementLayoutItem = new TowerElementLayoutItem();
					val2 = CS_0024_003C_003E8__locals26.ElementLayoutItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01af;
					IL_01af:
					val.GetResult();
					CS_0024_003C_003E8__locals26.FillSelectByClearRecord();
					CS_0024_003C_003E8__locals26.TeamPanel = new TowerFormationTeamPanel();
					val2 = CS_0024_003C_003E8__locals26.TeamPanel.Init(CS_0024_003C_003E8__locals26.GetItem(1));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_022e;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals26.TeamPanel.RoleSelectCallBack = (RoleDataBase roleData) =>
				{
					int dataId = roleData.GetDataId();
					if (RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId))
					{
						CS_0024_003C_003E8__locals26.AddSelectOrder(dataId);
					}
					else
					{
						CS_0024_003C_003E8__locals26.RemoveSelectOrder(dataId);
					}
					CS_0024_003C_003E8__locals26.CurrentTeamRolePanel?.Refresh();
					CS_0024_003C_003E8__locals26.UpdateSkillBranchBtn();
				};
				CS_0024_003C_003E8__locals26.TeamPanel.TeamSelectCallBack = (FormationData formationData) =>
				{
					CS_0024_003C_003E8__locals26.ApplyPresetTeam(formationData);
				};
				CS_0024_003C_003E8__locals26.TeamPanel.TabSwitchCallBack = () =>
				{
					CS_0024_003C_003E8__locals26.UiViewSequence?.StopSequenceByKey("Switch");
					CS_0024_003C_003E8__locals26.UiViewSequence?.PlaySequence("Switch");
				};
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

	private int TowerId = -1;

	private TowerTitleItem? TitleItem;

	private TowerElementLayoutItem? ElementLayoutItem;

	private TowerFormationTeamPanel? TeamPanel;

	private TowerCurrentTeamRolePanel? CurrentTeamRolePanel;

	private GenericLayout<TowerBuffShowItem, long>? BuffShowLayout;

	private GenericLayout<TowerStarsComplexItem, (bool, TowerTarget)>? TargetStarLayout;

	private GenericLayout<TowerMonsterItem, int>? MonsterLayout;

	private readonly List<int> SelectOrderList = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIGridLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action(OnClickRoleDetailBtn));
		num++;
		span2[num] = (10, new Action(OnClickChallengeBtn));
		num++;
		span2[num] = (12, new Action(OnClickSkillBranchBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnBeforeShow()
	{
		RemoveSwitchedRoles();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddSelectOrder(int roleId)
	{
		SelectOrderList.Remove(roleId);
		SelectOrderList.Add(roleId);
	}

	private void RemoveSelectOrder(int roleId)
	{
		SelectOrderList.Remove(roleId);
	}

	private int GetLastSelectedRoleId()
	{
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		for (int num = SelectOrderList.Count - 1; num >= 0; num--)
		{
			int num2 = SelectOrderList[num];
			if (selectedRoleSet.Contains(num2))
			{
				return num2;
			}
		}
		return 0;
	}

	private void ApplyPresetTeam(FormationData formationData)
	{
		List<int> roleIdListWithTrial = formationData.GetRoleIdListWithTrial(includeTrial: false);
		RoleModel instance = RoleModel.Instance;
		foreach (int item in roleIdListWithTrial)
		{
			if (instance.IsRoleHasBranch(item))
			{
				int roleCurrentBranchId = instance.GetRoleCurrentBranchId(item);
				instance.SetRoleSkillBranchGamePlayCache(item, roleCurrentBranchId, ESkillBranchCacheType.Tower);
			}
		}
		ApplyRoleIdListToTeam(roleIdListWithTrial);
	}

	public void ApplyRecommendFormation(List<int> roleIdList)
	{
		ApplyRoleIdListToTeam(roleIdList);
	}

	private void ApplyRoleIdListToTeam(List<int> roleIdList)
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		RoleSelectModel.Instance.ClearData();
		SelectOrderList.Clear();
		int num = 1;
		foreach (int roleId in roleIdList)
		{
			if (num > 3)
			{
				break;
			}
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
			if (roleDataById != null)
			{
				roleIndexMap[num] = roleDataById;
				selectedRoleSet.Add(roleId);
				AddSelectOrder(roleId);
				num++;
			}
		}
		TeamPanel?.RefreshRoleList();
		TeamPanel?.RefreshPresetRoleState();
		CurrentTeamRolePanel?.Refresh();
		UpdateSkillBranchBtn();
	}

	protected override void OnStart()
	{
		TitleItem = new TowerTitleItem(GetItem(0), () =>
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			bool flag = TowerModel.Instance.CheckInTower();
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.TowerFloorView);
			if (flag && viewByName == null)
			{
				Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.CurrentSelectFloor);
				UiManager instance = UiManager.Instance;
				EUiViewName towerFloorView = EUiViewName.TowerFloorView;
				TowerConfig value = towerInfo.Value;
				instance.OpenView(towerFloorView, value.AreaNum);
			}
			CloseMe();
		});
		TitleItem.SetTitleText(TowerModel.Instance.GetFloorNameById(TowerId));
		BuffShowLayout = new GenericLayout<TowerBuffShowItem, long>((UUILayoutBase)(object)GetVerticalLayout(5), InitBuffItem);
		TargetStarLayout = new GenericLayout<TowerStarsComplexItem, (bool, TowerTarget)>((UUILayoutBase)(object)GetVerticalLayout(6), InitTargetStarItem);
		MonsterLayout = new GenericLayout<TowerMonsterItem, int>((UUILayoutBase)(object)GetGridLayout(7), InitMonsterItem);
		RefreshView();
		AddHomeBtnExtraCallback();
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__23_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__23_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__23_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void FillSelectByClearRecord()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		RoleSelectModel.Instance.ClearData();
		SelectOrderList.Clear();
		List<int> floorFormation = TowerModel.Instance.GetFloorFormation(TowerId);
		List<int> currentTowerFormation = TowerModel.Instance.CurrentTowerFormation;
		List<int> list;
		if (floorFormation.Count > 0)
		{
			list = floorFormation;
		}
		else
		{
			list = ((TowerModel.Instance.CheckInTower() && currentTowerFormation != null && currentTowerFormation.Count > 0) ? currentTowerFormation : new List<int>());
		}
		int num = 1;
		foreach (int item in list)
		{
			if (num > 3)
			{
				break;
			}
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(item);
			if (roleDataById != null)
			{
				roleIndexMap[num] = roleDataById;
				selectedRoleSet.Add(item);
				AddSelectOrder(item);
				num++;
			}
		}
	}

	private void RefreshView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(TowerId).Value;
		BuffShowLayout.RefreshByData(value.ShowBuffs());
		MonsterLayout.RefreshByData(value.ShowMonsters());
		ElementLayoutItem.Refresh(value.RecommendElement());
		List<(bool, TowerTarget)> list = new List<(bool, TowerTarget)>();
		List<int> floorStarsIndex = TowerModel.Instance.GetFloorStarsIndex(TowerId);
		IReadOnlyList<int> readOnlyList = value.TargetConfig();
		for (int i = 0; i < 3; i++)
		{
			if (i < readOnlyList.Count)
			{
				Nullable targetConfig = TowerClimbConfig.Instance.GetTargetConfig(readOnlyList[i]);
				(bool, TowerTarget) item = (floorStarsIndex?.Contains(i) ?? false, targetConfig.Value);
				list.Add(item);
			}
		}
		TargetStarLayout.RefreshByData(list);
		GetText(9).SetText(value.Cost.ToString() ?? "", true);
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerId);
		GetItem(3).SetUIActive(floorData?.IsQuickPass ?? false);
		UpdateSkillBranchBtn();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnRoleDetailViewClose);
		RoleSelectModel.Instance.ClearData();
		SelectOrderList.Clear();
		TitleItem?.Destroy();
		TitleItem = null;
		ElementLayoutItem?.Destroy();
		ElementLayoutItem = null;
		TeamPanel?.Destroy();
		TeamPanel = null;
		CurrentTeamRolePanel?.Destroy();
		CurrentTeamRolePanel = null;
		BuffShowLayout = null;
		TargetStarLayout = null;
		MonsterLayout = null;
	}

	private TowerBuffShowItem InitBuffItem()
	{
		return new TowerBuffShowItem();
	}

	private TowerStarsComplexItem InitTargetStarItem()
	{
		return new TowerStarsComplexItem();
	}

	private TowerMonsterItem InitMonsterItem()
	{
		return new TowerMonsterItem();
	}

	private void OnClickRoleDetailBtn()
	{
		List<int> selectedRoleIdList = GetSelectedRoleIdList();
		List<int> list = TeamPanel?.GetRoleIdList() ?? new List<int>();
		if (list.Count == 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(selectedRoleIdList);
		List<int> list2 = new List<int>(selectedRoleIdList);
		foreach (int item in list)
		{
			if (!hashSet.Contains(item))
			{
				list2.Add(item);
			}
		}
		RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Tower);
		RoleModel.Instance.StartRecordRoleSkillBranchChangeRequest();
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnRoleDetailViewClose);
		RoleController.Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			RoleIdList = list2,
			SelectRoleId = GetLastSelectedRoleId(),
			TeamPositionType = ETeamPositionType.EditFormation
		});
	}

	private void OnRoleDetailViewClose(EUiViewName viewName, int _)
	{
		if (viewName != EUiViewName.RoleRootView)
		{
			return;
		}
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnRoleDetailViewClose);
		List<int> list = RoleModel.Instance.StopRecordRoleSkillBranchChangeRequest();
		foreach (int item in list)
		{
			OnRoleSkillBranchChanged(item);
		}
		if (list.Count > 0)
		{
			TeamPanel?.RefreshPresetRoleState();
		}
	}

	private void OnClickChallengeBtn()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		List<int> selectedRoleIdList = GetSelectedRoleIdList();
		if (selectedRoleIdList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoRole");
		}
		else
		{
			UniTaskExtensions.Forget(TowerController.Instance.TowerStartRequest(TowerId, selectedRoleIdList));
		}
	}

	private void OnClickSkillBranchBtn()
	{
		List<int> selectedRoleIdList = GetSelectedRoleIdList();
		if (selectedRoleIdList.Count != 0)
		{
			RoleSkillBranchPopViewParams roleSkillBranchPopViewParams = new RoleSkillBranchPopViewParams();
			roleSkillBranchPopViewParams.Load(new int[1][] { selectedRoleIdList.ToArray() });
			UiManager.Instance.OpenView(EUiViewName.RoleSkillBranchPopView, roleSkillBranchPopViewParams);
		}
	}

	private List<int> GetSelectedRoleIdList()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>(roleIndexMap.Keys);
		list2.Sort();
		foreach (int item in list2)
		{
			list.Add(roleIndexMap[item].GetDataId());
		}
		return list;
	}

	private void UpdateSkillBranchBtn()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = false;
		foreach (int selectedRoleId in GetSelectedRoleIdList())
		{
			if (selectedRoleId > 0 && RoleModel.Instance.IsRoleHasBranch(selectedRoleId))
			{
				uIActive = true;
				break;
			}
		}
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void OnRoleSkillBranchChanged(int roleId)
	{
		TeamPanel?.RefreshRole(roleId);
		CurrentTeamRolePanel?.Refresh();
	}

	private void RemoveSwitchedRoles()
	{
		HashSet<int> hashSet = new HashSet<int>();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			hashSet.Add(roleInstance.GetDataId());
		}
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
		{
			int dataId = item.Value.GetDataId();
			if (!hashSet.Contains(dataId))
			{
				list.Add(dataId);
			}
		}
		if (list.Count == 0)
		{
			TowerFormationTeamPanel? teamPanel = TeamPanel;
			if (teamPanel == null || !teamPanel.IsRoleListStale())
			{
				return;
			}
		}
		foreach (int item2 in list)
		{
			BenchRole(item2);
		}
		TeamPanel?.RebuildRoleList();
		TeamPanel?.RefreshPresetRoleState();
		CurrentTeamRolePanel?.Refresh();
		UpdateSkillBranchBtn();
	}

	private void BenchRole(int roleId)
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
		{
			if (item.Value.GetDataId() == roleId)
			{
				roleIndexMap.Remove(item.Key);
				selectedRoleSet.Remove(roleId);
				break;
			}
		}
		RemoveSelectOrder(roleId);
	}
}
