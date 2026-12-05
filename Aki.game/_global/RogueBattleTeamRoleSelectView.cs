using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class RogueBattleTeamRoleSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleTeamRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleTeamRoleSelectView rogueBattleTeamRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RogueBattleTeamEditData rogueBattleTeamEditData = (RogueBattleTeamEditData)rogueBattleTeamRoleSelectView.OpenParam;
					rogueBattleTeamRoleSelectView.FormationIndex = rogueBattleTeamEditData.FormationIndex;
					rogueBattleTeamRoleSelectView.OnConfirm = rogueBattleTeamEditData.OnTeamEditConfirm;
					List<UniTask> list = new List<UniTask>();
					rogueBattleTeamRoleSelectView.CaptionItem = new PopupCaptionItem();
					list.Add(rogueBattleTeamRoleSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamRoleSelectView.GetItem(0)).GetOwner()));
					rogueBattleTeamRoleSelectView.ButtonConfirm = new ButtonItem();
					list.Add(rogueBattleTeamRoleSelectView.ButtonConfirm.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamRoleSelectView.GetItem(10)).GetOwner()));
					rogueBattleTeamRoleSelectView.ButtonConfirm.SetFunction(rogueBattleTeamRoleSelectView.OnClickConfirm);
					rogueBattleTeamRoleSelectView.ButtonRoleDetail = new ButtonItem();
					list.Add(rogueBattleTeamRoleSelectView.ButtonRoleDetail.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamRoleSelectView.GetItem(9)).GetOwner()));
					rogueBattleTeamRoleSelectView.ButtonRoleDetail.SetFunction(rogueBattleTeamRoleSelectView.OnClickRoleDetail);
					UUILoopScrollViewComponent? loopScrollViewComponent = rogueBattleTeamRoleSelectView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)rogueBattleTeamRoleSelectView.GetItem(2)).GetOwner();
					rogueBattleTeamRoleSelectView.RoleScrollView = new LoopScrollView<RogueBattleTeamRoleGrid, IRogueBattleTeamRoleGridInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), rogueBattleTeamRoleSelectView.OnGridProxyCreate);
					rogueBattleTeamRoleSelectView.FetterIconLayout = new GenericLayout<RogueBattleRoleSelectFetterItem, RoleBondInfo>((UUILayoutBase)(object)rogueBattleTeamRoleSelectView.GetHorizontalLayout(5), rogueBattleTeamRoleSelectView.InitFetterIcon);
					rogueBattleTeamRoleSelectView.CommonDropDown = new CommonDropDown<RoleBondInfo, RoleBondInfo>(rogueBattleTeamRoleSelectView.GetItem(3), rogueBattleTeamRoleSelectView.CreateDropDownItem, rogueBattleTeamRoleSelectView.CreateTitleItem);
					list.Add(rogueBattleTeamRoleSelectView.CommonDropDown.Init());
					rogueBattleTeamRoleSelectView.FetterLayout = new GenericLayout<RogueBattleMapFetterInfoItem, IRogueBattleMapFetterInfo>((UUILayoutBase)(object)rogueBattleTeamRoleSelectView.GetVerticalLayout(7), rogueBattleTeamRoleSelectView.InitFetter);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				rogueBattleTeamRoleSelectView.CaptionItem.SetCloseCallBack(rogueBattleTeamRoleSelectView.OnBtnClose);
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

	private CommonDropDown<RoleBondInfo, RoleBondInfo>? CommonDropDown;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ButtonConfirm;

	private ButtonItem? ButtonRoleDetail;

	private LoopScrollView<RogueBattleTeamRoleGrid, IRogueBattleTeamRoleGridInfo>? RoleScrollView;

	private GenericLayout<RogueBattleRoleSelectFetterItem, RoleBondInfo>? FetterIconLayout;

	private GenericLayout<RogueBattleMapFetterInfoItem, IRogueBattleMapFetterInfo>? FetterLayout;

	private int FormationIndex = -1;

	private int CurrentSelectBondIndex = -1;

	private List<RoleBondInfo> CurrentBondInfoList = new List<RoleBondInfo>();

	private List<RoleDataBase> RoleList = new List<RoleDataBase>();

	private List<IRogueBattleTeamRoleGridInfo> RoleGridInfoList = new List<IRogueBattleTeamRoleGridInfo>();

	private RoleDataBase? CurSelectRole;

	private Func<List<int>, UniTask>? OnConfirm;

	private bool WaitClose;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIVerticalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RogueResFormation? formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(FormationIndex);
		RoleList = RogueBattleModel.Instance.GetRoleList();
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
		RepeatedField<int> roleId = formationDataByIndex.RoleId;
		RoleSelectModel.Instance.ClearData();
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		for (int num = 1; num <= 3 && num <= roleId.Count; num++)
		{
			int num2 = roleId[num - 1];
			foreach (RoleDataBase role in RoleList)
			{
				if (role.GetDataId() == num2)
				{
					roleIndexMap[num] = role;
					break;
				}
			}
		}
		InitDropDown();
		RogueBattleModel.Instance.SetRogueResNewRoleFlag(bNew: false);
	}

	private void OnBtnClose()
	{
		if (!WaitClose)
		{
			WaitClose = true;
			CloseMe();
		}
	}

	private void OnClickConfirm(int _)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (WaitClose)
		{
			return;
		}
		List<int> currentSelectRoleList = GetCurrentSelectRoleList();
		if (currentSelectRoleList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RogueBattle_TeamEmpty_QuickSelect");
			return;
		}
		WaitClose = true;
		if (OnConfirm != null)
		{
			UniTaskExtensions.Forget(OnConfirm(currentSelectRoleList));
			CloseMe();
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickRoleDetail(int _)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (WaitClose || CurSelectRole == null)
		{
			return;
		}
		bool flag = CurSelectRole.IsTrialRole();
		int num = CurSelectRole.GetDataId();
		if (!flag)
		{
			Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(num);
			if (rogueResBondRole.HasValue)
			{
				RogueResBondRole value = rogueResBondRole.Value;
				num = value.TrialRoleId;
			}
		}
		RoleController instance = RoleController.Instance;
		int num2 = 1;
		List<int> list = new List<int>(num2);
		CollectionsMarshal.SetCount(list, num2);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = num;
		instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list, EUiTabViewName.RoleSkillTabView);
	}

	private RogueBattleFilterDropDownItem CreateDropDownItem(UUIItem uiItem, RoleBondInfo data)
	{
		return new RogueBattleFilterDropDownItem(uiItem);
	}

	private RogueBattleFilterDropDownTitle CreateTitleItem(UUIItem uiItem)
	{
		return new RogueBattleFilterDropDownTitle(uiItem);
	}

	private void InitDropDown()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		CurrentBondInfoList.Clear();
		CurrentBondInfoList.AddRange(RogueBattleModel.Instance.GetAllOwnedRoleBondData());
		CurrentBondInfoList.Sort(RogueBattleDefine.SortRogueBattleRoleBondInfo);
		RoleBondInfo item = new RoleBondInfo
		{
			ConfigId = 0,
			CurStar = 0,
			TargetStar = 0,
			Level = 0
		};
		CurrentBondInfoList.Insert(0, item);
		CurrentSelectBondIndex = 0;
		CommonDropDown.SetOnSelectCall(OnDropDownSelectCall);
		CommonDropDown.SetShowType(ECommonDropDownShowType.Down);
		CommonDropDown.InitScroll(CurrentBondInfoList, GetDropDownTextId, CurrentSelectBondIndex);
		CommonDropDown.SetSelectedIndex(CurrentSelectBondIndex);
	}

	private void OnDropDownSelectCall(int index, object _)
	{
		CurrentSelectBondIndex = index;
		RefreshRoleList();
	}

	private RoleBondInfo GetDropDownTextId(object data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		return (RoleBondInfo)data;
	}

	private List<int> GetCurrentSelectRoleList()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<int> list = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				list.Add(value.GetDataId());
			}
		}
		return list;
	}

	private List<IRogueBattleTeamRoleGridInfo> GetRoleListInfo()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		List<IRogueBattleTeamRoleGridInfo> list = new List<IRogueBattleTeamRoleGridInfo>();
		List<int> recommendBondLinkRole = GetRecommendBondLinkRole();
		foreach (RoleDataBase role in RoleList)
		{
			int dataId = role.GetDataId();
			RoleBondInfo val = CurrentBondInfoList[CurrentSelectBondIndex];
			if (RoleSelectModel.Instance.GetRoleIndex(dataId) == 0 && val.ConfigId > 0)
			{
				Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(role.GetRoleId());
				bool flag = false;
				RogueResBondRole value = rogueResBondRole.Value;
				foreach (int item2 in value.BondIdsIter())
				{
					if (item2 == val.ConfigId)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(dataId);
			RogueBattleTeamRoleGridInfo item = new RogueBattleTeamRoleGridInfo
			{
				RoleData = role,
				RoleStarLv = roleInfoById.Level,
				FormationIndex = FormationIndex,
				IsLinkOn = recommendBondLinkRole.Contains(dataId)
			};
			list.Add(item);
		}
		int noPositionSort = 4;
		list.Sort((IRogueBattleTeamRoleGridInfo a, IRogueBattleTeamRoleGridInfo b) =>
		{
			int num = RoleSelectModel.Instance.GetRoleIndex(a.RoleData.GetDataId());
			if (num == 0)
			{
				num = noPositionSort;
			}
			int num2 = RoleSelectModel.Instance.GetRoleIndex(b.RoleData.GetDataId());
			if (num2 == 0)
			{
				num2 = noPositionSort;
			}
			return (num == num2) ? (b.RoleStarLv - a.RoleStarLv) : (num - num2);
		});
		return list;
	}

	private int GetIndexByRoleData(List<IRogueBattleTeamRoleGridInfo> infoList, RoleDataBase roleData)
	{
		for (int i = 0; i < infoList.Count; i++)
		{
			if (infoList[i].RoleData == roleData)
			{
				return i;
			}
		}
		return -1;
	}

	private void RefreshRoleList()
	{
		List<IRogueBattleTeamRoleGridInfo> newRoleListInfo = GetRoleListInfo();
		RoleScrollView.RefreshByData(newRoleListInfo, keepContentPosition: false, () =>
		{
			RoleDataBase roleData = newRoleListInfo[0].RoleData;
			Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
			foreach (RoleDataBase value in roleIndexMap.Values)
			{
				int indexByRoleData = GetIndexByRoleData(RoleGridInfoList, value);
				int indexByRoleData2 = GetIndexByRoleData(newRoleListInfo, value);
				if (RoleScrollView.StartGridIndex >= 0 && indexByRoleData != indexByRoleData2)
				{
					RoleSelectModel.Instance.SelectedRoleSet.Remove(value.GetDataId());
					if (RoleScrollView.IsGridDisplaying(indexByRoleData))
					{
						RoleScrollView.UnsafeGetGridProxy(indexByRoleData)?.OnForceSelected(bSelected: false);
					}
				}
			}
			foreach (RoleDataBase value2 in roleIndexMap.Values)
			{
				int indexByRoleData3 = GetIndexByRoleData(newRoleListInfo, value2);
				RoleSelectModel.Instance.SelectedRoleSet.Add(value2.GetDataId());
				if (RoleScrollView.IsGridDisplaying(indexByRoleData3))
				{
					RoleScrollView.UnsafeGetGridProxy(indexByRoleData3)?.OnForceSelected(bSelected: true);
				}
			}
			RoleGridInfoList = newRoleListInfo;
			if (CurSelectRole == null || GetIndexByRoleData(newRoleListInfo, CurSelectRole) < 0)
			{
				OnRoleSelect(roleData);
			}
		}, playGridAnim: true);
	}

	private RogueBattleTeamRoleGrid OnGridProxyCreate()
	{
		RogueBattleTeamRoleGrid rogueBattleTeamRoleGrid = new RogueBattleTeamRoleGrid();
		rogueBattleTeamRoleGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		rogueBattleTeamRoleGrid.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return rogueBattleTeamRoleGrid;
	}

	private void ToggleFunction(MediumItemGridExtendCallback param)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		IRogueBattleTeamRoleGridInfo rogueBattleTeamRoleGridInfo = (IRogueBattleTeamRoleGridInfo)param.Data;
		RoleDataBase roleData = rogueBattleTeamRoleGridInfo.RoleData;
		if ((int)param.State == 0)
		{
			int? num = null;
			foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
			{
				if (item.Value == roleData)
				{
					num = item.Key;
					break;
				}
			}
			if (num.HasValue)
			{
				roleIndexMap.Remove(num.Value);
				selectedRoleSet.Remove(roleData.GetDataId());
			}
		}
		else if ((int)param.State == 1)
		{
			for (int i = 1; i <= 3; i++)
			{
				if (!roleIndexMap.ContainsKey(i))
				{
					roleIndexMap[i] = roleData;
					selectedRoleSet.Add(roleData.GetDataId());
					break;
				}
			}
		}
		int gridIndex = RoleGridInfoList.IndexOf(rogueBattleTeamRoleGridInfo);
		RoleScrollView.RefreshGridProxy(gridIndex);
		OnRoleSelect(roleData);
	}

	private bool CanExecuteChangeFunction(object? data, bool isForceSelected, EToggleState state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (WaitClose)
		{
			return false;
		}
		if ((int)state != 0)
		{
			return true;
		}
		if (RoleSelectModel.Instance.RoleIndexMap.Count >= 3)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			return false;
		}
		return true;
	}

	public void OnRoleSelect(RoleDataBase roleData)
	{
		CurSelectRole = roleData;
		GetText(4).SetText(roleData.GetName(), true);
		RefreshFetterIconList(roleData);
	}

	private RogueBattleRoleSelectFetterItem InitFetterIcon()
	{
		return new RogueBattleRoleSelectFetterItem
		{
			OnToggleClick = OnFetterIconToggleSelect
		};
	}

	private void OnFetterIconToggleSelect(RoleBondInfo bondInfo)
	{
		FetterIconLayout.DeselectCurrentGridProxy();
		FetterIconLayout.SelectGridProxyByKey(bondInfo.ConfigId, fireEvent: true);
		RefreshFetterDescList(bondInfo.ConfigId);
	}

	private void RefreshFetterIconList(RoleDataBase roleData)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo val = CurrentBondInfoList[CurrentSelectBondIndex];
		int selectBondId = val.ConfigId;
		bool hasBondId = false;
		FetterIconLayout.DeselectCurrentGridProxy();
		RoleInfo roleConfig = roleData.GetRoleConfig();
		Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(roleConfig.Id);
		List<RoleBondInfo> list = new List<RoleBondInfo>();
		RogueResBondRole value = rogueResBondRole.Value;
		foreach (int item in value.BondIdsIter())
		{
			RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(item);
			if (selectBondId == item)
			{
				hasBondId = true;
			}
			list.Add(roleBondDataById);
		}
		list.Sort(RogueBattleDefine.SortRogueBattleRoleBondInfo);
		FetterIconLayout.RefreshByData(list, () =>
		{
			if (hasBondId)
			{
				FetterIconLayout.SelectGridProxyByKey(selectBondId, fireEvent: true);
			}
			else
			{
				FetterIconLayout.SelectGridProxy(0, fireEvent: true);
			}
		});
	}

	private RogueBattleMapFetterInfoItem InitFetter()
	{
		return new RogueBattleMapFetterInfoItem();
	}

	private void RefreshFetterDescList(int bondId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(bondId);
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(bondId);
		List<IRogueBattleMapFetterInfo> list = new List<IRogueBattleMapFetterInfo>();
		RogueResBond value = rogueResBond.Value;
		List<DicIntInt> list2 = new List<DicIntInt>(value.StarMapIter());
		list2.Sort((DicIntInt a, DicIntInt b) => a.Key - b.Key);
		if (list2.Count > 0)
		{
			foreach (DicIntInt item2 in list2)
			{
				DicIntInt current = item2;
				int key = current.Key;
				RogueBattleMapFetterInfo item = new RogueBattleMapFetterInfo
				{
					ConfigId = bondId,
					Level = key,
					IsReached = (key <= roleBondDataById.Level)
				};
				list.Add(item);
			}
			FetterLayout.SetActive(bActive: true);
			FetterLayout.RefreshByData(list);
		}
		else
		{
			FetterLayout.SetActive(bActive: false);
		}
	}

	private List<int> GetRecommendBondLinkRole()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				list2.Add(value);
			}
		}
		if (RogueBattleModel.Instance.GetLinkIdByRoleList(list2) > 0)
		{
			return list;
		}
		int num = 0;
		List<RoleBondInfo> allOwnedRoleBondData = RogueBattleModel.Instance.GetAllOwnedRoleBondData();
		allOwnedRoleBondData.Sort(RogueBattleDefine.SortRogueBattleRoleBondInfo);
		foreach (RoleBondInfo item2 in allOwnedRoleBondData)
		{
			if (RogueBattleModel.Instance.IsBondLinkCanActivate(item2.ConfigId))
			{
				num = item2.ConfigId;
				break;
			}
		}
		if (num == 0)
		{
			return list;
		}
		int num2 = 0;
		for (int j = 0; j < CurrentBondInfoList.Count; j++)
		{
			if (num == CurrentBondInfoList[j].ConfigId)
			{
				num2 = j;
				break;
			}
		}
		if (CurrentSelectBondIndex != 0 && CurrentSelectBondIndex != num2)
		{
			return list;
		}
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(num);
		List<_003CRogueBattleTeamRoleSelectView_003EF80CE81D4B03EE93209CC78036A5B3988832147CE112EDE2DFB122AA61A0AD205__RecommendRoleIdInfo> list3 = new List<_003CRogueBattleTeamRoleSelectView_003EF80CE81D4B03EE93209CC78036A5B3988832147CE112EDE2DFB122AA61A0AD205__RecommendRoleIdInfo>();
		foreach (RoleDataBase role in RoleList)
		{
			int dataId = role.GetDataId();
			Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(role.GetRoleId());
			bool flag = false;
			if (rogueResBondRole.HasValue)
			{
				RogueResBondRole value2 = rogueResBondRole.Value;
				foreach (int item3 in value2.BondIdsIter())
				{
					if (item3 == num)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(dataId);
				_003CRogueBattleTeamRoleSelectView_003EF80CE81D4B03EE93209CC78036A5B3988832147CE112EDE2DFB122AA61A0AD205__RecommendRoleIdInfo item = new _003CRogueBattleTeamRoleSelectView_003EF80CE81D4B03EE93209CC78036A5B3988832147CE112EDE2DFB122AA61A0AD205__RecommendRoleIdInfo
				{
					RoleId = dataId,
					RoleStarLv = roleInfoById.Level
				};
				list3.Add(item);
			}
		}
		list3.Sort((_003CRogueBattleTeamRoleSelectView_003EF80CE81D4B03EE93209CC78036A5B3988832147CE112EDE2DFB122AA61A0AD205__RecommendRoleIdInfo a, _003CRogueBattleTeamRoleSelectView_003EF80CE81D4B03EE93209CC78036A5B3988832147CE112EDE2DFB122AA61A0AD205__RecommendRoleIdInfo b) => b.RoleStarLv - a.RoleStarLv);
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			RogueResBond value3 = rogueResBond.Value;
			if (num4 >= value3.ActLinkNum || num3 > list3.Count)
			{
				break;
			}
			list.Add(list3[num3].RoleId);
			num3++;
		}
		return list;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 0 && int.TryParse(configParams[0], out var result) && result != 0)
		{
			UUIItem scrollItemByRoleId = GetScrollItemByRoleId(result);
			if (scrollItemByRoleId != null)
			{
				return new UUIItem[2] { scrollItemByRoleId, scrollItemByRoleId };
			}
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)96, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}

	private UUIItem? GetScrollItemByRoleId(int roleId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		int index = RoleGridInfoList.FindIndex((IRogueBattleTeamRoleGridInfo info) => info.RoleData.GetRoleId() == roleId);
		if (index < 0)
		{
			return null;
		}
		UUIItem? result = RoleScrollView?.GetGrid(index);
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			RoleScrollView.ScrollToGridIndex(index, playGridAnim: false);
		}), (Stat)null, (string)null);
		return result;
	}
}
