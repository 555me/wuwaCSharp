using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsActivityView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardItem = 2;

		public const int FunctionItem = 3;

		public const int ActivityInternalRewardItem = 4;

		public const int ActivityRewardItem = 5;

		public const int SpineActor = 6;

		public const int PanelInfo = 7;

		public const int PanelMatchState = 8;

		public const int MatchStateBgTexture = 9;

		public const int GroupMatchNameText = 10;

		public const int LegMatchNameText = 11;

		public const int NoBetSprite = 12;

		public const int DangoTexture = 13;

		public const int BetStateText = 14;

		public const int NoOneItem = 15;

		public const int RankItem = 16;

		public const int RankArtText = 17;

		public const int MatchStateText = 18;

		public const int PanelWinner = 19;

		public const int WinnerText = 20;

		public const int WinnerDangoTexture = 21;

		public const int PanelRoleWinner = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsActivityView racingBetsActivityView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					racingBetsActivityView.TitleItem = new ActivityTitleTypeA();
					val2 = racingBetsActivityView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsActivityView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021b;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0297;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0199:
					val.GetResult();
					racingBetsActivityView.FunctionalItem = new ActivityFunctionalTypeA(racingBetsActivityView.ActivityBaseData);
					val2 = racingBetsActivityView.FunctionalItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsActivityView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_021b;
					IL_00a1:
					val.GetResult();
					racingBetsActivityView.DescriptionItem = new ActivityDescriptionTypeA();
					val2 = racingBetsActivityView.DescriptionItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsActivityView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_011d;
					IL_0297:
					val.GetResult();
					racingBetsActivityView.ActivityRewardItem = new ActivityButtonItem();
					val2 = racingBetsActivityView.ActivityRewardItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsActivityView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_011d:
					val.GetResult();
					racingBetsActivityView.RewardListItem = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = racingBetsActivityView.RewardListItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsActivityView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0199;
					IL_021b:
					val.GetResult();
					racingBetsActivityView.ActivityInternalRewardItem = new ActivityButtonItem();
					val2 = racingBetsActivityView.ActivityInternalRewardItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsActivityView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0297;
				}
				val.GetResult();
				racingBetsActivityView.WinnerSequencePlayer = new LevelSequencePlayer(racingBetsActivityView.GetItem(22));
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

	private RacingBetsSeasonData? RacingBetSeasonData;

	private ActivityTitleTypeA? TitleItem;

	private ActivityDescriptionTypeA? DescriptionItem;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListItem;

	private ActivityFunctionalTypeA? FunctionalItem;

	private ActivityButtonItem? ActivityInternalRewardItem;

	private ActivityButtonItem? ActivityRewardItem;

	private LevelSequencePlayer? WinnerSequencePlayer;

	private bool HasPlayedWinSequence;

	protected override void OnSetData()
	{
		RacingBetSeasonData = ActivityBaseData as RacingBetsSeasonData;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsPlayerInfoUpdate, (Action)RefreshPlayerBetInfo);
		EventSystem.Instance.Add(EEventName.OnRacingBetsRewardRefresh, (Action)RefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsPlayerInfoUpdate, (Action)RefreshPlayerBetInfo);
		EventSystem.Instance.Remove(EEventName.OnRacingBetsRewardRefresh, (Action)RefreshRedDot);
	}

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIArtText));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = RacingBetSeasonData.LocalConfig;
		if (!localConfig.HasValue)
		{
			return;
		}
		TitleItem.SetActivityBaseData(RacingBetSeasonData);
		TitleItem.SetTitleByText(RacingBetSeasonData.GetTitle());
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleItem.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleItem.SetSubTitleByTextId(descTheme);
			value = localConfig.Value;
			string descThemeIcon = value.DescThemeIcon;
			if (!string.IsNullOrEmpty(descThemeIcon))
			{
				TitleItem.SetSubTitleIconByPath(descThemeIcon);
			}
		}
		ActivityDescriptionTypeA? descriptionItem = DescriptionItem;
		value = localConfig.Value;
		descriptionItem.SetContentByTextId(value.Desc);
		List<TItem> previewReward = RacingBetSeasonData.GetPreviewReward();
		RewardListItem.SetTitleByTextId("CollectActivity_reward");
		RewardListItem.InitGridLayout(RewardListItem.InitCommonGridItem);
		RewardListItem.RefreshItemLayout(previewReward);
		FunctionalItem.FunctionButton.SetFunction(FunctionExecute);
		ActivityInternalRewardItem.BindRedDot(ERedDotName.RedDotRacingBetsActivityInternalReward);
		ActivityInternalRewardItem.SetFunction(OnClickActivityInternalRewardItem);
		ActivityRewardItem.BindRedDot(ERedDotName.RedDotRacingBetsActivityReward);
		ActivityRewardItem.SetFunction(OnClickActivityRewardItem);
	}

	protected override void OnBeforeShow()
	{
		GetSpine(6).SetAnimation(0, "start", false).AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? _) =>
		{
			GetSpine(6).SetAnimation(0, "idle", true);
		}));
	}

	protected override void OnBeforeHide()
	{
		GetSpine(6).ClearTracks();
	}

	protected override void OnRefreshView()
	{
		bool flag = RacingBetSeasonData.IsUnLock();
		FunctionalItem.SetPanelConditionVisible(!flag);
		RefreshActivityTimerText();
		if (!flag)
		{
			FunctionalItem.SetPerformanceConditionLock(RacingBetSeasonData.ConditionGroupId, RacingBetSeasonData.Id);
		}
		FunctionalItem.FunctionButton.SetUiActive(flag);
		FunctionalItem.FunctionButton.SetRedDotVisible(RacingBetSeasonData.RedPointShowState);
		RefreshPanelInfo();
	}

	protected override void OnTimer(float gap)
	{
		RefreshActivityTimerText();
		RefreshPanelInfo();
	}

	private void RefreshActivityTimerText()
	{
		string item = GetTimeVisibleAndRemainTime().Item2;
		TitleItem.SetTimeTextByText(item);
	}

	private void RefreshRedDot()
	{
		FunctionalItem.FunctionButton.SetRedDotVisible(RacingBetSeasonData.RedPointShowState);
	}

	private void RefreshPlayerBetInfo()
	{
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			if (RacingBetSeasonData.GetIfFirstOpen())
			{
				ActivityController.Instance.RequestReadActivity(RacingBetSeasonData);
			}
			if (!RacingBetSeasonData.GetPreGuideQuestFinishState())
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, RacingBetSeasonData.GetUnFinishPreGuideQuestId());
			}
			RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
			InstanceDungeonController instance = InstanceDungeonController.Instance;
			RacingBetsSeason seasonConfig = racingBetsSeasonData.GetSeasonConfig();
			int dungeonInstanceId = seasonConfig.DungeonInstanceId;
			List<int> roleIds = new List<int> { RoleModel.Instance.GetCurSelectMainRoleId().Value };
			seasonConfig = racingBetsSeasonData.GetSeasonConfig();
			UniTaskExtensions.Forget<bool>(instance.PrewarTeamFightRequest(dungeonInstanceId, roleIds, seasonConfig.DungeonEntranceId));
			RacingBetsModel.Instance.SetIsFromActivityOpenDungeon();
		});
	}

	private void OnClickActivityRewardItem()
	{
		RacingBetsGroupRewardData groupRewardData = RacingBetSeasonData.GetGroupRewardData(ERacingBetsRewardType.BetsCount);
		RacingBetsGroupRewardData groupRewardData2 = RacingBetSeasonData.GetGroupRewardData(ERacingBetsRewardType.DailyEarn);
		UiManager.Instance.OpenView(EUiViewName.RacingBetsActivityRewardView, new List<RacingBetsGroupRewardData> { groupRewardData, groupRewardData2 });
	}

	private void OnClickActivityInternalRewardItem()
	{
		RacingBetsGroupRewardData groupRewardData = RacingBetSeasonData.GetGroupRewardData(ERacingBetsRewardType.DailyGameEarn);
		UiManager.Instance.OpenView(EUiViewName.RacingBetsRewardView, new List<RacingBetsGroupRewardData> { groupRewardData });
	}

	private void RefreshPanelInfo()
	{
		RacingBetsLegMatchData curLegMatchData = RacingBetSeasonData.GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return;
		}
		if (RacingBetsModel.Instance.IsFinalLegMatch(curLegMatchData.Id) && curLegMatchData.IsLegMatchFinished())
		{
			GetItem(19).SetUIActive(true);
			GetItem(8).SetUIActive(false);
			RefreshWinnerInfo(curLegMatchData);
			return;
		}
		GetItem(19).SetUIActive(false);
		GetItem(8).SetUIActive(true);
		RacingBetsLegMatchData legMatchDataForMatchStateText = RacingBetSeasonData.GetLegMatchDataForMatchStateText();
		if (legMatchDataForMatchStateText != null)
		{
			RefreshMatchStateInfo(legMatchDataForMatchStateText);
		}
	}

	private void RefreshWinnerInfo(RacingBetsLegMatchData legMatchData)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		int championDangoId = legMatchData.GetChampionDangoId();
		Nullable val = DangoConfig.Instance?.GetDangoById(championDangoId);
		if (val.HasValue)
		{
			Dango value = val.Value;
			SetTextureByPath(value.Icon, GetTexture(21));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(20);
			value = val.Value;
			instance.SetLocalTextNew(text, "DangoFinalChampionName", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(value.Name)));
			if (!HasPlayedWinSequence)
			{
				HasPlayedWinSequence = true;
				WinnerSequencePlayer.PlaySequencePurely("Win");
			}
		}
	}

	private void RefreshMatchStateInfo(RacingBetsLegMatchData legMatchData)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		RacingBetsGroupMatchData parentGroupMatchData = legMatchData.ParentGroupMatchData;
		IReadOnlyList<RacingBetsMatch>? matchTableConfigBySeasonId = RacingBetsConfig.Instance.GetMatchTableConfigBySeasonId(racingBetsSeasonData.Id);
		Nullable val = null;
		foreach (RacingBetsMatch item in matchTableConfigBySeasonId)
		{
			RacingBetsMatch current = item;
			int[] groupMatchListArray = current.GetGroupMatchListArray();
			bool flag = false;
			if (groupMatchListArray != null)
			{
				int[] array = groupMatchListArray;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == parentGroupMatchData.Id)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				val = current;
				break;
			}
		}
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "赌马赛程|RacingBetsMatch未找到比赛配置", new ReadOnlySpan<(string, object)>(("legMatchDataId", (object)legMatchData.Id)));
			return;
		}
		UUIText? text = GetText(10);
		RacingBetsMatch value = val.Value;
		text.ShowTextNew(value.Name);
		GetText(11).ShowTextNew(legMatchData.ShortName);
		ERacingBetsLegMatchState legMatchState = legMatchData.GetLegMatchState();
		bool flag2 = RacingBetsModel.Instance.IsFinalLegMatch(legMatchData.Id);
		bool flag3 = legMatchState == ERacingBetsLegMatchState.EndOfMatch;
		int betDangoId = legMatchData.BetDangoId;
		bool flag4 = legMatchData.BetDangoId != 0;
		string resourceId = (flag4 ? "T_RaceBannerBlue" : "T_RaceBannerGreen");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(9));
		Dango value2;
		if (flag4)
		{
			Nullable dangoById = DangoConfig.Instance.GetDangoById(betDangoId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(14);
			value2 = dangoById.Value;
			instance.SetLocalTextNew(text2, "Dango_MainPage_BetStatus_Bet", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(value2.Name)));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "Dango_MainPage_BetStatus_NotBet");
		}
		if (flag3)
		{
			int championDangoId = legMatchData.GetChampionDangoId();
			Nullable dangoById2 = DangoConfig.Instance.GetDangoById(championDangoId);
			if (flag4)
			{
				Nullable dangoById3 = DangoConfig.Instance.GetDangoById(betDangoId);
				value2 = dangoById3.Value;
				SetTextureByPath(value2.Icon, GetTexture(13));
				bool flag5 = betDangoId == championDangoId;
				if (!flag5)
				{
					GetArtText(17).SetText(legMatchData.GetBetDangoRank().ToString());
				}
				GetItem(16).SetUIActive(!flag5);
				GetItem(15).SetUIActive(flag5);
			}
			else
			{
				value2 = dangoById2.Value;
				SetTextureByPath(value2.Icon, GetTexture(13));
				GetItem(15).SetUIActive(true);
				GetItem(16).SetUIActive(false);
			}
			((UUIItem)GetSprite(12)).SetUIActive(false);
			((UUIItem)GetTexture(13)).SetUIActive(true);
		}
		else
		{
			if (flag4)
			{
				Nullable dangoById4 = DangoConfig.Instance.GetDangoById(betDangoId);
				value2 = dangoById4.Value;
				SetTextureByPath(value2.Icon, GetTexture(13));
			}
			GetItem(15).SetUIActive(false);
			GetItem(16).SetUIActive(false);
			((UUIItem)GetTexture(13)).SetUIActive(flag4);
			((UUIItem)GetSprite(12)).SetUIActive(!flag4);
		}
		GetText(18).SetText(RacingBetSeasonData.GetMatchStateDisplayTextForLeg(legMatchData), true);
		((UUIItem)GetText(11)).SetUIActive(!flag2);
	}
}
