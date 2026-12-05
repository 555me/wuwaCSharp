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

public class ActivitySubViewNewcomerJourney : ActivitySubViewBase
{
	private class EComponents
	{
		public const int GetCharacterBtn = 0;

		public const int TabLayout = 1;

		public const int TabItem = 2;

		public const int TaskLayout = 3;

		public const int TaskItem = 4;

		public const int TipsTitleText = 5;

		public const int TipsNumText = 6;

		public const int RewardLayout = 7;

		public const int RewardItem = 8;

		public const int CantGetItem = 9;

		public const int GetBtn = 10;

		public const int GetCharacterTitle = 11;

		public const int GetCharacterDesc = 12;

		public const int GetCharacterIcon = 13;

		public const int PreviewBtn = 14;

		public const int LockItem = 15;

		public const int LockText = 16;

		public const int TitleText = 17;

		public const int TitleSubText = 18;

		public const int TitleLogo = 19;

		public const int FinishItem = 20;

		public const int RewardBg = 21;

		public const int ChapterTakenItem = 22;

		public const int CharacterNormalItem = 23;

		public const int ChapterRedDot = 24;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewNewcomerJourney _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewNewcomerJourney activitySubViewNewcomerJourney = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					activitySubViewNewcomerJourney.TaskLayout = new GenericScrollViewNew<NewcomerJourneyTaskItem, NewcomerJourneyTaskData>(activitySubViewNewcomerJourney.GetScrollViewWithScrollbar(3), activitySubViewNewcomerJourney.CreateTaskItem);
					activitySubViewNewcomerJourney.TabLayout = new GenericScrollViewNew<NewcomerJourneyTabItem, AdventureTaskChapterV2>(activitySubViewNewcomerJourney.GetScrollViewWithScrollbar(1), activitySubViewNewcomerJourney.CreateTabItem);
					activitySubViewNewcomerJourney.RewardLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(activitySubViewNewcomerJourney.GetScrollViewWithScrollbar(7), activitySubViewNewcomerJourney.CreateRewardItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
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

	private const string NEWCOMER_LOGO_MALE_RESOURCE_ID = "T_NewcomerLogoMale";

	private const string NEWCOMER_LOGO_FEMALE_RESOURCE_ID = "T_NewcomerLogoFemale";

	private const string NEWCOMER_TIP_NORMAL_RESOURCE_ID = "T_RewardTipBgNor";

	private const string NEWCOMER_TIP_REWARD_RESOURCE_ID = "T_RewardTipBgReward";

	protected GenericScrollViewNew<NewcomerJourneyTabItem, AdventureTaskChapterV2>? TabLayout;

	protected GenericScrollViewNew<NewcomerJourneyTaskItem, NewcomerJourneyTaskData>? TaskLayout;

	protected GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private ActivityNewcomerJourneyData? ActivityDataBase;

	private Nullable SelectChapterConfig;

	private bool IsSendGetReward;

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ClickGetCharacterBtn));
		num++;
		span2[num] = (10, new Action(ClickGetBtn));
		num++;
		span2[num] = (14, new Action(ClickPreviewBtn));
		BtnBindInfo = list2;
	}

	private void ClickGetCharacterBtn()
	{
		if (ActivityDataBase != null && ActivityDataBase.GetCanGetCharacter())
		{
			UiManager.Instance.OpenView(EUiViewName.NewcomerJourneyChoseRoleView, null, (bool success, int viewId) =>
			{
				AddChild(UiManager.Instance.GetView(viewId));
			});
		}
	}

	private void ClickGetBtn()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityDataBase != null && SelectChapterConfig.HasValue)
		{
			ActivityNewcomerJourneyData? activityDataBase = ActivityDataBase;
			AdventureTaskChapterV2 value = SelectChapterConfig.Value;
			if (activityDataBase.GetChapterCanGetReward(value.Id))
			{
				ActivityNewcomerJourneyController instance = ActivityNewcomerJourneyController.Instance;
				int id = ActivityDataBase.Id;
				value = SelectChapterConfig.Value;
				instance.GetChapterReward(id, value.Id);
				IsSendGetReward = true;
			}
		}
	}

	private void ClickPreviewBtn()
	{
		if (ActivityDataBase != null)
		{
			List<int> previewCharacterList = ActivityDataBase.GetPreviewCharacterList();
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, previewCharacterList);
		}
	}

	protected override void OnSetData()
	{
		ActivityDataBase = ActivityBaseData as ActivityNewcomerJourneyData;
	}

	private NewcomerJourneyTabItem CreateTabItem()
	{
		NewcomerJourneyTabItem newcomerJourneyTabItem = new NewcomerJourneyTabItem();
		newcomerJourneyTabItem.SetActivityData(ActivityDataBase);
		newcomerJourneyTabItem.SetBtnClickCallback(OnClickTab);
		return newcomerJourneyTabItem;
	}

	private void OnClickTab(AdventureTaskChapterV2 chapterConfig, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SelectChapterConfig = chapterConfig;
		TabLayout?.GetGenericLayout()?.SelectGridProxy(gridIndex);
		RefreshSelectChapterView(isPlayTurnAnimation: true);
	}

	private NewcomerJourneyTaskItem CreateTaskItem()
	{
		NewcomerJourneyTaskItem newcomerJourneyTaskItem = new NewcomerJourneyTaskItem();
		newcomerJourneyTaskItem.SetActivityData(ActivityDataBase);
		return newcomerJourneyTaskItem;
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem data) =>
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				if (ActivityDataBase == null || !SelectChapterConfig.HasValue)
				{
					return false;
				}
				AdventureTaskChapterV2 value = SelectChapterConfig.Value;
				int id = value.Id;
				return ActivityDataBase.GetChapterRewardHasGet(id);
			}
		};
	}

	private void RefreshGetCharacterView()
	{
		bool characterHasGet = ActivityDataBase.GetCharacterHasGet();
		bool canGetCharacter = ActivityDataBase.GetCanGetCharacter();
		GetItem(24).SetUIActive(canGetCharacter);
		GetItem(13).SetUIActive(canGetCharacter);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(canGetCharacter);
		}
		GetItem(23).SetUIActive(!characterHasGet && !canGetCharacter);
		GetItem(20).SetUIActive(characterHasGet);
		SetRewardBgTexture();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(ActivityDataBase.Id);
		if (activityConfig.HasValue)
		{
			UUIText? text = GetText(17);
			Activity value = activityConfig.Value;
			text.ShowTextNew(value.Name);
		}
		SetLogoTexture();
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "NewPlayer_Adventure_001");
		LguiUtil.Instance.SetLocalTextNew(GetText(12), "NewPlayer_Adventure_002");
		RefreshGetCharacterView();
	}

	private void SetLogoTexture()
	{
		UUITexture texture = GetTexture(19);
		if (texture != null)
		{
			string resourceId = (((PlayerInfoModel.Instance?.GetPlayerGender() ?? EPlayerGender.None) == EPlayerGender.Male) ? "T_NewcomerLogoMale" : "T_NewcomerLogoFemale");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetTextureByPath(resourcePath, texture);
			}
		}
	}

	private void SetRewardBgTexture()
	{
		UUITexture texture = GetTexture(21);
		if (texture != null)
		{
			string resourceId = (ActivityDataBase.GetCanGetCharacter() ? "T_RewardTipBgReward" : "T_RewardTipBgNor");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetTextureByPath(resourcePath, texture);
			}
		}
	}

	private int GetInitSelectIndex()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		List<AdventureTaskChapterV2> chapterList = ActivityDataBase.GetChapterList();
		int num = -1;
		AdventureTaskChapterV2 val;
		for (int i = 0; i < chapterList.Count; i++)
		{
			ActivityNewcomerJourneyData? activityDataBase = ActivityDataBase;
			val = chapterList[i];
			if (activityDataBase.GetChapterIsLock(val.Id))
			{
				break;
			}
			ActivityNewcomerJourneyData? activityDataBase2 = ActivityDataBase;
			val = chapterList[i];
			if (activityDataBase2.GetChapterHasReward(val.Id))
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			num = 0;
			AdventureTaskChapterV2 val2 = chapterList[chapterList.Count - 1];
			bool chapterTaskAllComplete = ActivityDataBase.GetChapterTaskAllComplete(val2.Id);
			for (int j = 0; j < chapterList.Count; j++)
			{
				if (chapterTaskAllComplete)
				{
					ActivityNewcomerJourneyData? activityDataBase3 = ActivityDataBase;
					val = chapterList[j];
					if (!activityDataBase3.GetChapterTaskAllComplete(val.Id))
					{
						num = j;
						break;
					}
				}
				if (!chapterTaskAllComplete)
				{
					ActivityNewcomerJourneyData? activityDataBase4 = ActivityDataBase;
					val = chapterList[j];
					if (!activityDataBase4.GetChapterIsLock(val.Id))
					{
						num = j;
					}
				}
			}
		}
		return num;
	}

	private void RefreshSelectChapterView(bool isPlayTurnAnimation)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if (!SelectChapterConfig.HasValue)
		{
			return;
		}
		AdventureTaskChapterV2 value = SelectChapterConfig.Value;
		int id = value.Id;
		List<TItem> chapterRewardList = ActivityDataBase.GetChapterRewardList(id);
		RewardLayout.RefreshByData(chapterRewardList);
		bool chapterIsLock = ActivityDataBase.GetChapterIsLock(id);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().SetUIActive(!chapterIsLock);
		GetItem(15).SetUIActive(chapterIsLock);
		((UUIItem)GetText(6)).SetUIActive(!chapterIsLock);
		if (chapterIsLock)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(16);
			value = SelectChapterConfig.Value;
			instance.SetLocalTextNew(text, value.LockedDesc);
			GetItem(9).SetUIActive(true);
			GetItem(22).SetUIActive(false);
			SetButtonUiActive(10, value: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "NewPlayer_Adventure_004");
			return;
		}
		List<NewcomerJourneyTaskData> chapterTaskList = ActivityDataBase.GetChapterTaskList(id);
		TaskLayout.RefreshByData(chapterTaskList, isPlayTurnAnimation ? ((Action)(() =>
		{
			TaskLayout?.PlayTurnAnimation();
		})) : null);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(5);
		value = SelectChapterConfig.Value;
		instance2.SetLocalTextNew(text2, value.ChapterTitle);
		int chapterCompleteNum = ActivityDataBase.GetChapterCompleteNum(id);
		value = SelectChapterConfig.Value;
		int rewardUnlockCount = value.RewardUnlockCount;
		GetText(6).SetText($"{chapterCompleteNum}/{rewardUnlockCount}", true);
		GetItem(9).SetUIActive(chapterCompleteNum < rewardUnlockCount);
		bool chapterCanGetReward = ActivityDataBase.GetChapterCanGetReward(id);
		SetButtonUiActive(10, chapterCanGetReward);
		bool chapterRewardHasGet = ActivityDataBase.GetChapterRewardHasGet(id);
		GetItem(22).SetUIActive(chapterRewardHasGet);
	}

	protected override void OnSequenceStart(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			TaskLayout?.PlayTurnAnimation();
		}
	}

	protected override void OnRefreshView()
	{
		List<AdventureTaskChapterV2> chapterList = ActivityDataBase.GetChapterList();
		TabLayout.RefreshByData(chapterList, () =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num;
			if (!SelectChapterConfig.HasValue)
			{
				num = -1;
			}
			else
			{
				AdventureTaskChapterV2 value = SelectChapterConfig.Value;
				num = value.Sort - 1;
			}
			int num2 = num;
			if (num2 < 0)
			{
				num2 = GetInitSelectIndex();
			}
			if (IsSendGetReward)
			{
				num2 = ActivityDataBase.GetLastUnLockChapterIndex() - 1;
				num2 = ((num2 >= 0) ? num2 : 0);
				IsSendGetReward = false;
			}
			SelectChapterConfig = chapterList[num2];
			TabLayout.LateScrollToLeft(num2);
			TabLayout.SelectGridProxy(num2);
			RefreshSelectChapterView(isPlayTurnAnimation: false);
			RefreshGetCharacterView();
		});
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityBaseData.Id);
	}

	protected override void OnTimer(float gap)
	{
		if (ActivityBaseData != null)
		{
			(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData);
			bool item = timeVisibleAndRemainTime.Item1;
			string item2 = timeVisibleAndRemainTime.Item2;
			UUIText text = GetText(18);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(item);
				text.SetText(item2, true);
			}
		}
	}
}
