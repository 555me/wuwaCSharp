using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueRoleSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		DynamicGroupLayout,
		DynamicGroupItem,
		TxtScore,
		ScoreUpItem,
		TxtEnvironmentLv,
		TxtEnvironment,
		RoleLayout,
		RolePosItem,
		PanelTag,
		SpriteTag,
		TxtTag,
		BtnDetail,
		BtnConfirm,
		FilterSortItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleGroupLayout_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueRoleSelectView weeklyRogueRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RoleSelectModel.Instance.ClearData();
					weeklyRogueRoleSelectView.RoleList = new List<RoleDataBase>(RoleModel.Instance.GetRoleList());
					IEnumerator<int> enumerator = WeeklyRogueModel.Instance.GetAllRecommendRole().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (RoleModel.Instance.GetRoleDataById(current) == null)
							{
								weeklyRogueRoleSelectView.RoleList.Add(new WeeklyRoguePreviewRoleData(current));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					weeklyRogueRoleSelectView.DynamicRoleGroupLayout = new DynamicScrollView<WeeklyRogueRoleDynamicContainer, WeeklyRogueRoleDynamicItem, IWeeklyRogueRoleGroupInfo>(weeklyRogueRoleSelectView.GetUIDynScrollViewComponent(1), weeklyRogueRoleSelectView.GetItem(2), new WeeklyRogueRoleDynamicItem(), weeklyRogueRoleSelectView.OnCreateRoleGroup);
					UniTask val = weeklyRogueRoleSelectView.DynamicRoleGroupLayout.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleGroupLayout_003Ed__18>(ref val2, ref this);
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
				weeklyRogueRoleSelectView.DynamicRoleGroupLayout.RefreshByData(weeklyRogueRoleSelectView.GenerateAllRoleGroupInfo(weeklyRogueRoleSelectView.RoleList).ToArray());
				weeklyRogueRoleSelectView.DynamicRoleGroupLayout.LateScrollTo(0);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueRoleSelectView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals26.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals26.CloseMe();
					});
					CS_0024_003C_003E8__locals26.CaptionItem.SetHelpCallBack(CS_0024_003C_003E8__locals26.OnBtnHelpBtn);
					list.Add(CS_0024_003C_003E8__locals26.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals26.ButtonConfirm = new ButtonItem();
					list.Add(CS_0024_003C_003E8__locals26.ButtonConfirm.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(13)).GetOwner()));
					CS_0024_003C_003E8__locals26.ButtonConfirm.SetFunction(CS_0024_003C_003E8__locals26.OnClickConfirm);
					CS_0024_003C_003E8__locals26.ButtonRoleDetail = new ButtonItem();
					list.Add(CS_0024_003C_003E8__locals26.ButtonRoleDetail.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(12)).GetOwner()));
					CS_0024_003C_003E8__locals26.ButtonRoleDetail.SetFunction(CS_0024_003C_003E8__locals26.OnClickRoleDetail);
					CS_0024_003C_003E8__locals26.FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(CS_0024_003C_003E8__locals26.GetItem(14), CS_0024_003C_003E8__locals26.UpdateRoleList);
					list.Add(CS_0024_003C_003E8__locals26.InitRoleGroupLayout());
					CS_0024_003C_003E8__locals26.TeamPosLayout = new GenericLayout<WeeklyRogueRolePosItem, IWeeklyRogueRolePosInfo>((UUILayoutBase)(object)CS_0024_003C_003E8__locals26.GetHorizontalLayout(7), CS_0024_003C_003E8__locals26.OnCreatePos);
					CS_0024_003C_003E8__locals26.RefreshTeamSelect();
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
				CS_0024_003C_003E8__locals26.CaptionItem.SetHelpBtnActive(state: true);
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

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ButtonConfirm;

	private ButtonItem? ButtonRoleDetail;

	protected DynamicScrollView<WeeklyRogueRoleDynamicContainer, WeeklyRogueRoleDynamicItem, IWeeklyRogueRoleGroupInfo>? DynamicRoleGroupLayout;

	private GenericLayout<WeeklyRogueRolePosItem, IWeeklyRogueRolePosInfo>? TeamPosLayout;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private List<RoleDataBase> RoleList = new List<RoleDataBase>();

	private RoleDataBase? CurSelectRole;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIDynScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		WeeklyRogueData activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
		RogueWeeklyCycle value = activityDataNew.GetCycleConfig().Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value.BuffDesc, value.BuffDescParam());
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "WeRougeFormationMonsterLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(activityDataNew.GetLvInfo()));
		FilterSortEntrance.UpdateData(EFilterSortGroupId.WeeklyRogueEditFormation, RoleList);
	}

	protected override void OnBeforeDestroy()
	{
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		}
		WeeklyRogueModel.Instance.SelectRoleIdList.Clear();
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
	}

	private void OnClickConfirm(int _)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		List<int> currentSelectRoleList = GetCurrentSelectRoleList();
		if (currentSelectRoleList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoRole");
			return;
		}
		WeeklyRogueModel.Instance.SelectRoleIdList = currentSelectRoleList;
		UiLayer.Instance.SetShowMaskLayer("WeeklyRogueRoleSelectView.RogueWeeklyArtifactSelectStart", show: true);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(WeeklyRogueController.Instance.RogueWeeklyArtifactSelectStartRequest(), (Action)(() =>
		{
			UiLayer.Instance.SetShowMaskLayer("WeeklyRogueRoleSelectView.RogueWeeklyArtifactSelectStart", show: false);
		})));
	}

	private void OnClickRoleDetail(int _)
	{
		if (CurSelectRole == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CharacterDetailsTip");
			return;
		}
		bool flag = CurSelectRole.IsTrialRole();
		int dataId = CurSelectRole.GetDataId();
		List<int> currentSelectRoleList = GetCurrentSelectRoleList();
		List<int> list = new List<int> { dataId };
		if (!flag)
		{
			list = new List<int>(currentSelectRoleList);
			foreach (RoleDataBase role in RoleList)
			{
				if (!role.IsTrialRole() && !currentSelectRoleList.Contains(role.GetDataId()))
				{
					list.Add(role.GetDataId());
				}
			}
		}
		OpenRoleMainViewData param = new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			SelectRoleId = dataId,
			RoleIdList = list,
			TeamPositionType = ETeamPositionType.RoleSelect
		};
		RoleController.Instance.OpenRoleMainViewByParam(param);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		RoleModel.Instance.StartRecordRoleSkillBranchChangeRequest();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName != EUiViewName.RoleRootView)
		{
			return;
		}
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		List<int> list = RoleModel.Instance.StopRecordRoleSkillBranchChangeRequest();
		if (list.Count <= 0)
		{
			return;
		}
		foreach (int item in list)
		{
			WeeklyRogueRoleDynamicContainer[] array = DynamicRoleGroupLayout?.GetScrollItemItems() ?? Array.Empty<WeeklyRogueRoleDynamicContainer>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RefreshRoleByRoleId(item);
			}
		}
		RefreshTeamSelect();
	}

	private void OnBtnHelpBtn()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = WeeklyRogueModel.Instance.ActivityDataNew?.GetCycleConfig();
		HelpController instance = HelpController.Instance;
		RogueWeeklyCycle value = val.Value;
		instance.OpenHelpById(value.HelpId);
	}

	[AsyncStateMachine(typeof(_003CInitRoleGroupLayout_003Ed__18))]
	private UniTask InitRoleGroupLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleGroupLayout_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleGroupLayout_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<IWeeklyRogueRoleGroupInfo> GenerateAllRoleGroupInfo(List<RoleDataBase>? roleList = null)
	{
		List<RoleDataBase> wholeRoleList = roleList ?? RoleList;
		List<IWeeklyRogueRoleGroupInfo> list = new List<IWeeklyRogueRoleGroupInfo>();
		List<RoleDataBase> classifiedRoleList = GetClassifiedRoleList(wholeRoleList, needRecommend: true);
		bool flag = classifiedRoleList.Count == 0;
		WeeklyRogueRoleGroupTitleInfo titleInfo = new WeeklyRogueRoleGroupTitleInfo
		{
			TitleId = "WeRougeFormationRecommendedRole",
			IsUp = true,
			ScoreRate = WeeklyRogueModel.Instance.ActivityDataNew?.GetScoreRate(),
			IsEmpty = (classifiedRoleList.Count == 0)
		};
		WeeklyRogueRoleGroupInfo item = new WeeklyRogueRoleGroupInfo
		{
			IsTitleType = true,
			TitleInfo = titleInfo
		};
		list.Add(item);
		if (!flag)
		{
			WeeklyRogueRoleGroupInfo item2 = new WeeklyRogueRoleGroupInfo
			{
				IsTitleType = false,
				DataList = classifiedRoleList
			};
			list.Add(item2);
		}
		List<RoleDataBase> classifiedRoleList2 = GetClassifiedRoleList(wholeRoleList, needRecommend: false);
		bool flag2 = classifiedRoleList2.Count == 0;
		WeeklyRogueRoleGroupTitleInfo titleInfo2 = new WeeklyRogueRoleGroupTitleInfo
		{
			TitleId = "WeRougeFormationOtherRole",
			IsUp = false,
			IsEmpty = flag2
		};
		WeeklyRogueRoleGroupInfo item3 = new WeeklyRogueRoleGroupInfo
		{
			IsTitleType = true,
			TitleInfo = titleInfo2
		};
		list.Add(item3);
		if (!flag2)
		{
			WeeklyRogueRoleGroupInfo item4 = new WeeklyRogueRoleGroupInfo
			{
				IsTitleType = false,
				DataList = classifiedRoleList2
			};
			list.Add(item4);
		}
		return list;
	}

	private List<RoleDataBase> GetClassifiedRoleList(List<RoleDataBase> wholeRoleList, bool needRecommend)
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (RoleDataBase wholeRole in wholeRoleList)
		{
			bool flag = WeeklyRogueModel.Instance.CheckIsRecommendRole(wholeRole.GetDataId());
			if (needRecommend == flag)
			{
				list.Add(wholeRole);
			}
		}
		List<(RoleDataBase, int)> list2 = new List<(RoleDataBase, int)>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add((list[i], i));
		}
		list2.Sort(((RoleDataBase Role, int Index) a, (RoleDataBase Role, int Index) b) =>
		{
			bool flag2 = a.Role.IsTrialRole();
			int num = (b.Role.IsTrialRole() ? 1 : 0);
			int num2 = (flag2 ? 1 : 0) - num;
			return (num2 == 0) ? (a.Index - b.Index) : num2;
		});
		list.Clear();
		foreach (var item in list2)
		{
			list.Add(item.Item1);
		}
		return list;
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool _1, EFilterSortType _2)
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.ContainsKey(i))
			{
				list2.Add(roleIndexMap[i]);
			}
		}
		foreach (RoleDataBase item in list)
		{
			if (item != null && !list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		DynamicRoleGroupLayout.RefreshByData(GenerateAllRoleGroupInfo(list2).ToArray());
	}

	private WeeklyRogueRoleDynamicContainer OnCreateRoleGroup(IWeeklyRogueRoleGroupInfo _1, UUIItem _2, int _3)
	{
		return new WeeklyRogueRoleDynamicContainer
		{
			RefreshRole = RefreshRoleSelect
		};
	}

	private void RefreshRoleSelect(RoleDataBase roleData)
	{
		CurSelectRole = roleData;
		RefreshTeamSelect();
	}

	private WeeklyRogueRolePosItem OnCreatePos()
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
		foreach (KeyValuePair<int, RoleDataBase> item in new Dictionary<int, RoleDataBase>(roleIndexMap))
		{
			if (item.Value == data)
			{
				roleIndexMap.Remove(item.Key);
				selectedRoleSet.Remove(data.GetDataId());
				break;
			}
		}
		WeeklyRogueRoleDynamicContainer[] scrollItemItems = DynamicRoleGroupLayout.GetScrollItemItems();
		for (int i = 0; i < scrollItemItems.Length; i++)
		{
			scrollItemItems[i].Refresh();
		}
		RefreshTeamSelect();
	}

	private List<int> GetCurrentSelectRoleList()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		List<int> list = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				int dataId = value.GetDataId();
				list.Add(dataId);
			}
		}
		return list;
	}

	private void RefreshTeamSelect()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		bool flag = false;
		List<IWeeklyRogueRolePosInfo> list = new List<IWeeklyRogueRolePosInfo>();
		for (int i = 1; i <= 3; i++)
		{
			WeeklyRogueRolePosInfo weeklyRogueRolePosInfo = new WeeklyRogueRolePosInfo();
			if (roleIndexMap.TryGetValue(i, out var value))
			{
				weeklyRogueRolePosInfo.Data = value;
				weeklyRogueRolePosInfo.IsRecommend = WeeklyRogueModel.Instance.CheckIsRecommendRole(weeklyRogueRolePosInfo.Data.GetDataId());
				if (!flag && weeklyRogueRolePosInfo.IsRecommend == true)
				{
					flag = true;
				}
			}
			list.Add(weeklyRogueRolePosInfo);
		}
		TeamPosLayout.RefreshByData(list);
		SetUpState(flag);
	}

	private void SetUpState(bool bUp)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		WeeklyRogueData activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
		if (activityDataNew == null)
		{
			return;
		}
		Nullable cycleConfig = activityDataNew.GetCycleConfig();
		if (cycleConfig.HasValue)
		{
			int scoreRate = activityDataNew.GetScoreRate();
			RogueWeeklyCycle value;
			int num;
			if (!bUp)
			{
				value = cycleConfig.Value;
				num = value.BaseScore;
			}
			else
			{
				value = cycleConfig.Value;
				num = value.MaxScore;
			}
			int num2 = num;
			GetItem(9).SetUIActive(true);
			UUISprite sprite = GetSprite(10);
			bool flag = bUp;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "WeRougeFormationIntegralMultiplier", new _003C_003Ez__ReadOnlySingleElementList<object>(scoreRate));
			UUIText text = GetText(3);
			text.SetText(num2.ToString(), true);
			bool flag2 = bUp;
			val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
			GetItem(4).SetUIActive(bUp);
		}
	}
}
