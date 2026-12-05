using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerDescView : UiViewBase
{
	private static class EChildType
	{
		public const int ItemCaption = 0;

		public const int ItemRootLeft = 1;

		public const int ScrollBarRight = 2;

		public const int BtnMask = 3;

		public const int BtnReset = 4;

		public const int BtnChallenge = 5;

		public const int BtnTeamRecommend = 6;

		public const int ItemRootTeam = 7;

		public const int ItemMaskSet = 8;

		public const int ItemMaskTeam = 9;

		public const int BtnMask2 = 10;

		public const int ItemTeam = 11;

		public const int ItemTeamNull = 12;

		public const int ExchangeTeamButton = 13;

		public const int BtnSkillBranch = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerDescView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerDescView shipTowerDescView = _003C_003E4__this;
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
						goto IL_01d6;
					}
					shipTowerDescView.InitDataParam();
					shipTowerDescView.PopupCaption = new PopupCaptionItem(shipTowerDescView.GetItem(0));
					shipTowerDescView.PopupCaption.SetCloseCallBack(shipTowerDescView.CloseSelf);
					shipTowerDescView.PopupCaption.SetHelpBtnActive(state: false);
					shipTowerDescView.TeamPanel = new ShipTowerTeamPanel();
					val2 = shipTowerDescView.TeamPanel.Init(shipTowerDescView.GetItem(7), shipTowerDescView.StageData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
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
				shipTowerDescView.TeamPanel.RoleSelectCallBack = shipTowerDescView.OnRoleSelect;
				shipTowerDescView.TeamPanel.TeamSelectCallBack = shipTowerDescView.OnRoleTeamSelect;
				shipTowerDescView.TeamPanel.RoleListUpdateCallback = shipTowerDescView.OnRoleListUpdate;
				shipTowerDescView.TeamPanel.EmptyStateItem = shipTowerDescView.GetTeamEmptyItem();
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = shipTowerDescView.GetScrollViewWithScrollbar(2);
				Func<ShipTowerDescTeamItem> gridProxyCreateFunction = shipTowerDescView.CreateDescTeamItem;
				AActor owner = ((UActorComponent)shipTowerDescView.GetItem(11)).GetOwner();
				shipTowerDescView.DescTeamScroll = new GenericScrollViewNew<ShipTowerDescTeamItem, ShipTowerTeamData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				shipTowerDescView.DescLeftPanel = new ShipTowerDescLeftPanel();
				val2 = shipTowerDescView.DescLeftPanel.Init(shipTowerDescView.GetItem(1), shipTowerDescView.StageData);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_01d6;
				IL_01d6:
				val.GetResult();
				UUIButtonComponent button = shipTowerDescView.GetButton(4);
				UUIButtonComponent button2 = shipTowerDescView.GetButton(5);
				shipTowerDescView.BtnA = new ButtonItem((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
				shipTowerDescView.BtnB = new ButtonItem((button2 != null) ? ((ULGUIBehaviour)button2).RootUIComp.Get() : null);
				shipTowerDescView.UpdateChallengeType();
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

	private ShipTowerStageData StageData;

	private ShipTowerTeamPanel? TeamPanel;

	private PopupCaptionItem? PopupCaption;

	private GenericScrollViewNew<ShipTowerDescTeamItem, ShipTowerTeamData>? DescTeamScroll;

	private ShipTowerDescLeftPanel? DescLeftPanel;

	private ButtonItem BtnA;

	private ButtonItem BtnB;

	private ShipTowerTeamData? SelectedTeamData;

	public RoleDataBase? SelectedLeftRoleData;

	private EShipTowerDescBtnType ChallengeBtnType;

	private int? RoleDetailMainRoleId;

	private bool IsShowTeamPanel
	{
		get
		{
			return ShipTowerModel.Instance.IsShowLeftTeamPanel;
		}
		set
		{
			ShipTowerModel.Instance.IsShowLeftTeamPanel = value;
		}
	}

	public ShipTowerDescView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnBtnMaskClick)),
			(10, new Action(OnBtnMaskClick)),
			(6, new Action(OnBtnTeamRecommendClick)),
			(13, new Action(OnExchangeTeamClick)),
			(14, new Action(OnBtnSkillBranchClick))
		};
	}

	private void InitDataParam()
	{
		ShipTowerDescViewParams shipTowerDescViewParams = OpenParam as ShipTowerDescViewParams;
		StageData = ShipTowerModel.Instance.GetStageDataById(shipTowerDescViewParams.StageId);
		if (shipTowerDescViewParams.ApplyTeamEditStageId.HasValue && shipTowerDescViewParams.ApplyTeamEditStageId.Value != 0)
		{
			StageData.CopyTeamRoleToEdit(shipTowerDescViewParams.ApplyTeamEditStageId.Value);
		}
		else if (shipTowerDescViewParams.IsOpenCover != true)
		{
			StageData.UpdateToEdit();
		}
		IsShowTeamPanel = false;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CheckInitDataParam();
		RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.ShipTower);
		foreach (ShipTowerTeamData teamData in StageData.TeamDataList)
		{
			foreach (ShipTowerRoleData role in teamData.RoleList)
			{
				RoleModel.Instance.SetRoleSkillBranchGamePlayCache(role.RoleId, role.SkillBranchId, ESkillBranchCacheType.ShipTower);
			}
		}
	}

	private void CheckInitDataParam()
	{
		if ((OpenParam as ShipTowerDescViewParams)?.IsOpenCover == true)
		{
			ShipTowerModel.Instance.OpenViewCover(new ShipTowerCoverViewParams
			{
				StageData = StageData
			});
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.ShipTowerStageUpdate, CheckUpdateStageData);
		EventSystem.Instance.Add<int>(EEventName.ShipTowerSureResetStage, CheckUpdateStageData);
		EventSystem.Instance.Add<int>(EEventName.ShipTowerSureCoverChallenge, CheckUpdateStageData);
		EventSystem.Instance.Add<int>(EEventName.ShipTowerTeamRecommendApplyFinish, EventShipTowerTeamRecommendApplyFinish);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ShipTowerStageUpdate, (Delegate)new Action<int>(CheckUpdateStageData));
		EventSystem.Instance.Remove(EEventName.ShipTowerSureResetStage, (Delegate)new Action<int>(CheckUpdateStageData));
		EventSystem.Instance.Remove(EEventName.ShipTowerSureCoverChallenge, (Delegate)new Action<int>(CheckUpdateStageData));
		EventSystem.Instance.Remove(EEventName.ShipTowerTeamRecommendApplyFinish, (Delegate)new Action<int>(EventShipTowerTeamRecommendApplyFinish));
		EventSystem.Instance.Remove(EEventName.OnRoleSkillBranchInGamePlayChanged, (Delegate)new Action<int>(OnRoleSkillBranchChanged));
	}

	protected override void OnBeforeShow()
	{
		if (RoleDetailMainRoleId.HasValue && RoleModel.Instance.GetCurSelectMainRoleId() != RoleDetailMainRoleId.Value)
		{
			RoleDetailMainRoleId = null;
			StageData.UpdateMainRoleToEdit();
			SelectTeamDataRoleUpdate();
			TeamPanel?.UpdateRoleListByMainRoleChange();
		}
		UpdateData();
		if (!StageData.ProtoIsPassed)
		{
			PlaySequence("Tips");
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (ShipTowerModel.Instance.ChallengeStageData != StageData)
		{
			StageData?.UpdateToEdit();
		}
	}

	private void UpdateData()
	{
		UpdateChallengeType();
		DescTeamScroll?.RefreshByData(StageData.TeamDataList, null, playGridAnim: true);
		if (IsShowTeamPanel)
		{
			ShowTeamPanel();
		}
		else
		{
			ShowLeftPanel();
		}
		UpdateSkillBranchBtn();
	}

	private void UpdateChallengeType()
	{
		bool flag = StageData.CanReset();
		ChallengeBtnType = (flag ? EShipTowerDescBtnType.AgainChallenge : EShipTowerDescBtnType.StartChallenge);
	}

	private void OnBtnMaskClick()
	{
		ShowLeftPanel();
	}

	private void OnBtnResetClick()
	{
		ShipTowerModel.Instance.OpenViewReset(new ShipTowerResetViewParams
		{
			StageData = StageData
		});
	}

	private void OnBtnChallengeClick()
	{
		StageData.StartChallenge();
	}

	private void OnBtnRoleDetailClick()
	{
		TeamPanel?.UpdateRoleListFilter();
		List<int> list = TeamPanel?.GetRoleIdList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		int? roleDetailMainRoleId = null;
		foreach (int item in list)
		{
			if (RoleModel.Instance.IsMainRole(item))
			{
				roleDetailMainRoleId = item;
				break;
			}
		}
		RoleDetailMainRoleId = roleDetailMainRoleId;
		RoleController.Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			RoleIdList = list,
			TeamPositionType = ETeamPositionType.EditFormation
		});
	}

	private void OnBtnAgainChallengeClick()
	{
		StageData.StartChallenge();
	}

	private void OnBtnTeamRecommendClick()
	{
		StageData.OpenViewTeamRecommend();
	}

	private void OnExchangeTeamClick()
	{
		StageData.ExchangeTeamData();
		UpdateData();
		int id = StageData.Id;
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.ShipTowerExchangeInstId);
		if (hashSet == null || !hashSet.Contains(id))
		{
			if (hashSet != null)
			{
				hashSet.Add(id);
			}
			else
			{
				hashSet = new HashSet<int> { id };
			}
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.ShipTowerExchangeInstId, hashSet);
			ShipTowerSwitch shipTowerSwitch = new ShipTowerSwitch();
			shipTowerSwitch.i_inst_id = id;
			LogReportController.Instance.LogReport(shipTowerSwitch);
		}
	}

	private void ShowTeamPanel()
	{
		if (!IsShowTeamPanel)
		{
			PlaySequence("Team");
		}
		IsShowTeamPanel = true;
		DescLeftPanel?.SetActive(visibility: false);
		TeamPanel?.UpdateViewAndShow(SelectedTeamData);
		UpdateRoleDetailBtn();
		UpdateBtnInfo(BtnB, ChallengeBtnType, StageData.IsUnLocked());
		SetBtnMaskActive(active: true);
	}

	private void UpdateRoleDetailBtn()
	{
		List<int> list = TeamPanel?.GetRoleIdList();
		UpdateBtnInfo(BtnA, EShipTowerDescBtnType.RoleDetail, list != null && list.Count > 0);
	}

	private void ShowLeftPanel()
	{
		IsShowTeamPanel = false;
		TeamPanel?.SetActive(visibility: false);
		DescLeftPanel?.UpdateViewAndShow(StageData);
		UpdateBtnInfo(BtnA, EShipTowerDescBtnType.Reset, StageData.CanReset());
		UpdateBtnInfo(BtnB, ChallengeBtnType, StageData.IsUnLocked());
		SetBtnMaskActive(active: false);
		UUIItem? teamEmptyItem = GetTeamEmptyItem();
		if (teamEmptyItem != null)
		{
			teamEmptyItem.SetUIActive(false);
		}
	}

	private void SetBtnMaskActive(bool active)
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(active);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(active);
		}
		if (SelectedTeamData != null)
		{
			if (active)
			{
				NormalOtherTeam();
			}
			else
			{
				GetSelectDescTeamItem()?.SetTeamToggleIsSelect(isSelect: false);
			}
		}
	}

	private UUIItem? GetTeamEmptyItem()
	{
		return GetItem(12);
	}

	private void NormalOtherTeam()
	{
		for (int i = 0; i < StageData.TeamDataList.Count; i++)
		{
			if (i != SelectedTeamData?.Index)
			{
				(DescTeamScroll?.GetScrollItemByIndex(i))?.SetTeamToggleIsSelect(isSelect: false);
			}
		}
	}

	private ShipTowerDescTeamItem? GetSelectDescTeamItem()
	{
		if (SelectedTeamData == null)
		{
			return null;
		}
		int index = SelectedTeamData.Index;
		return DescTeamScroll?.GetScrollItemByIndex(index);
	}

	private ShipTowerDescTeamItem CreateDescTeamItem()
	{
		return new ShipTowerDescTeamItem
		{
			RoleClickCallBack = OnRoleClick,
			BuffClickCallBack = OnBuffClick,
			MechanismClickCallBack = OnMechanismClick
		};
	}

	public void OnRoleClick(ShipTowerTeamData data)
	{
		SelectedTeamData = data;
		SelectTeamDataRoleUpdate();
		ShowTeamPanel();
	}

	private void SelectTeamDataRoleUpdate()
	{
		if (SelectedTeamData != null)
		{
			SelectedTeamData.UpdateRoleListToRoleSelectModel();
			StageData.UpdateCurSelectTeamIndex(SelectedTeamData.Index);
			StageData.UpdateOtherTeamRoleToModel(SelectedTeamData.Index);
			StageData.UpdateAllTeamRoleToModel();
		}
	}

	private void OnBuffClick(ShipTowerTeamData teamData)
	{
		ShipTowerModel.Instance.OpenViewBuff(new ShipTowerBuffViewParams
		{
			BuffId = teamData.BuffDataEdit?.Id,
			StageId = StageData.Id,
			OperationType = EShipTowerBuffOperationType.Use,
			TeamData = teamData,
			OnUseBuff = OnUseBuff
		});
	}

	private void OnMechanismClick(ShipTowerTeamData teamData)
	{
		StageData.OpenViewMonsterDesc(teamData.InstId);
	}

	private void OnUseBuff(ShipTowerBuffData buffData, ShipTowerTeamData? teamData)
	{
		teamData?.UseBuff(buffData);
		int index = teamData?.Index ?? (-1);
		DescTeamScroll?.GetScrollItemByIndex(index)?.UpdateBuff();
		UiManager.Instance.CloseView(EUiViewName.ShipTowerBuffView);
	}

	private void UpdateBtnInfo(ButtonItem btn, EShipTowerDescBtnType btnType, bool isShow = true)
	{
		btn.SetActive(isShow);
		if (!isShow)
		{
			return;
		}
		switch (btnType)
		{
		case EShipTowerDescBtnType.RoleDetail:
			SetBtnText(btn, "GhostShipBtn_Text1");
			btn.SetFunction((int _) =>
			{
				OnBtnRoleDetailClick();
			});
			break;
		case EShipTowerDescBtnType.StartChallenge:
			SetBtnText(btn, "GhostShipBtn_Text2");
			btn.SetFunction((int _) =>
			{
				OnBtnChallengeClick();
			});
			break;
		case EShipTowerDescBtnType.Reset:
			SetBtnText(btn, "GhostShipBtn_Text3");
			btn.SetFunction((int _) =>
			{
				OnBtnResetClick();
			});
			break;
		case EShipTowerDescBtnType.AgainChallenge:
			SetBtnText(btn, "GhostShipBtn_Text4");
			btn.SetFunction((int _) =>
			{
				OnBtnAgainChallengeClick();
			});
			break;
		}
	}

	private void SetBtnText(ButtonItem btn, string textKey)
	{
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(textKey, textKey);
		btn.SetText(multiTextByKey);
	}

	private void OnRoleSelect(RoleDataBase roleData)
	{
		SelectedLeftRoleData = roleData;
		if (SelectedTeamData != null)
		{
			int index = SelectedTeamData.Index;
			int dataId = roleData.GetDataId();
			bool flag = ShipTowerModel.Instance.IsOtherTeamRoleData(dataId);
			SelectedTeamData.UpdateRoleListByModel();
			if (flag)
			{
				StageData.UpdateOtherTeamRoleRepeat(index, dataId);
			}
			StageData.UpdateAllTeamRoleToModel();
			DescTeamScroll?.RefreshByData(StageData.TeamDataList);
			UpdateSkillBranchBtn();
		}
	}

	private void OnRoleTeamSelect(FormationData formationData)
	{
		if (SelectedTeamData == null)
		{
			return;
		}
		int index = SelectedTeamData.Index;
		ShipTowerTeamData shipTowerTeamData = StageData.TeamDataList[index];
		foreach (ShipTowerRoleData role in shipTowerTeamData.RoleList)
		{
			if (RoleModel.Instance.IsRoleHasBranch(role.RoleIdEdit))
			{
				int roleCurrentBranchId = RoleModel.Instance.GetRoleCurrentBranchId(role.RoleIdEdit);
				RoleModel.Instance.SetRoleSkillBranchGamePlayCache(role.RoleIdEdit, roleCurrentBranchId, ESkillBranchCacheType.ShipTower);
			}
		}
		shipTowerTeamData.UpdateRoleListByFormationData(formationData);
		StageData.UpdateOtherTeamRoleRepeat(index);
		StageData.UpdateAllTeamRoleToModel();
		TeamPanel?.OnlyUpdateTeamList();
		DescTeamScroll?.RefreshByData(StageData.TeamDataList);
		UpdateSkillBranchBtn();
	}

	private void OnRoleListUpdate()
	{
		if (IsShowTeamPanel)
		{
			UpdateRoleDetailBtn();
		}
	}

	private void CheckUpdateStageData(int id)
	{
		if (StageData.Id == id)
		{
			if (SelectedTeamData != null)
			{
				SelectTeamDataRoleUpdate();
			}
			UpdateData();
		}
	}

	private void EventShipTowerTeamRecommendApplyFinish(int id)
	{
		if (StageData.Id == id)
		{
			if (IsShowTeamPanel && SelectedTeamData != null)
			{
				SelectedTeamData.UpdateRoleListToRoleSelectModel();
				StageData.UpdateOtherTeamRoleToModel(SelectedTeamData.Index);
				StageData.UpdateAllTeamRoleToModel();
			}
			UpdateData();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		switch (configParams[0])
		{
		case "TabCompRight":
			return TeamPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "Desc":
		case "Item":
		case "TeamAndItem":
		case "TeamAndItemOuter":
		{
			if (configParams.Length != 2 || !int.TryParse(configParams[1], out var result))
			{
				return null;
			}
			return (DescTeamScroll?.GetScrollItemByIndex(result))?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		default:
			return null;
		}
	}

	private void OnBtnSkillBranchClick()
	{
		RoleSkillBranchPopViewParams roleSkillBranchPopViewParams = BuildSkillBranchPopViewParams();
		roleSkillBranchPopViewParams.PreferredTabIndex = SelectedTeamData?.Index;
		UiManager.Instance.OpenView(EUiViewName.RoleSkillBranchPopView, roleSkillBranchPopViewParams);
	}

	private RoleSkillBranchPopViewParams BuildSkillBranchPopViewParams()
	{
		RoleSkillBranchPopViewParams roleSkillBranchPopViewParams = new RoleSkillBranchPopViewParams();
		List<List<int>> list = new List<List<int>>();
		foreach (ShipTowerTeamData teamData in StageData.TeamDataList)
		{
			List<int> list2 = new List<int>();
			foreach (ShipTowerRoleData useRole in teamData.GetUseRoleList())
			{
				list2.Add(useRole.RoleIdEdit);
			}
			list.Add(list2);
		}
		int[][] array = new int[list.Count][];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = list[i].ToArray();
		}
		roleSkillBranchPopViewParams.Load(array);
		return roleSkillBranchPopViewParams;
	}

	private bool CheckHasSkillBranchInRoleEdit()
	{
		foreach (ShipTowerTeamData teamData in StageData.TeamDataList)
		{
			foreach (ShipTowerRoleData useRole in teamData.GetUseRoleList())
			{
				if (useRole.RoleIdEdit > 0 && RoleModel.Instance.IsRoleHasBranch(useRole.RoleIdEdit))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void UpdateSkillBranchBtn()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CheckHasSkillBranchInRoleEdit();
		UUIButtonComponent? button = GetButton(14);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void OnRoleSkillBranchChanged(int roleId)
	{
		TeamPanel?.RefreshRole(roleId);
		DescTeamScroll?.RefreshByData(StageData.TeamDataList);
	}
}
