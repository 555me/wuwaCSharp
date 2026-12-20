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

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamSmasherFormationView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		Caption,
		DynamicGroupLayout,
		DynamicGroupItem,
		FilterSortItem,
		BossNameText,
		BossLevelText,
		BuffDescText,
		RoleListLayout,
		RoleListGroupItem,
		BtnRoleDetail,
		BtnStartChallenge
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleGroupLayout_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamSmasherFormationView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherFormationView adamSmasherFormationView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					RoleSelectModel.Instance.ClearData();
					adamSmasherFormationView.RecommendedRoleIdSet = new HashSet<int>(AdamSmasherController.Instance.GetUpRoleIds(adamSmasherFormationView.StageId));
					adamSmasherFormationView.CachedOwnRoleList = new List<RoleDataBase>(RoleModel.Instance.GetRoleList());
					adamSmasherFormationView.CachedTrialRoleList.Clear();
					int[] trialRoleIds = AdamSmasherController.Instance.GetTrialRoleIds(adamSmasherFormationView.StageId);
					foreach (int id in trialRoleIds)
					{
						Nullable val = TrialRoleConfig.Instance?.GetTrialRoleConfig(id);
						if (val.HasValue)
						{
							TrialRoleInfo value = val.Value;
							object obj;
							if (!RoleUtils.IsSpecialTrialRole(value.Id))
							{
								value = val.Value;
								obj = new RoleRobotData(value.Id);
							}
							else
							{
								value = val.Value;
								obj = new RoleSpecialRobotData(value.Id);
							}
							RoleDataBase item = (RoleDataBase)obj;
							adamSmasherFormationView.CachedTrialRoleList.Add(item);
						}
					}
					adamSmasherFormationView.AllRoleList = new List<RoleDataBase>(adamSmasherFormationView.CachedTrialRoleList);
					adamSmasherFormationView.AllRoleList.AddRange(adamSmasherFormationView.CachedOwnRoleList);
					adamSmasherFormationView.DynamicRoleGroupLayout = new DynamicScrollView<AdamFormationRoleContainer, AdamFormationRoleSizeItem, AdamFormationRoleGroupInfo>(adamSmasherFormationView.GetUIDynScrollViewComponent(1), adamSmasherFormationView.GetItem(2), new AdamFormationRoleSizeItem(), adamSmasherFormationView.OnCreateRoleGroup);
					UniTask val2 = adamSmasherFormationView.DynamicRoleGroupLayout.Init();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleGroupLayout_003Ed__21>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				adamSmasherFormationView.GetUIDynScrollViewComponent(1).IsNavigateScrollFixedValue = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamSmasherFormationView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherFormationView adamSmasherFormationView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					adamSmasherFormationView.StageId = (adamSmasherFormationView.OpenParam as int?).GetValueOrDefault();
					RoleSelectModel.Instance.ClearData();
					List<UniTask> list = new List<UniTask>();
					adamSmasherFormationView.CaptionItem = new PopupCaptionItem();
					adamSmasherFormationView.CaptionItem.SetCloseCallBack(adamSmasherFormationView.OnClickClose);
					adamSmasherFormationView.CaptionItem.SetHelpCallBack(adamSmasherFormationView.OnClickHelp);
					list.Add(adamSmasherFormationView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)adamSmasherFormationView.GetItem(0)).GetOwner()));
					adamSmasherFormationView.RoleDetailButtonItem = new ButtonItem();
					list.Add(adamSmasherFormationView.RoleDetailButtonItem.CreateThenShowByActorAsync(((UActorComponent)adamSmasherFormationView.GetItem(9)).GetOwner()));
					adamSmasherFormationView.RoleDetailButtonItem.SetFunction(adamSmasherFormationView.OnClickRoleDetail);
					adamSmasherFormationView.StartChallengeButtonItem = new ButtonItem();
					list.Add(adamSmasherFormationView.StartChallengeButtonItem.CreateThenShowByActorAsync(((UActorComponent)adamSmasherFormationView.GetItem(10)).GetOwner()));
					adamSmasherFormationView.StartChallengeButtonItem.SetFunction(adamSmasherFormationView.OnClickStartChallenge);
					adamSmasherFormationView.FilterSortEntranceItem = new FilterSortEntrance<RoleDataBase>(adamSmasherFormationView.GetItem(3), adamSmasherFormationView.OnFilterSortUpdate);
					list.Add(adamSmasherFormationView.InitRoleGroupLayout());
					adamSmasherFormationView.TeamSlotLayout = new GenericLayout<WeeklyRogueRolePosItem, IWeeklyRogueRolePosInfo>((UUILayoutBase)(object)adamSmasherFormationView.GetHorizontalLayout(7), adamSmasherFormationView.CreateTeamSlotItem);
					adamSmasherFormationView.RefreshTeamSelect();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				adamSmasherFormationView.CaptionItem.SetHelpBtnActive(state: true);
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

	public const int FORMATION_MAX_NUM = 3;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? RoleDetailButtonItem;

	private ButtonItem? StartChallengeButtonItem;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntranceItem;

	protected DynamicScrollView<AdamFormationRoleContainer, AdamFormationRoleSizeItem, AdamFormationRoleGroupInfo>? DynamicRoleGroupLayout;

	private GenericLayout<WeeklyRogueRolePosItem, IWeeklyRogueRolePosInfo>? TeamSlotLayout;

	private List<RoleDataBase> AllRoleList = new List<RoleDataBase>();

	private readonly List<RoleDataBase> CachedTrialRoleList = new List<RoleDataBase>();

	private List<RoleDataBase> CachedOwnRoleList = new List<RoleDataBase>();

	private HashSet<int> RecommendedRoleIdSet = new HashSet<int>();

	private int StageId;

	private RoleDataBase? CurSelectRole;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIDynScrollViewComponent)),
			(2, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		FilterSortEntranceItem.UpdateData(EFilterSortGroupId.EditBattleTeam, AllRoleList);
		OnFilterSortUpdate(AllRoleList, isOutSideChange: false, EFilterSortType.Sort);
		DynamicRoleGroupLayout.LateScrollTo(0);
		RefreshTargetInfo();
		RefreshButtonState();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnBeforeDestroy()
	{
		RoleSelectModel.Instance.ClearData();
		FilterSortEntranceItem?.Destroy();
		FilterSortEntranceItem = null;
	}

	[AsyncStateMachine(typeof(_003CInitRoleGroupLayout_003Ed__21))]
	private UniTask InitRoleGroupLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleGroupLayout_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleGroupLayout_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private AdamFormationRoleGroupInfo[] GenerateAllRoleGroupInfo(List<RoleDataBase>? roleList = null)
	{
		if (roleList == null)
		{
			roleList = AllRoleList;
		}
		List<AdamFormationRoleGroupInfo> list = new List<AdamFormationRoleGroupInfo>();
		List<RoleDataBase> classifiedRoleList = GetClassifiedRoleList(roleList, needTrial: true);
		AdamFormationRoleGroupTitleInfo titleInfo = new AdamFormationRoleGroupTitleInfo
		{
			TitleTextId = "AdamChallenge_TrialRole",
			IsEmpty = (classifiedRoleList.Count == 0)
		};
		list.Add(new AdamFormationRoleGroupInfo
		{
			IsTitleType = true,
			TitleInfo = titleInfo
		});
		if (classifiedRoleList.Count > 0)
		{
			list.Add(new AdamFormationRoleGroupInfo
			{
				IsTitleType = false,
				DataList = classifiedRoleList.ToArray()
			});
		}
		List<RoleDataBase> classifiedRoleList2 = GetClassifiedRoleList(roleList, needTrial: false);
		AdamFormationRoleGroupTitleInfo titleInfo2 = new AdamFormationRoleGroupTitleInfo
		{
			TitleTextId = "AdamChallenge_OwnRole",
			IsEmpty = (classifiedRoleList2.Count == 0)
		};
		list.Add(new AdamFormationRoleGroupInfo
		{
			IsTitleType = true,
			TitleInfo = titleInfo2
		});
		if (classifiedRoleList2.Count > 0)
		{
			list.Add(new AdamFormationRoleGroupInfo
			{
				IsTitleType = false,
				DataList = classifiedRoleList2.ToArray()
			});
		}
		return list.ToArray();
	}

	private List<RoleDataBase> GetClassifiedRoleList(List<RoleDataBase> wholeRoleList, bool needTrial)
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (RoleDataBase wholeRole in wholeRoleList)
		{
			if (wholeRole.IsTrialRole() == needTrial)
			{
				list.Add(wholeRole);
			}
		}
		Dictionary<RoleDataBase, int> originalOrder = new Dictionary<RoleDataBase, int>();
		for (int i = 0; i < list.Count; i++)
		{
			originalOrder[list[i]] = i;
		}
		list.Sort((RoleDataBase a, RoleDataBase b) =>
		{
			int level = a.GetLevelData().GetLevel();
			int level2 = b.GetLevelData().GetLevel();
			if (level == level2)
			{
				int num = (RecommendedRoleIdSet.Contains(a.GetDataId()) ? 1 : 0);
				int num2 = (RecommendedRoleIdSet.Contains(b.GetDataId()) ? 1 : 0);
				if (num != num2)
				{
					return num2 - num;
				}
			}
			int num3 = (originalOrder.TryGetValue(a, out var value) ? value : 0);
			int num4 = (originalOrder.TryGetValue(b, out var value2) ? value2 : 0);
			return num3 - num4;
		});
		return list;
	}

	private void OnFilterSortUpdate(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType operationType)
	{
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
		DynamicRoleGroupLayout.RefreshByData(GenerateAllRoleGroupInfo(list2));
	}

	private AdamFormationRoleContainer OnCreateRoleGroup(AdamFormationRoleGroupInfo data, UUIItem uiItem, int index)
	{
		return new AdamFormationRoleContainer
		{
			RefreshRole = RefreshRoleSelect,
			RecommendedRoleIdSet = RecommendedRoleIdSet
		};
	}

	private void RefreshRoleSelect(RoleDataBase roleData)
	{
		CurSelectRole = roleData;
		RefreshTeamSelect();
		RefreshButtonState();
	}

	private WeeklyRogueRolePosItem CreateTeamSlotItem()
	{
		return new WeeklyRogueRolePosItem
		{
			OnBtnClickFunc = OnBtnRolePosClick
		};
	}

	private void OnBtnRolePosClick(RoleDataBase? data)
	{
		if (data == null)
		{
			return;
		}
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		foreach (KeyValuePair<int, RoleDataBase> item in roleIndexMap)
		{
			if (item.Value == data)
			{
				roleIndexMap.Remove(item.Key);
				selectedRoleSet.Remove(data.GetDataId());
				break;
			}
		}
		AdamFormationRoleContainer[] scrollItemItems = DynamicRoleGroupLayout.GetScrollItemItems();
		for (int i = 0; i < scrollItemItems.Length; i++)
		{
			scrollItemItems[i].Refresh();
		}
		RefreshTeamSelect();
		RefreshButtonState();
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

	private void RefreshTeamSelect()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<IWeeklyRogueRolePosInfo> list = new List<IWeeklyRogueRolePosInfo>();
		for (int i = 1; i <= 3; i++)
		{
			WeeklyRogueRolePosInfo weeklyRogueRolePosInfo = new WeeklyRogueRolePosInfo();
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				weeklyRogueRolePosInfo.Data = value;
				weeklyRogueRolePosInfo.IsRecommend = false;
			}
			list.Add(weeklyRogueRolePosInfo);
		}
		TeamSlotLayout.RefreshByData(list);
	}

	private void RefreshButtonState()
	{
		bool enableClick = RoleSelectModel.Instance.RoleIndexMap.Count > 0;
		StartChallengeButtonItem?.SetEnableClick(enableClick);
	}

	private void OnClickStartChallenge(int a)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		List<int> currentSelectRoleList = GetCurrentSelectRoleList();
		if (currentSelectRoleList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoRole");
			return;
		}
		Log.Instance.Info((ELogModule)202, (ELogAuthor)100, "[AdamSmasherFormation] 提交编队开始挑战", default(ReadOnlySpan<(string, object)>));
		UiLayer.Instance.SetShowMaskLayer("AdamSmasherFormationView.StartChallenge", show: true);
		UniTaskExtensions.ContinueWith<bool>(AdamSmasherController.Instance.RequestStartChallenge(StageId, currentSelectRoleList), (Action<bool>)((bool Result) =>
		{
			UiLayer.Instance.SetShowMaskLayer("AdamSmasherFormationView.StartChallenge", show: false);
		}));
	}

	private void OnClickRoleDetail(int a)
	{
		if (CurSelectRole == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CharacterDetailsTip");
			return;
		}
		int dataId = CurSelectRole.GetDataId();
		List<int> currentSelectRoleList = GetCurrentSelectRoleList();
		List<int> list = new List<int>();
		foreach (RoleDataBase cachedOwnRole in CachedOwnRoleList)
		{
			list.Add(cachedOwnRole.GetDataId());
		}
		List<int> list2 = new List<int>();
		foreach (int item in currentSelectRoleList)
		{
			if (list.Contains(item))
			{
				list2.Add(item);
			}
		}
		List<int> list3 = new List<int>(list2);
		foreach (int item2 in list)
		{
			if (!list2.Contains(item2))
			{
				list3.Add(item2);
			}
		}
		OpenRoleMainViewData param = new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			SelectRoleId = dataId,
			RoleIdList = list3,
			TeamPositionType = ETeamPositionType.RoleSelect
		};
		RoleController.Instance.OpenRoleMainViewByParam(param);
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(GetHelpId());
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(CyberPunkController.Instance.CurrentActivityId))
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}

	private void RefreshTargetInfo()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CyberPunkConfig.Instance?.GetStageConfig(StageId);
		if (!val.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		EdgeRunnerLordGym value = val.Value;
		instance.SetLocalTextNew(text, "AdamChallenge_Level", new _003C_003Ez__ReadOnlySingleElementList<object>(value.Level));
		value = val.Value;
		if (value.BuffNumLength > 0)
		{
			value = val.Value;
			string[] array = new string[value.BuffNumLength];
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = val.Value;
				if (num2 >= value.BuffNumLength)
				{
					break;
				}
				int num3 = num;
				value = val.Value;
				array[num3] = value.BuffNum(num);
				num++;
			}
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(6);
			value = val.Value;
			instance2.SetLocalTextNew(text2, value.BuffDesc, array);
		}
		else
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(6);
			value = val.Value;
			instance3.SetLocalTextNew(text3, value.BuffDesc);
		}
	}

	private int GetHelpId()
	{
		return 0;
	}
}
