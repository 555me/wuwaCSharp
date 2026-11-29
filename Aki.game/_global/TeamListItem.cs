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

internal class TeamListItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamListItem teamListItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0111;
					}
					teamListItem.ElementItem1 = new CommonElementItem();
					teamListItem.ElementItem2 = new CommonElementItem();
					val2 = teamListItem.ElementItem1.CreateByActorAsync(((UActorComponent)teamListItem.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				teamListItem.ElementItem1.SetActive(visibility: true);
				val2 = teamListItem.ElementItem2.CreateByActorAsync(((UActorComponent)teamListItem.GetItem(4)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0111;
				IL_0111:
				val.GetResult();
				teamListItem.ElementItem2.SetActive(visibility: true);
				teamListItem.ElementItemArray.Add(teamListItem.ElementItem1);
				teamListItem.ElementItemArray.Add(teamListItem.ElementItem2);
				teamListItem.TeamLayout = new GenericLayout<TeamRoleItem, TeamData>((UUILayoutBase)(object)teamListItem.GetHorizontalLayout(5), teamListItem.CreateTeamRoleItem);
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

	private MowingTowerTeamInfo? CurrentTeamInfo;

	private ETeamBelong BelongTo;

	private CommonElementItem? ElementItem1;

	private CommonElementItem? ElementItem2;

	private readonly List<CommonElementItem> ElementItemArray = new List<CommonElementItem>();

	private GenericLayout<TeamRoleItem, TeamData>? TeamLayout;

	private Action? RefreshLowLevelTips;

	[StaticVariableRuleIgnore]
	private static int ROLE_TEAM_SIZE = 3;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	private void OnClickButton()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.QuickRoleSelectView))
		{
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.QuickRoleSelectView, GetRoleSelectViewData(), (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				UiManager.Instance.GetViewByName(EUiViewName.MowingTowerMainView)?.AddChildViewById(viewId);
			}
		});
	}

	private QuickRoleSelectViewData GetRoleSelectViewData()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CurrentTeamInfo.LevelInfo?.GetInstanceDungeonConfig(BelongTo);
		int num;
		InstanceDungeon valueOrDefault;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.FightFormationId;
		}
		int fightFormationId = num;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		List<RoleDataBase> list = new List<RoleDataBase>();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			if (roleInstance.GetRoleId() != 0)
			{
				list.Add(roleInstance);
			}
		}
		FightFormation value = fightFormationConfig.Value;
		int[] trialRoleArray = value.GetTrialRoleArray();
		foreach (int id in trialRoleArray)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			RoleModel instance = RoleModel.Instance;
			TrialRoleInfo value2 = trialRoleConfigByGroupId.Value;
			RoleDataBase roleDataById = instance.GetRoleDataById(value2.Id);
			list.Add(roleDataById);
		}
		(List<int>, List<int>) currentTeamMembers = CurrentTeamInfo.GetCurrentTeamMembers();
		List<int> list2;
		if (BelongTo == ETeamBelong.FirstPart)
		{
			(list2, _) = currentTeamMembers;
		}
		else
		{
			list2 = currentTeamMembers.Item2;
		}
		List<int> list3 = list2;
		QuickRoleSelectViewData quickRoleSelectViewData = new QuickRoleSelectViewData(EFilterSortGroupId.EditFormation, list3.ToArray(), list);
		MowingTowerModel.Instance.CurrentOptionArea = (int)BelongTo;
		MowingTowerModel instance2 = MowingTowerModel.Instance;
		List<int> otherHalfAreaRoleList;
		if (BelongTo != ETeamBelong.FirstPart)
		{
			(otherHalfAreaRoleList, _) = currentTeamMembers;
		}
		else
		{
			otherHalfAreaRoleList = currentTeamMembers.Item2;
		}
		instance2.OtherHalfAreaRoleList = otherHalfAreaRoleList;
		Nullable val2 = CurrentTeamInfo.LevelInfo?.GetConfig();
		MowingTowerModel instance3 = MowingTowerModel.Instance;
		int[] addLevel;
		if (!val2.HasValue)
		{
			addLevel = new int[2] { -1, -1 };
		}
		else
		{
			MowTowerLevelsRe value3 = val2.Value;
			addLevel = value3.GetMowTowerLevelArray();
		}
		instance3.AddLevel = addLevel;
		quickRoleSelectViewData.OnHideFinish = () =>
		{
			MowingTowerModel.Instance.CurrentOptionArea = -1;
			MowingTowerModel.Instance.OtherHalfAreaRoleList = new List<int>();
			MowingTowerModel.Instance.AddLevel = new int[2] { -1, -1 };
		};
		quickRoleSelectViewData.OnConfirm = OnEnsureFormation;
		List<int> list4 = list3;
		List<int> list5 = new List<int>();
		for (int num2 = 0; num2 < list4.Count; num2++)
		{
			int num3 = list4[num2];
			if (num3 != 0)
			{
				list5.Add(num3);
			}
		}
		quickRoleSelectViewData.SelectedRoleList = list5.ToArray();
		Nullable val3 = CurrentTeamInfo.LevelInfo?.GetInstanceDungeonConfig(BelongTo);
		BattleTeamDungeonContext context = BattleTeamModel.Instance.Context;
		int value4;
		if (!val3.HasValue)
		{
			value4 = 0;
		}
		else
		{
			valueOrDefault = val3.GetValueOrDefault();
			value4 = valueOrDefault.Id;
		}
		context.SetInstanceDungeonId(value4);
		return quickRoleSelectViewData;
	}

	private void OnEnsureFormation(int[] roleIdList)
	{
		for (int i = 0; i < ROLE_TEAM_SIZE; i++)
		{
			CurrentTeamInfo.SetIndexTeamMembers(BelongTo, i, 0);
		}
		for (int j = 0; j < roleIdList.Length; j++)
		{
			int roleId = roleIdList[j];
			CurrentTeamInfo.SetIndexTeamMembers(BelongTo, j, roleId);
		}
		CurrentTeamInfo.ReSortTeamMembers(BelongTo);
		OnSelectTeamRole();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TeamRoleItem CreateTeamRoleItem()
	{
		return new TeamRoleItem();
	}

	public void RefreshTeamRole(MowingTowerTeamInfo teamInfo, ETeamBelong belongTo)
	{
		CurrentTeamInfo = teamInfo;
		BelongTo = belongTo;
		(List<int>, List<int>) currentTeamMembers = teamInfo.GetCurrentTeamMembers();
		List<int> list;
		if (belongTo == ETeamBelong.FirstPart)
		{
			(list, _) = currentTeamMembers;
		}
		else
		{
			list = currentTeamMembers.Item2;
		}
		List<int> list2 = list;
		int num = 3;
		List<TeamData> list3 = new List<TeamData>();
		for (int i = 0; i < list2.Count; i++)
		{
			int roleId = list2[i];
			list3.Add(new TeamData
			{
				RoleId = roleId,
				TeamInfo = teamInfo,
				BelongTo = belongTo,
				OnSelectRole = OnSelectTeamRole
			});
		}
		while (list3.Count < num)
		{
			list3.Add(new TeamData
			{
				RoleId = 0,
				TeamInfo = teamInfo,
				BelongTo = belongTo,
				OnSelectRole = OnSelectTeamRole
			});
		}
		TeamLayout.RefreshByData(list3);
		RefreshElementItem();
		RefreshLevelText();
	}

	private void RefreshElementItem()
	{
		for (int i = 0; i < ElementItemArray.Count; i++)
		{
			ElementItemArray[i].SetActive(visibility: false);
		}
		int[] recommendElementIdArray = CurrentTeamInfo.GetCurrentSelectLevel().GetRecommendElementIdArray(BelongTo);
		for (int j = 0; j < recommendElementIdArray.Length; j++)
		{
			if (recommendElementIdArray[j] != 0)
			{
				ElementItemArray[j].SetActive(visibility: true);
				ElementItemArray[j].Refresh(recommendElementIdArray[j], isSelected: false, j);
			}
		}
		string textStringId = ((recommendElementIdArray.Length != 0) ? "BossRushRecommendElement" : "BossRushRecommendElementNone");
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
	}

	private void RefreshLevelText()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BossRushRecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentTeamInfo.GetRecommendLevel().ToString()));
	}

	private void OnSelectTeamRole()
	{
		RefreshLowLevelTips?.Invoke();
		RefreshTeamRole(CurrentTeamInfo, BelongTo);
	}

	public void BindRefreshLowLevelTips(Action func)
	{
		RefreshLowLevelTips = func;
	}
}
