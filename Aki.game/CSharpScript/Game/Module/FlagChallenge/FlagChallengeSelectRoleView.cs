using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeSelectRoleView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeSelectRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeSelectRoleView flagChallengeSelectRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					flagChallengeSelectRoleView.InitViewData();
					flagChallengeSelectRoleView.StrongholdPanel = new FlagChallengeStrongholdPanel(flagChallengeSelectRoleView.ActivityId, flagChallengeSelectRoleView.StrongholdId);
					UniTask val = flagChallengeSelectRoleView.StrongholdPanel.CreateThenShowByActorAsync(((UActorComponent)flagChallengeSelectRoleView.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private int ActivityId;

	private int LevelId;

	private int StrongholdId;

	private PopupCaptionItem PopupCaption;

	private GenericScrollViewNew<FlagChallengeRoleCategoryItem, FlagChallengeRoleCategoryItemData> RoleCategoryScroll;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private FlagChallengeStrongholdPanel StrongholdPanel;

	private List<RoleDataBase> RoleDataList = new List<RoleDataBase>();

	private GenericLayout<FlagChallengeFormationRoleItem, IFlagChallengeFormationRoleItemData> RoleLayout;

	public new FlagChallengeSelectRoleViewParams? OpenParam => base.OpenParam as FlagChallengeSelectRoleViewParams;

	public FlagChallengeSelectRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIArtText)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnConfirmBtnClick)),
			(6, new Action(OnDetailBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		PopupCaption = new PopupCaptionItem(GetItem(0));
		PopupCaption.SetCloseCallBack(OnCloseClick);
		FlagChallengeConfig.Instance.GetFormationHelpId();
		PopupCaption.SetHelpBtnActive(state: true);
		PopupCaption.SetHelpCallBack(OnHelpClick);
		RoleLayout = new GenericLayout<FlagChallengeFormationRoleItem, IFlagChallengeFormationRoleItemData>((UUILayoutBase)(object)GetHorizontalLayout(12), CreateFormationRoleItem);
		RefreshFormationRoles();
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		RoleCategoryScroll = new GenericScrollViewNew<FlagChallengeRoleCategoryItem, FlagChallengeRoleCategoryItemData>(scrollViewWithScrollbar, CreateRoleCategoryItem, gridActor);
		RefreshScrollView(RoleDataList);
		UUIItem item = GetItem(4);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(item, UpdateRoleList);
		FilterSortEntrance.UpdateData(EFilterSortGroupId.EditFormation, RoleDataList);
		int fixedLevel = FlagChallengeModel.Instance.GetFixedLevel(ActivityId);
		GetArtText(11).SetText(fixedLevel.ToString());
		Nullable levelConfig = FlagChallengeConfig.Instance.GetLevelConfig(LevelId);
		UUIText? text = GetText(7);
		FlagChallengeLevel value = levelConfig.Value;
		text.ShowTextNew(value.Name);
		Nullable strongholdConfig = FlagChallengeConfig.Instance.GetStrongholdConfig(StrongholdId);
		UUIText? text2 = GetText(8);
		FlagStronghold value2 = strongholdConfig.Value;
		text2.ShowTextNew(value2.Name);
		UUIText? text3 = GetText(10);
		value2 = strongholdConfig.Value;
		text3.ShowTextNew(value2.MonsterDesc);
		FlagChallengeStrongholdData strongholdData = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).GetStrongholdData(StrongholdId);
		int totalLevel = FlagChallengeModel.Instance.GetTotalLevel(ActivityId);
		UUIItem? item2 = GetItem(14);
		int uIActive;
		if (!strongholdData.IsPass)
		{
			value2 = strongholdConfig.Value;
			uIActive = ((totalLevel < value2.RecommendLevel) ? 1 : 0);
		}
		else
		{
			uIActive = 0;
		}
		item2.SetUIActive((byte)uIActive != 0);
	}

	protected override void OnBeforeDestroy()
	{
		List<int> formationRoleIdList = GetFormationRoleIdList();
		FlagChallengeModel.Instance.SaveFormationInfo(ActivityId, new HashSet<int>(formationRoleIdList));
		RoleSelectModel.Instance.ClearData();
	}

	private void InitViewData()
	{
		FlagChallengeSelectRoleViewParams openParam = OpenParam;
		ActivityId = openParam.ActivityId;
		LevelId = openParam.LevelId;
		StrongholdId = openParam.StrongholdId;
		RoleDataList = RoleModel.Instance.GetRoleDataList();
		RoleDataList.Sort((RoleDataBase a, RoleDataBase b) =>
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
		List<RoleDataBase> trialRoleDataList = GetTrialRoleDataList();
		HashSet<int> formationInfo = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).GetFormationInfo();
		List<int> list = new List<int>();
		foreach (int item in formationInfo)
		{
			RoleDataBase roleDataBase = null;
			foreach (RoleDataBase roleData in RoleDataList)
			{
				if (roleData.GetRoleId() == item)
				{
					roleDataBase = roleData;
					break;
				}
			}
			RoleDataBase roleDataBase2 = null;
			foreach (RoleDataBase item2 in trialRoleDataList)
			{
				if (item2.GetRoleId() == item)
				{
					roleDataBase2 = item2;
					break;
				}
			}
			if (roleDataBase2 == null)
			{
				if (roleDataBase == null)
				{
					list.Add(item);
				}
			}
			else if (!RoleModel.Instance.IsRoleOwned(item))
			{
				list.Add(item);
			}
		}
		foreach (int item3 in list)
		{
			formationInfo.Remove(item3);
		}
		RoleSelectModel.Instance.ClearData();
		int num = 1;
		foreach (int item4 in formationInfo)
		{
			RoleSelectModel.Instance.SelectedRoleSet.Add(item4);
			RoleSelectModel.Instance.RoleIndexMap.Add(num, RoleModel.Instance.GetRoleDataById(item4));
			num++;
		}
	}

	private void RefreshScrollView(List<RoleDataBase> ownRoleList)
	{
		List<FlagChallengeRoleCategoryItemData> list = new List<FlagChallengeRoleCategoryItemData>();
		List<RoleDataBase> trialRoleList = GetTrialRoleDataList();
		if (trialRoleList.Count > 0)
		{
			FlagChallengeRoleCategoryItemData flagChallengeRoleCategoryItemData = new FlagChallengeRoleCategoryItemData();
			flagChallengeRoleCategoryItemData.CategoryType = EFlagChallengeRoleCategoryType.TrialRole;
			flagChallengeRoleCategoryItemData.TitleKey = "Morale_32_Role_TempRole_Title";
			flagChallengeRoleCategoryItemData.RoleList = trialRoleList;
			flagChallengeRoleCategoryItemData.CanSelectRole = CanSelectRole;
			flagChallengeRoleCategoryItemData.OnSelectRole = OnSelectRole;
			list.Add(flagChallengeRoleCategoryItemData);
		}
		FlagChallengeRoleCategoryItemData flagChallengeRoleCategoryItemData2 = new FlagChallengeRoleCategoryItemData();
		flagChallengeRoleCategoryItemData2.CategoryType = EFlagChallengeRoleCategoryType.Role;
		flagChallengeRoleCategoryItemData2.TitleKey = "Morale_32_Role_MyRole_Title";
		flagChallengeRoleCategoryItemData2.RoleList = ownRoleList;
		flagChallengeRoleCategoryItemData2.CanSelectRole = CanSelectRole;
		flagChallengeRoleCategoryItemData2.OnSelectRole = OnSelectRole;
		list.Add(flagChallengeRoleCategoryItemData2);
		RoleCategoryScroll.RefreshByData(list, () =>
		{
			EFlagChallengeRoleCategoryType eFlagChallengeRoleCategoryType = ((trialRoleList.Count > 0) ? EFlagChallengeRoleCategoryType.TrialRole : EFlagChallengeRoleCategoryType.Role);
			UUIItem itemByKey = RoleCategoryScroll.GetItemByKey((int)eFlagChallengeRoleCategoryType);
			if (itemByKey != null)
			{
				RoleCategoryScroll.ScrollTo(itemByKey);
			}
		});
	}

	private List<RoleDataBase> GetTrialRoleDataList()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDataBase> list = new List<RoleDataBase>();
		List<int> trialRoleIdList = GetTrialRoleIdList();
		if (trialRoleIdList != null)
		{
			foreach (int item in trialRoleIdList)
			{
				Nullable val = RoleConfig.Instance?.GetTrialRoleConfigByGroupId(item);
				RoleModel instance = RoleModel.Instance;
				object obj;
				if (instance == null)
				{
					obj = null;
				}
				else
				{
					TrialRoleInfo value = val.Value;
					obj = instance.GetRoleDataById(value.Id);
				}
				RoleDataBase roleDataBase = (RoleDataBase)obj;
				if (roleDataBase != null)
				{
					list.Add(roleDataBase);
				}
			}
		}
		return list;
	}

	private List<int> GetTrialRoleIdList()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeLevel value = FlagChallengeConfig.Instance.GetLevelConfig(LevelId).Value;
		int instId = value.InstId;
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(instId);
		if (!val.HasValue)
		{
			return new List<int>();
		}
		FormationConfig instance = FormationConfig.Instance;
		Nullable val2;
		if (instance == null)
		{
			val2 = null;
		}
		else
		{
			InstanceDungeon value2 = val.Value;
			val2 = instance.GetFightFormationConfig(value2.FightFormationId);
		}
		Nullable val3 = val2;
		if (!val3.HasValue)
		{
			return new List<int>();
		}
		FightFormation value3 = val3.Value;
		return new List<int>(value3.TrialRoleIter());
	}

	private void RefreshFormationRoles()
	{
		RoleSelectModel instance = RoleSelectModel.Instance;
		List<IFlagChallengeFormationRoleItemData> list = new List<IFlagChallengeFormationRoleItemData>();
		for (int i = 1; i <= 3; i++)
		{
			instance.RoleIndexMap.TryGetValue(i, out RoleDataBase value);
			FlagChallengeFormationRoleItemData item = new FlagChallengeFormationRoleItemData
			{
				Index = i,
				RoleData = value
			};
			list.Add(item);
		}
		RoleLayout.RefreshByData(list);
	}

	private List<int> GetFormationRoleIdList()
	{
		List<int> list = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			if (RoleSelectModel.Instance.RoleIndexMap.TryGetValue(i, out RoleDataBase value) && value != null)
			{
				list.Add(value.GetRoleId());
			}
		}
		return list;
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isShowText, EFilterSortType _)
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value) && !value.IsTrialRole())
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
		RefreshScrollView(list2);
	}

	private FlagChallengeRoleCategoryItem CreateRoleCategoryItem()
	{
		return new FlagChallengeRoleCategoryItem();
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnHelpClick()
	{
		int formationHelpId = FlagChallengeConfig.Instance.GetFormationHelpId();
		HelpController.Instance.OpenHelpById(formationHelpId);
	}

	private void OnConfirmBtnClick()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		List<int> ids = GetFormationRoleIdList();
		if (ids.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("AtLeastOnePlayer");
			return;
		}
		Nullable levelConfig = FlagChallengeConfig.Instance.GetLevelConfig(LevelId);
		if (ids.Count < 3)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FlagChallengeFormationNotFullConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				FlagChallengeController instance2 = FlagChallengeController.Instance;
				FlagChallengeLevel value2 = levelConfig.Value;
				instance2.RequestChallenge(value2.InstId, StrongholdId, ids);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			FlagChallengeController instance = FlagChallengeController.Instance;
			FlagChallengeLevel value = levelConfig.Value;
			instance.RequestChallenge(value.InstId, StrongholdId, ids);
		}
	}

	private void OnDetailBtnClick()
	{
		List<int> trialRoleIdList = GetTrialRoleIdList();
		List<int> roleIdList = RoleModel.Instance.GetRoleIdList();
		List<int> list = new List<int>(trialRoleIdList);
		list.AddRange(roleIdList);
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			if (!selectedRoleSet.Contains(item))
			{
				list2.Add(item);
			}
		}
		List<int> list3 = new List<int>(GetFormationRoleIdList());
		list3.AddRange(list2);
		RoleController.Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			RoleIdList = list3,
			TeamPositionType = ETeamPositionType.RoleSelect
		});
	}

	private bool CanSelectRole(int roleId, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			return true;
		}
		if (RoleSelectModel.Instance.SelectedRoleSet.Count >= 3)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			return false;
		}
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		int[] array = new int[selectedRoleSet.Count];
		selectedRoleSet.CopyTo(array);
		if (RoleUtils.HasSameRole(roleId, array))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamSameRole");
			return false;
		}
		return true;
	}

	private void OnSelectRole(int roleId, EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		RoleSelectModel instance = RoleSelectModel.Instance;
		if ((int)state == 1)
		{
			instance.SelectedRoleSet.Add(roleId);
			for (int i = 1; i <= 3; i++)
			{
				if (!instance.RoleIndexMap.ContainsKey(i))
				{
					RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
					instance.RoleIndexMap.Add(i, roleDataById);
					break;
				}
			}
		}
		else
		{
			instance.SelectedRoleSet.Remove(roleId);
			foreach (KeyValuePair<int, RoleDataBase> item in instance.RoleIndexMap)
			{
				if (item.Value.GetDataId() == roleId)
				{
					instance.RoleIndexMap.Remove(item.Key);
					break;
				}
			}
		}
		RefreshFormationRoles();
	}

	private FlagChallengeFormationRoleItem CreateFormationRoleItem()
	{
		FlagChallengeFormationRoleItem flagChallengeFormationRoleItem = new FlagChallengeFormationRoleItem();
		flagChallengeFormationRoleItem.SetClickCallback(OnClickFormationRoleItem);
		return flagChallengeFormationRoleItem;
	}

	private void OnClickFormationRoleItem(int roleId)
	{
		if (RoleSelectModel.Instance.SelectedRoleSet.Contains(roleId))
		{
			OnSelectRole(roleId, (EToggleState)0);
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeRoleSelectCategoryUpdate, roleId);
		}
	}
}
