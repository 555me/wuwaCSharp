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

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class TeamItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamItem teamItem = _003C_003E4__this;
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
						goto IL_011b;
					}
					teamItem.ElementItem1 = new CommonElementItem();
					teamItem.ElementItem2 = new CommonElementItem();
					CommonElementItem? elementItem = teamItem.ElementItem1;
					AActor owner = ((UActorComponent)teamItem.GetItem(3)).GetOwner();
					val2 = elementItem.CreateByActorAsync((owner is AUIBaseActor) ? owner : null);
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
				teamItem.ElementItem1.SetActive(visibility: true);
				CommonElementItem? elementItem2 = teamItem.ElementItem2;
				AActor owner2 = ((UActorComponent)teamItem.GetItem(4)).GetOwner();
				val2 = elementItem2.CreateByActorAsync((owner2 is AUIBaseActor) ? owner2 : null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_011b;
				IL_011b:
				val.GetResult();
				teamItem.ElementItem2.SetActive(visibility: true);
				teamItem.ElementItemArray.Add(teamItem.ElementItem1);
				teamItem.ElementItemArray.Add(teamItem.ElementItem2);
				teamItem.TeamLayout = new GenericLayout<BossRushTeamRoleItem, BossRushTeamData>((UUILayoutBase)(object)teamItem.GetHorizontalLayout(5), teamItem.CreateTeamRoleItem);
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

	private CommonElementItem? ElementItem1;

	private CommonElementItem? ElementItem2;

	private readonly List<CommonElementItem> ElementItemArray = new List<CommonElementItem>();

	private Action? OnChangeRoleCallBack;

	protected BossRushTeamInfo? CurrentTeamData;

	private GenericLayout<BossRushTeamRoleItem, BossRushTeamData>? TeamLayout;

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
		UiManager.Instance.OpenView(EUiViewName.MultiTeamRoleSelectView, GetSelectViewData());
	}

	private MultiTeamRoleSelectData GetSelectViewData()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (roleInstance.GetRoleId() != 0)
			{
				MultiTeamRoleGridData item = MultiTeamRoleGridData.Phrase(roleInstance, isRecommend: false, isHighlight: false);
				list.Add(item);
			}
		}
		List<MultiTeamRoleGridData> list2 = new List<MultiTeamRoleGridData>();
		if (CurrentTeamData == null || CurrentTeamData.LevelInfo == null)
		{
			return CreateMultiTeamRoleSelectData(new List<MultiTeamRoleData>(), list);
		}
		InstanceDungeon value = CurrentTeamData.LevelInfo.GetInstanceDungeonConfig().Value;
		int fightFormationId = value.FightFormationId;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		if (fightFormationConfig.HasValue)
		{
			FightFormation value2 = fightFormationConfig.Value;
			int[] array2 = value2.TrialRole();
			foreach (int id in array2)
			{
				Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
				if (trialRoleConfigByGroupId.HasValue)
				{
					RoleModel instance = RoleModel.Instance;
					TrialRoleInfo value3 = trialRoleConfigByGroupId.Value;
					RoleDataBase roleDataById = instance.GetRoleDataById(value3.Id);
					if (roleDataById != null)
					{
						list2.Add(MultiTeamRoleGridData.Phrase(roleDataById, isRecommend: false, isHighlight: false));
					}
				}
			}
		}
		MultiTeamRoleData item2 = MultiTeamRoleData.Phrase("BossRushNormalRole", list);
		List<MultiTeamRoleData> list3 = new List<MultiTeamRoleData>();
		if (list2.Count > 0)
		{
			MultiTeamRoleData item3 = MultiTeamRoleData.Phrase("BossRushTrailRole", list2);
			list3.Add(item3);
		}
		list3.Add(item2);
		MultiTeamRoleSelectData multiTeamRoleSelectData = MultiTeamRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 3, CurrentTeamData.GetCurrentTeamMembers(), null, null, (int[] idList, int[] tagList) =>
		{
			for (int j = 0; j < idList.Length; j++)
			{
				int roleId = idList[j];
				CurrentTeamData.SetIndexTeamMembers(j, roleId);
			}
			CurrentTeamData.ReSortTeamMembers();
			Refresh(CurrentTeamData);
			OnChangeRoleCallBack?.Invoke();
		}, null, list3);
		multiTeamRoleSelectData.IfCanSelectCheck = IfCanSelectCheck;
		return multiTeamRoleSelectData;
	}

	private MultiTeamRoleSelectData CreateMultiTeamRoleSelectData(List<MultiTeamRoleData> teamRoleDataList, List<MultiTeamRoleGridData> currentRoleTeamRoleGridData)
	{
		MultiTeamRoleData item = MultiTeamRoleData.Phrase("BossRushNormalRole", currentRoleTeamRoleGridData);
		teamRoleDataList.Add(item);
		return MultiTeamRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 3, CurrentTeamData?.GetCurrentTeamMembers() ?? new int[0], null, null, (int[] idList, int[] tagList) =>
		{
			if (CurrentTeamData != null)
			{
				for (int i = 0; i < idList.Length; i++)
				{
					int roleId = idList[i];
					CurrentTeamData.SetIndexTeamMembers(i, roleId);
				}
				CurrentTeamData.ReSortTeamMembers();
				Refresh(CurrentTeamData);
				OnChangeRoleCallBack?.Invoke();
			}
		}, null, teamRoleDataList);
	}

	public void BindOnSelectRoleCall(Action callBack)
	{
		OnChangeRoleCallBack = callBack;
	}

	private bool IfCanSelectCheck(int roleConfigId, int[] selectedRoleList)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (Array.IndexOf(selectedRoleList, roleConfigId) >= 0)
		{
			return true;
		}
		if (CurrentTeamData == null || CurrentTeamData.LevelInfo == null)
		{
			return false;
		}
		InstanceDungeon value = CurrentTeamData.LevelInfo.GetInstanceDungeonConfig().Value;
		int fightFormationId = value.FightFormationId;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		if (!fightFormationConfig.HasValue)
		{
			return false;
		}
		int num = roleConfigId;
		FightFormation value2 = fightFormationConfig.Value;
		int[] array = value2.TrialRole();
		TrialRoleInfo value3;
		foreach (int id in array)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			if (trialRoleConfigByGroupId.HasValue)
			{
				value3 = trialRoleConfigByGroupId.Value;
				if (value3.Id == roleConfigId)
				{
					value3 = trialRoleConfigByGroupId.Value;
					num = value3.ParentId;
					break;
				}
			}
		}
		if (num != roleConfigId && Array.IndexOf(selectedRoleList, num) >= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushSameFormation");
			return false;
		}
		array = selectedRoleList;
		foreach (int num2 in array)
		{
			int num3 = num2;
			Nullable trialRoleConfigByGroupId2 = RoleConfig.Instance.GetTrialRoleConfigByGroupId(num2);
			if (trialRoleConfigByGroupId2.HasValue)
			{
				value3 = trialRoleConfigByGroupId2.Value;
				num3 = value3.ParentId;
			}
			if (num3 == num)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("BossRushSameFormation");
				return false;
			}
		}
		return true;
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

	private BossRushTeamRoleItem CreateTeamRoleItem()
	{
		return new BossRushTeamRoleItem();
	}

	public void Refresh(BossRushTeamInfo data)
	{
		CurrentTeamData = data;
		RefreshRecommendLevelText(data);
		RefreshElementItem(data);
		RefreshTeamRole(data);
		RefreshRecommendElementText(data);
	}

	private void RefreshRecommendElementText(BossRushTeamInfo data)
	{
		if (data != null && data.GetCurrentSelectLevel() != null)
		{
			string textStringId = ((data.GetCurrentSelectLevel().GetRecommendElementIdArray().Length != 0) ? "BossRushRecommendElement" : "BossRushRecommendElementNone");
			LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
		}
	}

	private void RefreshRecommendLevelText(BossRushTeamInfo data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BossRushRecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(data.GetRecommendLevel().ToString()));
	}

	private void RefreshElementItem(BossRushTeamInfo data)
	{
		foreach (CommonElementItem item in ElementItemArray)
		{
			item.SetActive(visibility: false);
		}
		if (data == null || data.GetCurrentSelectLevel() == null)
		{
			return;
		}
		int[] recommendElementIdArray = data.GetCurrentSelectLevel().GetRecommendElementIdArray();
		for (int i = 0; i < recommendElementIdArray.Length; i++)
		{
			if (recommendElementIdArray[i] != 0 && i < ElementItemArray.Count)
			{
				ElementItemArray[i].SetActive(visibility: true);
				ElementItemArray[i].Refresh(recommendElementIdArray[i], isSelected: false, i);
			}
		}
	}

	private void OnSelectTeamRole()
	{
		OnChangeRoleCallBack?.Invoke();
	}

	public void RefreshTeamRole(BossRushTeamInfo data)
	{
		if (data != null && TeamLayout != null)
		{
			int[] currentTeamMembers = data.GetCurrentTeamMembers();
			int num = 3;
			List<BossRushTeamData> list = new List<BossRushTeamData>();
			int[] array = currentTeamMembers;
			foreach (int roleId in array)
			{
				list.Add(new BossRushTeamData
				{
					RoleId = roleId,
					TeamInfo = data,
					OnSelectRole = OnSelectTeamRole
				});
			}
			while (list.Count < num)
			{
				list.Add(new BossRushTeamData
				{
					RoleId = 0,
					TeamInfo = data,
					OnSelectRole = OnSelectTeamRole
				});
			}
			TeamLayout.RefreshByData(list);
		}
	}
}
