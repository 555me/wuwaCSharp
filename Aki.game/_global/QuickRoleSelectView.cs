using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class QuickRoleSelectView : UiViewBase
{
	public enum EComponentType
	{
		ConfirmButtonInteractionGroup,
		RoleScroll,
		ConfirmText,
		ConfirmButton,
		CloseButton,
		BottomGroup,
		TeamRoleOne,
		TeamRoleTwo,
		FilterSortEntrance,
		TipsText,
		RoleItem,
		NoneRoleTips,
		DetailButton,
		LoadingItem,
		DisableClickMask,
		BottomTipsText,
		ItemYellowTipPanel,
		TextYellowTip
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__11_1;

		public static Comparison<RoleDataBase> _003C_003E9__18_0;

		internal void _003CShowLoading_003Eb__11_1(float _)
		{
			UiManager.Instance.ResetToBattleView();
		}

		internal int _003CRefreshRoleList_003Eb__18_0(RoleDataBase a, RoleDataBase b)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			RoleInfo roleConfig = b.GetRoleConfig();
			int priority = roleConfig.Priority;
			roleConfig = a.GetRoleConfig();
			return priority - roleConfig.Priority;
		}
	}

	protected QuickRoleSelectViewData? Data;

	protected FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	protected LoopScrollView<TeamRoleGrid, RoleDataBase>? RoleScrollView;

	protected List<RoleDataBase>? RoleList;

	protected TimerHandle? DelayLoadingTimer;

	protected TimerHandle? AutoCloseTimer;

	protected UiSequencePlayer? LoadingSequencePlayer;

	private int LastAddFormationRoleId;

	public QuickRoleSelectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIInteractionGroup)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(ConfirmClick)),
			(4, new Action(BackClick)),
			(12, new Action(OnDetailClick))
		};
	}

	private void ConfirmClick()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<int> list = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				list.Add(value.GetDataId());
			}
		}
		Func<int[], bool> func = Data?.CanConfirm;
		if (func != null && !func(list.ToArray()))
		{
			return;
		}
		if (Data?.OnWaitLoadingConfirm != null)
		{
			ShowLoading();
			QuickRoleSelectViewData? data = Data;
			if (data != null)
			{
				UniTaskExtensions.ContinueWith(data.OnWaitLoadingConfirm(list), (Action)(() =>
				{
					CloseMe();
				}));
			}
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.TowerDefenseBeforeConfirmQuickRoleSelect);
			Data?.OnConfirm?.Invoke(list.ToArray());
			EventSystem.Instance.Emit(EEventName.TowerDefenseBeforeConfirmQuickRoleSelect);
			UiManager.Instance.CloseView(ViewInfo.Name);
		}
	}

	private void ShowLoading()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		if (DelayLoadingTimer == null)
		{
			GetItem(14).SetUIActive(true);
			DelayLoadingTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				UUIButtonComponent? button = GetButton(4);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
				UUIItem? item = GetItem(13);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				LoadingSequencePlayer?.PlaySequence("Progressing");
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		if (AutoCloseTimer != null)
		{
			return;
		}
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__11_1;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				UiManager.Instance.ResetToBattleView();
			};
			_003C_003Ec._003C_003E9__11_1 = val2;
			val = val2;
		}
		AutoCloseTimer = gameplayTimeInstance.Delay(val, 30000f, (Stat)null, (string)null, true, 1f);
	}

	private void BackClick()
	{
		Data?.OnBack?.Invoke();
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnDetailClick()
	{
		int num = LastAddFormationRoleId;
		List<int> list = new List<int>(RoleSelectModel.Instance.SelectedRoleSet);
		if (list.Count > 0 && num == 0)
		{
			num = list[list.Count - 1];
		}
		List<int> list2;
		if (num < 100000)
		{
			list2 = RoleModel.Instance.GetRoleIdList();
		}
		else
		{
			int num2 = 1;
			list2 = new List<int>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<int> span = CollectionsMarshal.AsSpan(list2);
			int index = 0;
			span[index] = num;
		}
		List<int> roleIdList = list2;
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, num, roleIdList, null, (bool success, int _) =>
		{
			if (success)
			{
				EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
				EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
				RoleModel.Instance.StartRecordRoleSkillBranchChangeRequest();
			}
		});
	}

	private void OnCloseView(EUiViewName viewName, int i)
	{
		if (!(viewName == EUiViewName.RoleRootView))
		{
			return;
		}
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		List<int> list = RoleModel.Instance.StopRecordRoleSkillBranchChangeRequest();
		if (list.Count <= 0 || RoleScrollView == null || RoleList == null)
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			int num = list[j];
			for (int k = 0; k < RoleList.Count; k++)
			{
				if (RoleList[k].GetDataId() == num)
				{
					RoleScrollView.RefreshGridProxy(k);
					break;
				}
			}
		}
	}

	private void OnRoleChangeEnd()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		Data = OpenParam as QuickRoleSelectViewData;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		RoleScrollView = new LoopScrollView<TeamRoleGrid, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		LoadingSequencePlayer = new UiSequencePlayer(GetItem(13));
		UUIText text = GetText(15);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(MowingTowerModel.Instance.CurrentOptionArea != -1);
		}
		int[] addLevel = MowingTowerModel.Instance.AddLevel;
		if (addLevel != null && addLevel.Length != 0)
		{
			int num = addLevel[0];
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "MowTower_LevelTips", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num }));
		}
		bool flag = Data != null && !string.IsNullOrEmpty(Data.YellowTipText);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(Data.ShowDetailButton && !flag);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (Data != null && !string.IsNullOrEmpty(Data.YellowTipText))
		{
			UUIText? text2 = GetText(17);
			if (text2 != null)
			{
				text2.SetText(Data.YellowTipText, true);
			}
		}
		RefreshRoleList();
	}

	protected void RefreshRoleList()
	{
		RoleList = Data?.RoleList;
		int[] array = Data?.SelectedRoleList;
		RoleSelectModel.Instance.ClearData();
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		if (array != null && RoleList != null)
		{
			for (int i = 1; i <= 3 && i <= array.Length; i++)
			{
				int num = array[i - 1];
				foreach (RoleDataBase role in RoleList)
				{
					if (role.GetDataId() == num)
					{
						roleIndexMap[i] = role;
						selectedRoleSet.Add(role.GetDataId());
						break;
					}
				}
			}
		}
		if (Data != null && Data.UseWay.HasValue && RoleList != null)
		{
			UUIItem item = GetItem(8);
			FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(item, UpdateRoleList);
			RoleList.Sort((RoleDataBase a, RoleDataBase b) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				RoleInfo roleConfig = b.GetRoleConfig();
				int priority = roleConfig.Priority;
				roleConfig = a.GetRoleConfig();
				return priority - roleConfig.Priority;
			});
			FilterSortEntrance.UpdateData(Data.UseWay.Value, RoleList);
			GetItem(5).SetUIActive(false);
			((UUIItem)GetText(9)).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "FastFormation_Finish");
			RefreshConfirmBtn();
		}
	}

	protected override void OnBeforeDestroy()
	{
		Data?.OnHideFinish?.Invoke();
		Data = null;
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
		RoleScrollView?.ClearGridProxies();
		RoleScrollView = null;
		RoleList?.Clear();
		RoleList = null;
		if (DelayLoadingTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayLoadingTimer);
			DelayLoadingTimer = null;
		}
		if (AutoCloseTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AutoCloseTimer);
			AutoCloseTimer = null;
		}
	}

	private TeamRoleGrid OnGridProxyCreate()
	{
		TeamRoleGrid teamRoleGrid = new TeamRoleGrid();
		teamRoleGrid.IsShowGray = IsShowGray;
		teamRoleGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		teamRoleGrid.BindOnCanExecuteChange(CanExecuteChange);
		return teamRoleGrid;
	}

	protected bool IsShowGray(int roleId)
	{
		QuickRoleSelectViewData? data = Data;
		if (data != null && data.CanUseSpecialTrialRole)
		{
			return !RoleUtils.IsSpecialTrialRole(roleId);
		}
		return true;
	}

	protected void ToggleFunction(MediumItemGridExtendCallback @params)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		if (!(@params.Data is RoleDataBase roleDataBase))
		{
			return;
		}
		if ((int)@params.State == 0)
		{
			foreach (KeyValuePair<int, RoleDataBase> item in new List<KeyValuePair<int, RoleDataBase>>(roleIndexMap))
			{
				if (item.Value == roleDataBase)
				{
					roleIndexMap.Remove(item.Key);
					selectedRoleSet.Remove(roleDataBase.GetDataId());
					LastAddFormationRoleId = 0;
					break;
				}
			}
		}
		else if ((int)@params.State == 1)
		{
			for (int i = 1; i <= 3; i++)
			{
				if (!roleIndexMap.ContainsKey(i))
				{
					roleIndexMap[i] = roleDataBase;
					selectedRoleSet.Add(roleDataBase.GetDataId());
					LastAddFormationRoleId = roleDataBase.GetDataId();
					break;
				}
			}
		}
		if (RoleList != null && RoleScrollView != null)
		{
			int gridIndex = RoleList.IndexOf(roleDataBase);
			RoleScrollView.RefreshGridProxy(gridIndex);
			RefreshConfirmBtn();
		}
	}

	private void RefreshConfirmBtn()
	{
		if (Data == null || !Data.IsNeedChangeBtnState || Data.CanConfirm == null)
		{
			return;
		}
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<int> list = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				list.Add(value.GetDataId());
			}
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(Data.CanConfirm(list.ToArray()));
		}
	}

	protected virtual bool CanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			return true;
		}
		if (!(data is RoleDataBase roleDataBase))
		{
			return false;
		}
		int roleId = roleDataBase.GetRoleId();
		List<int> otherHalfAreaRoleList = MowingTowerModel.Instance.OtherHalfAreaRoleList;
		if (otherHalfAreaRoleList != null && otherHalfAreaRoleList.Contains(roleId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("EditBattleTeamCannotSwitchOtherArea");
			return false;
		}
		if (RoleSelectModel.Instance.RoleIndexMap.Count >= 3)
		{
			if (Data?.OnRoleSelectFull != null)
			{
				Data?.OnRoleSelectFull();
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			}
			return false;
		}
		QuickRoleSelectViewData? data2 = Data;
		if ((data2 == null || !data2.CanUseSpecialTrialRole) && RoleUtils.IsSpecialTrialRole(roleDataBase.GetDataId()))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_1024721374_Text");
			return false;
		}
		Func<int, int[], bool> func = Data?.CanSelectRole;
		if (func != null)
		{
			HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
			int[] array = new int[selectedRoleSet.Count];
			selectedRoleSet.CopyTo(array);
			if (!func(roleDataBase.GetDataId(), array))
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isShowText, EFilterSortType type)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				list2.Add(value);
			}
		}
		foreach (RoleDataBase item in list)
		{
			if (!list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		bool flag = list2.Count > 0;
		GetItem(11).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(flag);
		bool flag2 = Data != null && !string.IsNullOrEmpty(Data.YellowTipText);
		GetItem(16).SetUIActive(flag2 & flag);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive((Data.ShowDetailButton && !flag2) & flag);
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(flag);
		if (!flag || RoleScrollView == null || RoleList == null)
		{
			return;
		}
		RoleScrollView.RefreshByData(list2);
		foreach (RoleDataBase value2 in roleIndexMap.Values)
		{
			int num = RoleList.IndexOf(value2);
			int num2 = list2.IndexOf(value2);
			if (RoleScrollView.StartGridIndex >= 0 && num != num2 && num < RoleScrollView.GetDisplayGridEndIndex())
			{
				RoleSelectModel.Instance.SelectedRoleSet.Remove(value2.GetDataId());
				RoleScrollView.UnsafeGetGridProxy(num)?.OnDeselected(fireEvent: false);
			}
		}
		foreach (RoleDataBase value3 in roleIndexMap.Values)
		{
			int gridIndex = list2.IndexOf(value3);
			RoleSelectModel.Instance.SelectedRoleSet.Add(value3.GetDataId());
			RoleScrollView.UnsafeGetGridProxy(gridIndex)?.OnForceSelected();
		}
		RoleList = list2;
	}
}
