using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewNewbieCourseV2 : ActivitySubViewBase
{
	private class EComponents
	{
		public const int BtnReward = 0;

		public const int TxtTipNum = 1;

		public const int SvList = 2;

		public const int QuestItem = 3;

		public const int TexLogo = 4;

		public const int TxtTopInfo = 5;

		public const int TxtTopTime = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewNewbieCourseV2 _003C_003E4__this;

		private UUIButtonComponent _003CrewardBtn_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewNewbieCourseV2 activitySubViewNewbieCourseV = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01cd;
					}
					_003CrewardBtn_003E5__2 = activitySubViewNewbieCourseV.GetButton(0);
					if (_003CrewardBtn_003E5__2 == null)
					{
						goto IL_011a;
					}
					UUIItem val2 = ((ULGUIBehaviour)_003CrewardBtn_003E5__2).RootUIComp.Get();
					AActor obj = ((val2 != null) ? ((UActorComponent)val2).GetOwner() : null) ?? ((UActorComponent)_003CrewardBtn_003E5__2).GetOwner();
					AUIBaseActor actor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					activitySubViewNewbieCourseV.RewardBannerPanel = new NewbieCourseV2RewardBannerPanel();
					activitySubViewNewbieCourseV.RewardBannerPanel.SetActivityId(activitySubViewNewbieCourseV.ActivityData?.Id ?? 0);
					val3 = activitySubViewNewbieCourseV.RewardBannerPanel.CreateThenShowByActorAsync((AActor)(object)actor);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				UUIItem val4 = ((ULGUIBehaviour)_003CrewardBtn_003E5__2).RootUIComp.Get();
				if (val4 != null)
				{
					val4.SetRaycastTarget(false);
				}
				goto IL_011a;
				IL_01cd:
				val.GetResult();
				goto end_IL_000e;
				IL_011a:
				IReadOnlyList<NewbieCourseV2> configList = ActivityNewbieCourseV2Config.Instance.GetConfigList(activitySubViewNewbieCourseV.ActivityData?.Id ?? 0);
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = activitySubViewNewbieCourseV.GetScrollViewWithScrollbar(2);
				Func<NewbieCourseV2Item> gridProxyCreateFunction = activitySubViewNewbieCourseV.InitItem;
				AActor owner = ((UActorComponent)activitySubViewNewbieCourseV.GetItem(3)).GetOwner();
				activitySubViewNewbieCourseV.RewardListScrollView = new GenericScrollViewNew<NewbieCourseV2Item, NewbieCourseV2>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				activitySubViewNewbieCourseV.ApplyRewardListContentPadding();
				val3 = activitySubViewNewbieCourseV.RewardListScrollView.RefreshByDataAsync(configList);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_01cd;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardBtn_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardBtn_003E5__2 = null;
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

	private const string NewcomerLogoMaleResourceId = "T_NewcomerLogoMale";

	private const string NewcomerLogoFemaleResourceId = "T_NewcomerLogoFemale";

	private GenericScrollViewNew<NewbieCourseV2Item, NewbieCourseV2>? RewardListScrollView;

	private ActivityNewbieCourseV2Data? ActivityData;

	private NewbieCourseV2RewardBannerPanel? RewardBannerPanel;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as ActivityNewbieCourseV2Data;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		RefreshViewStateAndScrollToFocus();
	}

	protected override void OnTimer(float gap)
	{
		if (ActivityBaseData != null)
		{
			(bool, string, long) timeVisibleAndRemainTime = GetTimeVisibleAndRemainTime();
			bool item = timeVisibleAndRemainTime.Item1;
			string item2 = timeVisibleAndRemainTime.Item2;
			UUIText text = GetText(6);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(item);
				text.SetText(item2, true);
			}
		}
	}

	protected override void OnSequenceStart(string sequenceName)
	{
		if (!(sequenceName != "Start"))
		{
			RewardListScrollView?.PlayTurnAnimation();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
		EventSystem.Instance.Add(EEventName.OnPlayerLevelChanged, (Delegate)new Action<int, int, int, int, int, int, int>(OnPlayerLevelChanged));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
		EventSystem.Instance.Remove(EEventName.OnPlayerLevelChanged, (Delegate)new Action<int, int, int, int, int, int, int>(OnPlayerLevelChanged));
	}

	protected override void OnBeforeDestroy()
	{
		RewardBannerPanel?.Destroy();
		RewardBannerPanel = null;
		foreach (NewbieCourseV2Item item in RewardListScrollView?.GetScrollItemList() ?? new List<NewbieCourseV2Item>())
		{
			AddChild(item);
		}
	}

	private NewbieCourseV2Item InitItem()
	{
		NewbieCourseV2Item newbieCourseV2Item = new NewbieCourseV2Item();
		if (ActivityData != null)
		{
			newbieCourseV2Item.SetActivityData(ActivityData);
		}
		return newbieCourseV2Item;
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (ActivityData != null && ActivityData.Id == activityId)
		{
			RefreshViewState();
		}
	}

	private void OnPlayerLevelChanged(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp)
	{
		if (ActivityData != null)
		{
			RefreshViewStateAndScrollToFocus();
		}
	}

	private int GetFocusRewardRowIndex(IReadOnlyList<NewbieCourseV2> configList)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null || configList.Count == 0)
		{
			return 0;
		}
		NewbieCourseV2 val;
		for (int i = 0; i < configList.Count; i++)
		{
			ActivityNewbieCourseV2Data? activityData = ActivityData;
			val = configList[i];
			if (activityData.GetRewardState(val.TargetLevel) == ENewbieCourseV2ItemState.CanReceive)
			{
				return i;
			}
		}
		for (int j = 0; j < configList.Count; j++)
		{
			ActivityNewbieCourseV2Data? activityData2 = ActivityData;
			val = configList[j];
			if (activityData2.GetRewardState(val.TargetLevel) == ENewbieCourseV2ItemState.Unaccomplished)
			{
				return j;
			}
		}
		return Math.Max(configList.Count - 1, 0);
	}

	private void RefreshViewStateAndScrollToFocus()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		RefreshViewState();
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			TryScrollRewardListToFocusRow();
		}), (Stat)null, (string)null);
	}

	private void ApplyRewardListContentPadding()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		AUIBaseActor val = ((scrollViewWithScrollbar != null) ? ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent() : null);
		if (val != null)
		{
			UActorComponent componentByClass = ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
			UUIVerticalLayout val2 = (UUIVerticalLayout)(object)((componentByClass is UUIVerticalLayout) ? componentByClass : null);
			if (val2 != null)
			{
				FMargin padding = val2.GetPadding();
				padding.Top = 16f;
				val2.SetPadding(padding);
			}
		}
	}

	private void TryScrollRewardListToFocusRow()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null || RewardListScrollView == null)
		{
			return;
		}
		IReadOnlyList<NewbieCourseV2> configList = ActivityNewbieCourseV2Config.Instance.GetConfigList(ActivityData.Id);
		int focusRewardRowIndex = GetFocusRewardRowIndex(configList);
		if (focusRewardRowIndex >= configList.Count)
		{
			return;
		}
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		if (scrollViewWithScrollbar == null)
		{
			return;
		}
		UUIItem itemByIndex = RewardListScrollView.GetItemByIndex(focusRewardRowIndex);
		if (itemByIndex != null)
		{
			UUIItem val = ((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get();
			if (val != null)
			{
				FVector relativeLocation = ((USceneComponent)val).RelativeLocation;
				FVector2D val2 = new FVector2D(relativeLocation.X, relativeLocation.Y);
				scrollViewWithScrollbar.ScrollToTop(ref val2, itemByIndex, false);
				val.SetAnchorOffsetY(val.GetAnchorOffsetY() - 16f);
			}
		}
	}

	private void RefreshViewState()
	{
		int? playerLevel = PlayerInfoModel.Instance.GetPlayerLevel();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(playerLevel.ToString(), true);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(ActivityData?.GetTitle() ?? "", true);
		}
		UUITexture texture = GetTexture(4);
		if (texture != null)
		{
			string resourceId = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? "T_NewcomerLogoMale" : "T_NewcomerLogoFemale");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetTextureByPath(resourcePath, texture);
			}
		}
		if (RewardBannerPanel != null)
		{
			RewardBannerPanel.SetActivityId(ActivityData?.Id ?? 0);
			RewardBannerPanel.RefreshWeaponPreviewEntrance();
		}
		foreach (NewbieCourseV2Item item in RewardListScrollView?.GetScrollItemList() ?? new List<NewbieCourseV2Item>())
		{
			item.RefreshCurrentState();
		}
	}
}
