using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorChoseLevelView : UiTickViewBase
{
	private class EComponents
	{
		public const int RoleATexture = 0;

		public const int RoleBTexture = 1;

		public const int CaptionItem = 2;

		public const int LevelScrollView = 3;

		public const int LevelItem = 4;

		public const int RewardBtn = 5;

		public const int RewardText = 6;

		public const int TimeText = 7;

		public const int RewardRedDotItem = 8;

		public const int LevelText = 9;

		public const int LevelTexture = 10;

		public const int LockItem = 11;

		public const int LockToUnlockTimeText = 12;

		public const int DetailItem = 13;

		public const int LevelFlagLayout = 14;

		public const int LevelFlagItem = 15;

		public const int LevelRankItem = 16;

		public const int LevelRankSprite = 17;

		public const int LevelTimeItem = 18;

		public const int LevelTimeText = 19;

		public const int LevelEmptyItem = 20;

		public const int StartBtn = 21;

		public const int MatchItem = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorChoseLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorChoseLevelView multiMotorChoseLevelView = _003C_003E4__this;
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
						goto IL_0120;
					}
					multiMotorChoseLevelView.CaptionItem = new PopupCaptionItem();
					val2 = multiMotorChoseLevelView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)multiMotorChoseLevelView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				multiMotorChoseLevelView.CaptionItem.SetCloseCallBack(multiMotorChoseLevelView.OnClickCloseBtn);
				multiMotorChoseLevelView.MatchingCountDownItem = new InstanceDungeonMatchingCountDown();
				val2 = multiMotorChoseLevelView.MatchingCountDownItem.CreateByResourceIdAsync("UiItem_OnlineApplyUILayer_Prefab", multiMotorChoseLevelView.GetItem(2));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_0120;
				IL_0120:
				val.GetResult();
				UUIItem? originalItem = multiMotorChoseLevelView.MatchingCountDownItem.GetOriginalItem();
				if (originalItem != null)
				{
					originalItem.SetAnchorOffsetY(-98f);
				}
				multiMotorChoseLevelView.MatchingCountDownItem.SetUiActive(visibility: false);
				multiMotorChoseLevelView.LevelScrollView = new GenericScrollViewNew<MultiMotorChoseLevelItem, int>(multiMotorChoseLevelView.GetScrollViewWithScrollbar(3), multiMotorChoseLevelView.InitLevelItem);
				multiMotorChoseLevelView.DifficultyLayout = new GenericLayout<MultiMotorLevelDifficultyItem, bool>((UUILayoutBase)(object)multiMotorChoseLevelView.GetHorizontalLayout(14), multiMotorChoseLevelView.InitDifficultyItem);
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

	private const int REFRESH_TIME = 500;

	private const int MATCHING_ITEM_OFFSET = -98;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<MultiMotorChoseLevelItem, int>? LevelScrollView;

	private GenericLayout<MultiMotorLevelDifficultyItem, bool>? DifficultyLayout;

	private InstanceDungeonMatchingCountDown? MatchingCountDownItem;

	private int CurrentLevel;

	private UUIExtendToggle? CurrentSelectToggle;

	private float RefreshTimeAccum;

	public MultiMotorChoseLevelView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickRewardBtn));
		num++;
		span2[num] = (21, new Action(OnClickStartBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Add(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Remove(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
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
		RefreshLevelScrollView();
		RefreshRoleTexture();
		RefreshTimeText();
		RefreshRewardText();
	}

	protected override void OnBeforeShow()
	{
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Default)
		{
			MatchingCountDownItem?.PlayAnimation("Close");
			MatchingCountDownItem?.SetUiActive(visibility: false);
		}
		RefreshRewardRedDot();
	}

	protected override void OnAfterShow()
	{
		MatchingCountDownItem.BindOnClickBtnCancelMatching(() =>
		{
			InstanceDungeonEntranceController.Instance.CancelMatchRequest();
		});
		MatchingCountDownItem.BindOnAfterCloseAnimation((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetMatchingItemActive(isShow: false);
			}
		});
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			SetMatchingItemActive(isShow: true);
			MatchingCountDownItem?.PlayAnimation("Start");
			MatchingCountDownItem.StartTimer();
		}
		else
		{
			SetMatchingItemActive(isShow: false);
		}
	}

	private void RefreshLevelScrollView()
	{
		List<int> allLevels = MultiMotorModel.Instance.GetCurrentOpenActivityAllLevel();
		LevelScrollView?.RefreshByData(allLevels, () =>
		{
			MultiMotorData activityData = MultiMotorModel.Instance.ActivityData;
			int index = 0;
			for (int i = 0; i < allLevels.Count; i++)
			{
				int num = allLevels[i];
				if (!MultiMotorModel.Instance.GetLevelUnLock(num))
				{
					break;
				}
				MultiMotorLevelData value = null;
				activityData?.LevelDataMap.TryGetValue(num, out value);
				if (value == null || !value.IsFinish)
				{
					index = i;
					break;
				}
				index = i;
			}
			(LevelScrollView?.GetScrollItemByIndex(index))?.SelectToggle();
		});
	}

	private void RefreshRoleTexture()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		string resourceId = (flag ? "T_LevelSelectBgFemale" : "T_LevelSelectBgMale");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(0));
		string resourceId2 = (flag ? "T_RoleFemale" : "T_RoleMale");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
		SetTextureByPath(resourcePath2, GetTexture(1));
	}

	private void RefreshRewardRedDot()
	{
		MultiMotorData activityData = MultiMotorModel.Instance.ActivityData;
		GetItem(8).SetUIActive(activityData?.HasAnyRewardRedDot ?? false);
	}

	private void RefreshRewardText()
	{
		Dictionary<int, MultiMotorTaskData> dictionary = MultiMotorModel.Instance.ActivityData?.TaskDataMap;
		int num = 0;
		int num2 = 0;
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, MultiMotorTaskData> item in dictionary)
			{
				num++;
				if (item.Value.IsReceived)
				{
					num2++;
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "MultRacing_RewardTitle", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num2.ToString(),
			num.ToString()
		}));
	}

	protected override void OnTick(float delta)
	{
		if (RefreshTimeAccum > 500f)
		{
			RefreshTimeText();
			RefreshLockToUnlockTimeText();
			RefreshTimeAccum = 0f;
		}
		RefreshTimeAccum += delta;
	}

	private void RefreshTimeText()
	{
		MultiMotorData activityData = MultiMotorModel.Instance.ActivityData;
		if (activityData != null)
		{
			bool uIActive = activityData.CheckIfInLimitTime();
			((UUIItem)GetText(7)).SetUIActive(uIActive);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityData.EndShowTime, localTextNew);
			GetText(7).SetText(remainTimeText ?? "", true);
		}
	}

	private void RefreshLevelInfo()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentLevel <= 0)
		{
			return;
		}
		Nullable motorMultiParkourLevelById = MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(CurrentLevel);
		if (!motorMultiParkourLevelById.HasValue)
		{
			return;
		}
		OnlineMotorLevel value;
		if (MultiMotorModel.Instance.GetLevelUnLock(CurrentLevel))
		{
			SetLockState(isLock: false);
			value = motorMultiParkourLevelById.Value;
			SetTextureByPath(value.LevelTexture, GetTexture(10));
			RefreshFinishedInfo();
		}
		else
		{
			SetLockState(isLock: true);
			ShowFinishState(isFinish: false);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(9);
		value = motorMultiParkourLevelById.Value;
		instance.SetLocalTextNew(text, value.Name);
		List<bool> list = new List<bool>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = motorMultiParkourLevelById.Value;
			if (num2 >= value.Difficulty)
			{
				break;
			}
			list.Add(item: true);
			num++;
		}
		DifficultyLayout?.RefreshByData(list);
	}

	private void SetLockState(bool isLock)
	{
		((UUIItem)GetTexture(10)).SetUIActive(!isLock);
		GetItem(13).SetUIActive(!isLock);
		GetItem(11).SetUIActive(isLock);
		((UUIItem)GetText(12)).SetUIActive(isLock);
		if (isLock)
		{
			RefreshLockToUnlockTimeText();
		}
	}

	private void RefreshLockToUnlockTimeText()
	{
		if (CurrentLevel <= 0)
		{
			return;
		}
		MultiMotorLevelData value = null;
		MultiMotorModel.Instance.ActivityData?.LevelDataMap.TryGetValue(CurrentLevel, out value);
		long num = value?.UnlockTime ?? 0;
		UUIText text = GetText(12);
		if (num == 0L)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num2 = (double)num - serverTime;
		if (num2 <= 0.0)
		{
			if (!MultiMotorModel.Instance.GetLevelUnLock(CurrentLevel))
			{
				LguiUtil.Instance.SetLocalTextNew(text, "MultiMotor_Unlock_Tips");
			}
			else if (GetItem(11).IsUIActiveSelf())
			{
				RefreshLevelInfo();
				RefreshLevelScrollView();
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MultRacing_UnlockInfo", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.GetRemainTimeDataFormat8(num2).CountDownText));
		}
	}

	private void RefreshFinishedInfo()
	{
		MultiMotorData activityData = MultiMotorModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		activityData.LevelDataMap.TryGetValue(CurrentLevel, out MultiMotorLevelData value);
		if (value == null)
		{
			ShowFinishState(isFinish: false);
			return;
		}
		GetItem(16).SetUIActive(value.BestRanking > 0);
		if (value.BestRanking > 0)
		{
			MultiMotorDefine.MultiMotorRankSprite.TryGetValue(value.BestRanking, out string value2);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value2);
			SetSpriteByPath(resourcePath, GetSprite(17), setSize: false);
		}
		GetItem(18).SetUIActive(value.BestRecordTime != 0);
		GetItem(20).SetUIActive(value.BestRecordTime == 0);
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5((double)value.BestRecordTime * TimeUtil.Instance.Millisecond);
		UUIText? text = GetText(19);
		if (text != null)
		{
			text.SetText(remainTimeDataFormat, true);
		}
	}

	private void ShowFinishState(bool isFinish)
	{
		GetItem(16).SetUIActive(isFinish);
		GetItem(18).SetUIActive(isFinish);
		GetItem(20).SetUIActive(!isFinish);
	}

	private MultiMotorChoseLevelItem InitLevelItem()
	{
		return new MultiMotorChoseLevelItem
		{
			OnClickToggleCallBack = OnClickLevelScrollView
		};
	}

	private MultiMotorLevelDifficultyItem InitDifficultyItem()
	{
		return new MultiMotorLevelDifficultyItem();
	}

	private void OnClickRewardBtn()
	{
		if (CurrentLevel <= 0)
		{
			return;
		}
		MultiMotorData activityData = MultiMotorModel.Instance.ActivityData;
		if (activityData != null)
		{
			activityData.LevelDataMap.TryGetValue(CurrentLevel, out MultiMotorLevelData value);
			if (value != null)
			{
				IMultiMotorParkourRewardViewData param = new IMultiMotorParkourRewardViewData
				{
					ActivityData = activityData,
					SelectLevelData = value
				};
				UiManager.Instance.OpenView(EUiViewName.MultiMotorRewardView, param);
			}
		}
	}

	private void OnClickStartBtn()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = GetInstanceId();
		if (instanceId == 0 || !OnlineController.Instance.ShowTipsWhenOnlineDisabled())
		{
			return;
		}
		Nullable motorMultiParkourLevelById = MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(CurrentLevel);
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		int id;
		if (!motorMultiParkourLevelById.HasValue)
		{
			id = 0;
		}
		else
		{
			OnlineMotorLevel valueOrDefault = motorMultiParkourLevelById.GetValueOrDefault();
			id = valueOrDefault.InstId;
		}
		Nullable config = instance.GetConfig(id);
		bool flag = true;
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault2 = config.GetValueOrDefault();
			obj = valueOrDefault2.GetSubPackageIdListArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		int[] array = (int[])obj;
		foreach (int subPackageId in array)
		{
			if (!SubPackageDownLoadModel.Instance.CheckSubPackageDownLoadBySubPackageId(subPackageId))
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			int currentTeamSize = OnlineModel.Instance.GetCurrentTeamSize();
			if (currentTeamSize <= 1)
			{
				InstanceDungeonEntranceController.Instance.StartMatchRequest(instanceId, inviteTeamWorld: false, checkSubpack: false);
			}
			else if (currentTeamSize < OnlineModel.Instance.TeamMaxSize)
			{
				InstanceDungeonEntranceController.Instance.StartMatchRequest(instanceId, inviteTeamWorld: true, checkSubpack: false);
				MatchingCountDownItem.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
			}
			else
			{
				BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
				InstanceDungeonModel.Instance.InstanceContinue = false;
				InstanceDungeonEntranceModel.Instance.SetMatchingId(instanceId);
				InstanceDungeonEntranceController.Instance.TeamChallengeRequest(instanceId, isInviteTeammate: true);
			}
		}
		else
		{
			InstanceDungeonEntranceController.Instance.StartMatchRequest(instanceId, inviteTeamWorld: false, checkSubpack: false);
			MatchingCountDownItem.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickLevelScrollView(int levelId, UUIExtendToggle toggle)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		CurrentLevel = levelId;
		if (toggle != CurrentSelectToggle)
		{
			UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
			if (currentSelectToggle == null || (int)currentSelectToggle.ToggleState != 2)
			{
				UUIExtendToggle? currentSelectToggle2 = CurrentSelectToggle;
				if (currentSelectToggle2 != null)
				{
					currentSelectToggle2.SetToggleState((EToggleState)0, false, false, false);
				}
			}
		}
		CurrentSelectToggle = toggle;
		RefreshLevelInfo();
	}

	private int GetInstanceId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorMultiParkourLevelById = MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(CurrentLevel);
		if (!motorMultiParkourLevelById.HasValue)
		{
			return 0;
		}
		OnlineMotorLevel valueOrDefault = motorMultiParkourLevelById.GetValueOrDefault();
		return valueOrDefault.InstId;
	}

	private void SetMatchingItemActive(bool isShow)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		GetItem(22).SetUIActive(isShow);
		bool flag = GameModeModel.Instance.IsMulti && !OnlineModel.Instance.GetIsMyTeam();
		((ULGUIBehaviour)GetButton(21)).RootUIComp.Get().SetUIActive(!isShow && !flag);
	}

	private void OnMatchingChange()
	{
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.MatchConfirm:
			MatchingCountDownItem?.PlayAnimation("Finish");
			UiManager.Instance.OpenView(EUiViewName.OnlineInstanceMatchTips);
			break;
		case EInstanceMatchState.Default:
			MatchingCountDownItem?.PlayAnimation("Close");
			break;
		case EInstanceMatchState.Matching:
			ScrollingTipsController.Instance.ShowTipsById("MatchingOtherCancel");
			MatchingCountDownItem?.PlayAnimation("Start");
			SetMatchingItemActive(isShow: true);
			BeginMatching();
			break;
		case EInstanceMatchState.ConfirmToReady:
			SetMatchingItemActive(isShow: false);
			BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
			if (UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonMonsterPreView))
			{
				UiManager.Instance.CloseView(EUiViewName.InstanceDungeonMonsterPreView);
			}
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.GetMatchingId(), isMulti: true);
			EventSystem.Instance.Emit(EEventName.OnEnterTeam);
			break;
		case EInstanceMatchState.Waiting:
			break;
		}
	}

	private void OnMatchingBegin()
	{
		SetMatchingItemActive(isShow: true);
		MatchingCountDownItem?.PlayAnimation("Start");
		MatchingCountDownItem?.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		BeginMatching();
	}

	private void BeginMatching()
	{
		MatchingCountDownItem.SetMatchingTime(0);
		MatchingCountDownItem.StartTimer();
	}
}
