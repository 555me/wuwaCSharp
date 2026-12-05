using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class WheelTowerTotalScoreSharePanel : UiPanelBase
{
	private enum EComponents
	{
		BgItem,
		TextSeasonTitle,
		SeasonTexture,
		TextureScoreLevel,
		TextScore,
		TextBossTurn,
		TextBossProgress,
		ScrollViewTeam,
		ScrollViewTeamItem,
		TeamNum
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSeasonBgItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerTotalScoreSharePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerTotalScoreSharePanel wheelTowerTotalScoreSharePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(WheelTowerModel.Instance.ActivityData.SeasonId);
				object obj;
				if (!seasonConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					NewTowerSeason valueOrDefault = seasonConfig.GetValueOrDefault();
					obj = valueOrDefault.BossBgPrefab;
				}
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					wheelTowerTotalScoreSharePanel.SeasonBgItem = new WheelTowerSeasonBgItem();
					UniTask val2 = wheelTowerTotalScoreSharePanel.SeasonBgItem.CreateThenShowByPathAsync(text, wheelTowerTotalScoreSharePanel.GetItem(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSeasonBgItem_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				}
				goto end_IL_000e;
				IL_00c9:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerTotalScoreSharePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerTotalScoreSharePanel wheelTowerTotalScoreSharePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerTotalScoreSharePanel.TeamScrollLayout = new GenericLayout<WheelTowerShareTeamItem, TeamChallengeInfo>(wheelTowerTotalScoreSharePanel.GetLayoutBase(7), wheelTowerTotalScoreSharePanel.CreateTeamItem);
					UniTask val = wheelTowerTotalScoreSharePanel.LoadSeasonBgItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private int SHARE_TEAM_MAX_NUM = 5;

	public GenericLayout<WheelTowerShareTeamItem, TeamChallengeInfo> TeamScrollLayout;

	private WheelTowerSeasonBgItem SeasonBgItem;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private WheelTowerShareTeamItem CreateTeamItem()
	{
		return new WheelTowerShareTeamItem();
	}

	[AsyncStateMachine(typeof(_003CLoadSeasonBgItem_003Ed__7))]
	private UniTask LoadSeasonBgItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSeasonBgItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSeasonBgItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		SeasonBgItem?.GetSequencePlayer().PlaySequence("Start");
		int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
		(int, int) bossProgress = WheelTowerModel.Instance.GetBossProgress(maxChallengeRound);
		int item = bossProgress.Item1;
		int item2 = bossProgress.Item2;
		MonsterInfoPreview bossInfoByRound = WheelTowerModel.Instance.GetBossInfoByRound(maxChallengeRound);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "Share_NewTowerTotal_1002", new _003C_003Ez__ReadOnlySingleElementList<object>(bossInfoByRound.Round));
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Share_NewTowerTotal_1003", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { item, item2 }));
		int totalScore = WheelTowerModel.Instance.GetTotalScore();
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(totalScore.ToString(), true);
		}
		RepeatedField<TeamChallengeInfo> teamChallengeInfos = WheelTowerModel.Instance.GetCurrentLevelRecord().TeamChallengeInfos;
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "Share_NewTowerTotal_1001", new _003C_003Ez__ReadOnlySingleElementList<object>(teamChallengeInfos.Count.ToString()));
		List<TeamChallengeInfo> list = new List<TeamChallengeInfo>(SHARE_TEAM_MAX_NUM);
		foreach (TeamChallengeInfo item3 in teamChallengeInfos)
		{
			int num = list.Count;
			while (num > 0 && list[num - 1].TeamScore < item3.TeamScore)
			{
				num--;
			}
			if (num < SHARE_TEAM_MAX_NUM)
			{
				list.Insert(num, item3);
				if (list.Count > SHARE_TEAM_MAX_NUM)
				{
					list.RemoveAt(SHARE_TEAM_MAX_NUM);
				}
			}
		}
		TeamScrollLayout?.RefreshByData(list);
		int seasonId = WheelTowerModel.Instance.ActivityData.SeasonId;
		if (seasonId != 0)
		{
			Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(seasonId);
			NewTowerSeason value = seasonConfig.Value;
			SetTextureByPath(value.VersionIconMain, GetTexture(2));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = seasonConfig.Value;
			instance.SetLocalTextNew(text2, value.Name);
		}
		EScoreLevel totalScoreLevel = WheelTowerModel.Instance.GetTotalScoreLevel(totalScore);
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById((int)totalScoreLevel);
		NewTowerScoreLevel value2 = scoreLevelConfigById.Value;
		SetTextureByPath(value2.Icon, GetTexture(3));
	}

	protected override void OnFinishShow()
	{
		SeasonBgItem?.StopAllTweenAndSpine();
	}

	public AActor GetBlurOverrideActor()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		return (((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur).OverrideItem;
	}
}
