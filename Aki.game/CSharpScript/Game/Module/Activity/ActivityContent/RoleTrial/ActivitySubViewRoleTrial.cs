using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleTrial;

public class ActivitySubViewRoleTrial : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TexInfluence = 0;

		public const int TexRoleSpine = 1;

		public const int PanelRole = 2;

		public const int TitleItem = 3;

		public const int DescriptionItem = 4;

		public const int RoleAttribute = 5;

		public const int BtnRolePreview = 6;

		public const int RewardListItem = 7;

		public const int FunctionArea = 8;

		public const int PanelDone = 9;

		public const int PanelOngoing = 10;

		public const int BtnReward = 11;

		public const int TexRoleBackground1 = 12;

		public const int TexRoleBackground2 = 13;

		public const int TexColor1 = 14;

		public const int TexColor2 = 15;

		public const int TexColor3 = 16;

		public const int TexColor4 = 17;

		public const int TexColor5 = 18;

		public const int SkipGachaButton = 19;

		public const int ScrollView = 20;

		public const int LayoutRoleItem = 21;

		public const int RoleSpineItem = 22;

		public const int BtnRedPointL = 23;

		public const int BtnRedPointR = 24;

		public const int BtnNewPointL = 25;

		public const int BtnNewPointR = 26;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewRoleTrial _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewRoleTrial activitySubViewRoleTrial = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				switch (num)
				{
				default:
				{
					UUIItem item = activitySubViewRoleTrial.GetItem(3);
					activitySubViewRoleTrial.TitleComponent = new ActivityTitleTypeA();
					val2 = activitySubViewRoleTrial.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022d:
					val.GetResult();
					item2 = activitySubViewRoleTrial.GetItem(8);
					activitySubViewRoleTrial.FunctionalComponent = new ActivityFunctionalTypeA(activitySubViewRoleTrial.ActivityBaseData);
					val2 = activitySubViewRoleTrial.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					item3 = activitySubViewRoleTrial.GetItem(4);
					activitySubViewRoleTrial.DescriptionComponent = new ActivityDescriptionTypeB();
					val2 = activitySubViewRoleTrial.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_0125;
					IL_01a9:
					val.GetResult();
					item4 = activitySubViewRoleTrial.GetItem(5);
					activitySubViewRoleTrial.RoleDescribeComponent = new ActivityRoleDescribeComponent();
					val2 = activitySubViewRoleTrial.RoleDescribeComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_022d;
					IL_0125:
					val.GetResult();
					item5 = activitySubViewRoleTrial.GetItem(7);
					activitySubViewRoleTrial.RewardListComponent = new ActivityRewardList<ActivitySmallItemGrid, IItemGridData>();
					val2 = activitySubViewRoleTrial.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_01a9;
				}
				val.GetResult();
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = activitySubViewRoleTrial.GetScrollViewWithScrollbar(20);
				activitySubViewRoleTrial.RoleScroll = new GenericScrollViewNew<RoleItem, int>(scrollViewWithScrollbar, activitySubViewRoleTrial.InitRoleItem);
				activitySubViewRoleTrial.ScrollDefaultWidth = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().GetWidth();
				activitySubViewRoleTrial.RedDotButtonPair = new Tuple<UUIItem, UUIItem>(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)activitySubViewRoleTrial.GetButton(23)).RootUIComp), TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)activitySubViewRoleTrial.GetButton(24)).RootUIComp));
				activitySubViewRoleTrial.NewButtonPair = new Tuple<UUIItem, UUIItem>(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)activitySubViewRoleTrial.GetButton(25)).RootUIComp), TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)activitySubViewRoleTrial.GetButton(26)).RootUIComp));
				activitySubViewRoleTrial.LevelSequenceSwitchPlayer = new LevelSequencePlayer(activitySubViewRoleTrial.RootItem);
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

	public float SCROLL_TOLERANCE = 0.1f;

	private GenericScrollViewNew<RoleItem, int> RoleScroll;

	protected float ScrollDefaultWidth;

	private Tuple<UUIItem, UUIItem> RedDotItemPair;

	private Tuple<UUIItem, UUIItem> NewItemPair;

	private Tuple<UUIItem, UUIItem> RedDotButtonPair;

	private Tuple<UUIItem, UUIItem> NewButtonPair;

	private bool HasSelectedNewRole;

	protected new ActivityRoleTrialData? ActivityBaseData => base.ActivityBaseData as ActivityRoleTrialData;

	private ActivityTitleTypeA? TitleComponent { get; set; }

	private ActivityDescriptionTypeB? DescriptionComponent { get; set; }

	private ActivityRoleDescribeComponent? RoleDescribeComponent { get; set; }

	private ActivityRewardList<ActivitySmallItemGrid, IItemGridData>? RewardListComponent { get; set; }

	private ActivityFunctionalTypeA? FunctionalComponent { get; set; }

	protected int CurrentRoleId { get; set; }

	private LevelSequencePlayer? LevelSequenceSwitchPlayer { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(ButtonRolePreviewClick));
		num++;
		span2[num] = (11, new Action(ButtonRewardClaimedClick));
		num++;
		span2[num] = (19, new Action(ButtonSkipGachaClick));
		num++;
		span2[num] = (23, new Action(ButtonRedPointLeftClick));
		num++;
		span2[num] = (24, new Action(ButtonRedPointRightClick));
		num++;
		span2[num] = (25, new Action(ButtonNewPointLeftClick));
		num++;
		span2[num] = (26, new Action(ButtonNewPointRightClick));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__41))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		ActivityTitleTypeA? titleComponent = TitleComponent;
		object obj;
		Activity val;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj = val.DescTheme;
		}
		titleComponent.SetSubTitleVisible(!StringUtils.IsEmpty((string)obj));
		object value;
		if (!localConfig.HasValue)
		{
			value = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			value = val.DescTheme;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			ActivityTitleTypeA? titleComponent2 = TitleComponent;
			val = localConfig.Value;
			titleComponent2.SetSubTitleByTextId(val.DescTheme);
		}
		RefreshTimerText();
		RewardListComponent.SetTitleByTextId("CollectActivity_reward");
		RewardListComponent.InitGridLayout(InitGridItem);
		FunctionalComponent.FunctionButton.SetFunction(ButtonInstanceEnterClick);
		List<int> roleIdList = ActivityBaseData.RoleIdList;
		if (roleIdList.Count != 0)
		{
			int roleId = roleIdList[0];
			if (OpenParam != null)
			{
				roleId = (int)OpenParam;
			}
			else if (ActivityBaseData.CurrentRoleId != 0 && roleIdList.Contains(ActivityBaseData.CurrentRoleId))
			{
				roleId = ActivityBaseData.CurrentRoleId;
			}
			HasSelectedNewRole = ActivityBaseData.GetIsNewByRoleId(roleId);
			RefreshScrollWidth(roleIdList.Count);
			RoleScroll.RefreshByData(roleIdList, () =>
			{
				SelectRoleToggle(roleId);
				RefreshIndexPair();
				OnRoleScrollValueChange();
			});
		}
	}

	private void RefreshScrollWidth(int roleCount)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(20);
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(2);
		float width = Math.Min((GetItem(21).GetWidth() + horizontalLayout.GetSpacing()) * (float)roleCount, ScrollDefaultWidth);
		((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetWidth(width);
	}

	protected override void OnBeforeShow()
	{
		RoleScroll.BindScrollValueChange((FVector2D progress) =>
		{
			OnRoleScrollValueChange();
		});
		if (!HasSelectedNewRole)
		{
			List<int> roleIdList = ActivityBaseData.RoleIdList;
			foreach (int item in roleIdList)
			{
				if (ActivityBaseData.GetIsNewByRoleId(item))
				{
					int index = roleIdList.IndexOf(item);
					UUIItem itemByIndex = RoleScroll.GetItemByIndex(index);
					RoleScroll?.ScrollTo(itemByIndex);
					SelectRoleToggle(item);
					break;
				}
			}
		}
		HasSelectedNewRole = false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnStateChange);
		EventSystem.Instance.Add<int>(EEventName.OnTrialRoleDataChanged, OnStateChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnStateChange));
		EventSystem.Instance.Remove(EEventName.OnTrialRoleDataChanged, (Delegate)new Action<int>(OnStateChange));
	}

	protected override void OnBeforeHide()
	{
		if (!ActivityBaseData.IsRoleInstanceOn())
		{
			ActivityBaseData.SetRoleTrialState(ERoleTrialFlowState.ActivityOff);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (!ActivityBaseData.IsRoleInstanceOn())
		{
			ActivityBaseData.SetRoleTrialState(ERoleTrialFlowState.ActivityOff);
			SetRoleId(0);
		}
		LevelSequenceSwitchPlayer?.Clear();
	}

	protected override void OnRefreshView()
	{
		RefreshCondition();
		RefreshTimerText();
		ActivityBaseData.SetRoleTrialState(ERoleTrialFlowState.ActivityOn);
		if (ActivityBaseData.CurrentRoleId != CurrentRoleId)
		{
			SelectRoleToggle(ActivityBaseData.CurrentRoleId);
		}
		else
		{
			PlaySwitchSequence();
		}
	}

	private void RefreshCondition()
	{
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		FunctionalComponent.FunctionButton.SetUiActive(flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void OnStateChange(int id)
	{
		if (id == ActivityBaseData.Id)
		{
			List<int> roleIdList = ActivityBaseData.RoleIdList;
			RefreshScrollWidth(roleIdList.Count);
			int roleId = CurrentRoleId;
			bool needFallback = roleIdList.Count > 0 && !roleIdList.Contains(roleId);
			if (needFallback)
			{
				roleId = roleIdList[0];
			}
			RoleScroll.RefreshByData(roleIdList, () =>
			{
				MarkSelectRoleToggle(roleId, needFallback);
				RefreshRole(roleId);
				RefreshIndexPair();
				OnRoleScrollValueChange();
			});
		}
	}

	private void OnRoleScrollValueChange()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		bool flag = false;
		bool flag2 = false;
		if (RedDotItemPair == null || !((UnrealObject)RedDotItemPair.Item1).IsValid() || !((UnrealObject)RedDotItemPair.Item2).IsValid())
		{
			RedDotButtonPair.Item1.SetUIActive(false);
			RedDotButtonPair.Item2.SetUIActive(false);
		}
		else
		{
			flag = (int)RoleScroll.IsItemFullyOutOfViewport(RedDotItemPair.Item1, SCROLL_TOLERANCE) == 1;
			flag2 = (int)RoleScroll.IsItemInViewport(RedDotItemPair.Item2, SCROLL_TOLERANCE) == 2;
			RedDotButtonPair.Item1.SetUIActive(flag);
			RedDotButtonPair.Item2.SetUIActive(flag2);
		}
		if (NewItemPair == null || !((UnrealObject)NewItemPair.Item1).IsValid() || !((UnrealObject)NewItemPair.Item2).IsValid())
		{
			NewButtonPair.Item1.SetUIActive(false);
			NewButtonPair.Item2.SetUIActive(false);
			return;
		}
		bool uIActive = (int)RoleScroll.IsItemFullyOutOfViewport(NewItemPair.Item1, SCROLL_TOLERANCE) == 1 && !flag;
		bool uIActive2 = (int)RoleScroll.IsItemInViewport(NewItemPair.Item2, SCROLL_TOLERANCE) == 2 && !flag2;
		NewButtonPair.Item1.SetUIActive(uIActive);
		NewButtonPair.Item2.SetUIActive(uIActive2);
	}

	private void RefreshIndexPair()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> roleIdList = ActivityBaseData.RoleIdList;
		for (int i = 0; i < roleIdList.Count; i++)
		{
			int roleId = roleIdList[i];
			if (ActivityBaseData.GetRewardStateByRoleId(roleId) == ERoleTrialRewardState.FinishedAndUnClaimed)
			{
				list.Add(i);
			}
			if (ActivityBaseData.GetIsNewByRoleId(roleId))
			{
				list2.Add(i);
			}
		}
		if (list.Count > 0)
		{
			RedDotItemPair = new Tuple<UUIItem, UUIItem>(RoleScroll.GetItemByIndex(list[0]), RoleScroll.GetItemByIndex(list[list.Count - 1]));
		}
		else
		{
			RedDotItemPair = null;
		}
		if (list2.Count > 0)
		{
			NewItemPair = new Tuple<UUIItem, UUIItem>(RoleScroll.GetItemByIndex(list2[0]), RoleScroll.GetItemByIndex(list2[list2.Count - 1]));
		}
		else
		{
			NewItemPair = null;
		}
	}

	private void MarkRoleIdAsOld(int roleId)
	{
		if (ActivityBaseData.GetIsNewByRoleId(roleId))
		{
			ActivityBaseData.SaveRemindTime(roleId);
			int index = ActivityBaseData.RoleIdList.IndexOf(roleId);
			RoleScroll.GetScrollItemByIndex(index)?.MarkAsOld();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
		}
	}

	private void SetRoleId(int roleId)
	{
		CurrentRoleId = roleId;
		ActivityBaseData.CurrentRoleId = roleId;
	}

	private void RefreshRole(int roleId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		SetRoleId(roleId);
		Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(roleId);
		ActivityRoleTrialConfig instance = ActivityRoleTrialConfig.Instance;
		RoleTrialInfo value = roleTrialInfoConfigByRoleId.Value;
		Nullable roleTrialRoleConfigByRoleId = instance.GetRoleTrialRoleConfigByRoleId(value.RoleId);
		RoleTrialRoleConfig value2 = roleTrialRoleConfigByRoleId.Value;
		string text = value2.Introduction;
		if (StringUtils.IsEmpty(text))
		{
			Activity value3 = ActivityBaseData.LocalConfig.Value;
			text = value3.Desc;
		}
		bool flag = !StringUtils.IsEmpty(text);
		DescriptionComponent.SetContentVisible(flag);
		if (flag)
		{
			DescriptionComponent.SetContentByTextId(text);
		}
		ActivityRoleDescribeComponent? roleDescribeComponent = RoleDescribeComponent;
		value = roleTrialInfoConfigByRoleId.Value;
		roleDescribeComponent.Update(value.RoleId);
		UUIItem roleItem = GetItem(22);
		USpineSkeletonAnimationComponent roleSpine = GetSpine(1);
		RoleConfig instance2 = RoleConfig.Instance;
		value = roleTrialInfoConfigByRoleId.Value;
		Nullable roleConfig = instance2.GetRoleConfig(value.RoleId);
		roleItem.SetUIActive(false);
		value2 = roleTrialRoleConfigByRoleId.Value;
		float[] param = value2.SpineParam();
		value2 = roleTrialRoleConfigByRoleId.Value;
		string formationSpineAtlas = value2.FormationSpineAtlas;
		value2 = roleTrialRoleConfigByRoleId.Value;
		UniTaskExtension.Then(SetSpineAssetByPath(formationSpineAtlas, value2.FormationSpineSkeletonData, roleSpine), (Action)(() =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			roleItem.SetAnchorOffsetX(param[0]);
			roleItem.SetAnchorOffsetY(param[1]);
			roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
			roleItem.SetUIActive(true);
			roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
		}));
		UUITexture texture = GetTexture(12);
		UUITexture texture2 = GetTexture(13);
		value2 = roleTrialRoleConfigByRoleId.Value;
		if (!string.IsNullOrEmpty(value2.RoleStand2))
		{
			value2 = roleTrialRoleConfigByRoleId.Value;
			SetTextureShowUntilLoaded(value2.RoleStand2, texture);
			value2 = roleTrialRoleConfigByRoleId.Value;
			SetTextureShowUntilLoaded(value2.RoleStand2, texture2);
		}
		value2 = roleTrialRoleConfigByRoleId.Value;
		RefreshUiConfigPerformance(value2.UiConfigId);
		if (roleConfig.HasValue)
		{
			RoleInfo value4 = roleConfig.Value;
			int partyId = value4.PartyId;
			Nullable influenceConfig = InfluenceConfig.Instance.GetInfluenceConfig(partyId);
			object obj;
			Influence val;
			if (!influenceConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				val = influenceConfig.GetValueOrDefault();
				obj = val.Logo;
			}
			if (!StringUtils.IsEmpty((string)obj))
			{
				UUITexture texture3 = GetTexture(0);
				val = influenceConfig.Value;
				SetTextureByPath(val.Logo, texture3);
			}
		}
		UUIButtonComponent? button = GetButton(19);
		bool flag2 = FunctionModel.Instance.IsOpen(10009);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			value = roleTrialInfoConfigByRoleId.Value;
			val2.SetUIActive((value.GachaId > 0) & flag2);
		}
		RefreshReward(roleId);
	}

	private void PlaySwitchSequence()
	{
		if (LevelSequenceSwitchPlayer.GetCurrentSequence() == "Switch")
		{
			LevelSequenceSwitchPlayer.ReplaySequenceByKey("Switch");
		}
		else
		{
			LevelSequenceSwitchPlayer.PlayLevelSequenceByName("Switch");
		}
	}

	private void RefreshUiConfigPerformance(int uiConfigId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTrialUiConfigById = ActivityRoleTrialConfig.Instance.GetRoleTrialUiConfigById(uiConfigId);
		UUITexture? texture = GetTexture(14);
		object obj;
		RoleTrialUiConfig valueOrDefault;
		if (!roleTrialUiConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = roleTrialUiConfigById.GetValueOrDefault();
			obj = valueOrDefault.Color1;
		}
		if (obj == null)
		{
			obj = "";
		}
		((UUIItem)texture).SetColor(FColor.FromHex((string)obj));
		UUITexture? texture2 = GetTexture(15);
		object obj2;
		if (!roleTrialUiConfigById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = roleTrialUiConfigById.GetValueOrDefault();
			obj2 = valueOrDefault.Color2;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		((UUIItem)texture2).SetColor(FColor.FromHex((string)obj2));
		UUITexture? texture3 = GetTexture(16);
		object obj3;
		if (!roleTrialUiConfigById.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = roleTrialUiConfigById.GetValueOrDefault();
			obj3 = valueOrDefault.Color3;
		}
		if (obj3 == null)
		{
			obj3 = "";
		}
		((UUIItem)texture3).SetColor(FColor.FromHex((string)obj3));
		UUITexture? texture4 = GetTexture(17);
		object obj4;
		if (!roleTrialUiConfigById.HasValue)
		{
			obj4 = null;
		}
		else
		{
			valueOrDefault = roleTrialUiConfigById.GetValueOrDefault();
			obj4 = valueOrDefault.Color4;
		}
		if (obj4 == null)
		{
			obj4 = "";
		}
		((UUIItem)texture4).SetColor(FColor.FromHex((string)obj4));
		UUITexture? texture5 = GetTexture(18);
		object obj5;
		if (!roleTrialUiConfigById.HasValue)
		{
			obj5 = null;
		}
		else
		{
			valueOrDefault = roleTrialUiConfigById.GetValueOrDefault();
			obj5 = valueOrDefault.Color5;
		}
		if (obj5 == null)
		{
			obj5 = "";
		}
		((UUIItem)texture5).SetColor(FColor.FromHex((string)obj5));
	}

	private void RefreshReward(int roleId)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		List<IItemGridData> rewardDataByRoleId = ActivityBaseData.GetRewardDataByRoleId(roleId);
		RewardListComponent.SetItemLayoutVisible(rewardDataByRoleId != null && rewardDataByRoleId.Count > 0);
		ERoleTrialRewardState rewardStateByRoleId = ActivityBaseData.GetRewardStateByRoleId(roleId);
		if (rewardDataByRoleId != null && rewardDataByRoleId.Count > 0)
		{
			RewardListComponent.RefreshItemLayout(rewardDataByRoleId);
		}
		GetItem(9).SetUIActive(rewardStateByRoleId == ERoleTrialRewardState.FinishedAndClaimed);
		GetItem(10).SetUIActive(rewardStateByRoleId == ERoleTrialRewardState.InActive);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(rewardStateByRoleId == ERoleTrialRewardState.FinishedAndUnClaimed);
	}

	private void SelectRoleToggle(int roleId)
	{
		int num = ActivityBaseData.RoleIdList.IndexOf(roleId);
		if (num >= 0)
		{
			RoleScroll.GetScrollItemByIndex(num)?.SetToggleState(bSelectOn: true, bFireEvent: true);
		}
	}

	private void MarkSelectRoleToggle(int roleId, bool fireEvent)
	{
		List<int> roleIdList = ActivityBaseData.RoleIdList;
		int num = roleIdList.IndexOf(roleId);
		for (int i = 0; i < roleIdList.Count; i++)
		{
			RoleItem scrollItemByIndex = RoleScroll.GetScrollItemByIndex(i);
			if (scrollItemByIndex == null)
			{
				continue;
			}
			bool flag = scrollItemByIndex.IsToggleChecked();
			if (i == num)
			{
				if (!flag)
				{
					scrollItemByIndex.SetToggleState(bSelectOn: true, fireEvent);
				}
			}
			else if (flag)
			{
				scrollItemByIndex.SetToggleState(bSelectOn: false);
			}
		}
	}

	private ActivitySmallItemGrid InitGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	private RoleItem InitRoleItem()
	{
		return new RoleItem(ActivityBaseData)
		{
			ToggleCallBack = ToggleCallBack
		};
	}

	private void ToggleCallBack(int roleId, bool state)
	{
		int index = ActivityBaseData.RoleIdList.IndexOf(CurrentRoleId);
		RoleScroll.GetScrollItemByIndex(index)?.SetToggleState(bSelectOn: false);
		RefreshRole(roleId);
		MarkRoleIdAsOld(roleId);
		RefreshIndexPair();
		OnRoleScrollValueChange();
		PlaySwitchSequence();
	}

	private void ButtonRolePreviewClick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(CurrentRoleId);
		int num;
		if (!roleTrialInfoConfigByRoleId.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleTrialInfo valueOrDefault = roleTrialInfoConfigByRoleId.GetValueOrDefault();
			num = valueOrDefault.TrialRoleId;
		}
		int selectRoleId = num;
		List<int> roleTrialIdList = ActivityBaseData.RoleTrialIdList;
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, selectRoleId, roleTrialIdList, null, (bool _, int _) =>
		{
			ActivityBaseData.SetRoleTrialState(ERoleTrialFlowState.RolePreview);
		});
	}

	private void ButtonRewardClaimedClick()
	{
		ActivityRoleTrialController.Instance.RequestRoleInstanceReward(CurrentRoleId, ActivityBaseData.Id);
	}

	private void ButtonInstanceEnterClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			if (RoleController.Instance.IsInRoleTrial())
			{
				GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			}
			else
			{
				int? instanceIdByRoleId = ActivityBaseData.GetInstanceIdByRoleId(CurrentRoleId);
				if (instanceIdByRoleId.HasValue)
				{
					ActivityBaseData.SetRoleTrialState(ERoleTrialFlowState.RoleInstance);
					UniTaskExtensions.ContinueWith<bool>(ActivityRoleTrialController.Instance.EnterRoleTrialDungeonDirectly(instanceIdByRoleId.Value, ActivityBaseData.Id, CurrentRoleId), (Action<bool>)((bool success) =>
					{
						if (!success)
						{
							ActivityBaseData.SetRoleTrialState(ERoleTrialFlowState.ActivityOn);
						}
					}));
				}
			}
		});
	}

	private void ButtonSkipGachaClick()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(CurrentRoleId);
		GachaModel instance = GachaModel.Instance;
		RoleTrialInfo value = roleTrialInfoConfigByRoleId.Value;
		if (!instance.CheckGachaValidByGachaId(value.GachaId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_1400017_Text");
			return;
		}
		GachaController instance2 = GachaController.Instance;
		value = roleTrialInfoConfigByRoleId.Value;
		instance2.OpenGachaView(value.GachaId);
	}

	private void ButtonRedPointLeftClick()
	{
		if (RedDotItemPair != null && ((UnrealObject)RedDotItemPair.Item1).IsValid())
		{
			RoleScroll.ScrollTo(RedDotItemPair.Item1);
		}
	}

	private void ButtonRedPointRightClick()
	{
		if (RedDotItemPair != null && ((UnrealObject)RedDotItemPair.Item2).IsValid())
		{
			RoleScroll.ScrollToLeftByItem(RedDotItemPair.Item1);
		}
	}

	private void ButtonNewPointLeftClick()
	{
		if (NewItemPair != null && ((UnrealObject)NewItemPair.Item1).IsValid())
		{
			RoleScroll.ScrollTo(NewItemPair.Item1);
		}
	}

	private void ButtonNewPointRightClick()
	{
		if (NewItemPair != null && ((UnrealObject)NewItemPair.Item2).IsValid())
		{
			RoleScroll.ScrollToLeftByItem(NewItemPair.Item1);
		}
	}
}
