using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiViewCameraBehavior
{
	private class EComponent
	{
		public const int RaycastButton = 0;

		public const int CloseButton = 1;

		public const int CurrencyItem = 2;

		public const int TimeDescText = 3;

		public const int RemainTimeText = 4;

		public const int ActivityInternalRewardButton = 5;

		public const int ActivityRewardButton = 6;

		public const int BettingHistoryButton = 7;

		public const int RankButton = 8;

		public const int FirstLegMatchItem = 9;

		public const int SecondLegMatchItem = 10;

		public const int ScheduleButton = 11;

		public const int ResultPanel = 12;

		public const int TimeText = 13;

		public const int ResultTitle = 14;

		public const int ResultLayout = 15;

		public const int ReplayButton = 16;

		public const int BroadcastItem = 17;

		public const int TipsText = 18;

		public const int BetPanel = 19;

		public const int BetInfoItem = 20;

		public const int BetDangoNameText = 21;

		public const int DangoTexture = 22;

		public const int BetCostItem = 23;

		public const int BetOddsText = 24;

		public const int BetEmptyItem = 25;

		public const int BetButton = 26;

		public const int NormalResultPanel = 27;

		public const int ChampionResultPanel = 28;

		public const int ChampionRewardItem = 29;

		public const int ChampionDetailPanel = 30;

		public const int ChampionDangoName = 31;

		public const int MatchResultDetailButton = 32;

		public const int BetRewardItem = 33;

		public const int ViewPreviousResultButton = 34;

		public const int ToBetButton = 35;

		public const int ReplayChampionButton = 36;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitComponent_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					racingBetsMainView.FirstLegMatchItem = new RacingBetsLegMatchTabItem();
					list.Add(racingBetsMainView.FirstLegMatchItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(9)).GetOwner()));
					racingBetsMainView.SecondLegMatchItem = new RacingBetsLegMatchTabItem();
					list.Add(racingBetsMainView.SecondLegMatchItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(10)).GetOwner()));
					racingBetsMainView.MatchResultLayout = new GenericLayout<RacingBetsLegMatchResultItem, IRacingBetsLegMatchResultData>((UUILayoutBase)(object)racingBetsMainView.GetVerticalLayout(15), racingBetsMainView.ResultItemProxyCreate);
					racingBetsMainView.CommonCurrencyItem = new CommonCurrencyItem();
					list.Add(racingBetsMainView.CommonCurrencyItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(2)).GetOwner()));
					racingBetsMainView.BetsCostItem = new RacingBetsCostItem();
					list.Add(racingBetsMainView.BetsCostItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(23)).GetOwner()));
					racingBetsMainView.BetRewardItem = new RacingBetsCostItem();
					list.Add(racingBetsMainView.BetRewardItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(33)).GetOwner()));
					racingBetsMainView.ReplayButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.ReplayButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(16)).GetOwner()));
					racingBetsMainView.ReplayChampionButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.ReplayChampionButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(36)).GetOwner()));
					racingBetsMainView.BetButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.BetButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(26)).GetOwner()));
					racingBetsMainView.RankButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.RankButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(8)).GetOwner()));
					racingBetsMainView.HistoryButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.HistoryButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(7)).GetOwner()));
					racingBetsMainView.ScheduleButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.ScheduleButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(11)).GetOwner()));
					racingBetsMainView.ActivityInternalRewardButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.ActivityInternalRewardButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(5)).GetOwner()));
					racingBetsMainView.ActivityRewardButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.ActivityRewardButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(6)).GetOwner()));
					racingBetsMainView.ChampionRewardItem = new RacingBetsChampionRewardItem();
					list.Add(racingBetsMainView.ChampionRewardItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(29)).GetOwner()));
					racingBetsMainView.BroadcastItem = new RacingBetsDangoBroadcastItem();
					list.Add(racingBetsMainView.BroadcastItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(17)).GetOwner()));
					racingBetsMainView.ToBetButton = new RacingBetsButtonItem();
					list.Add(racingBetsMainView.ToBetButton.CreateThenShowByActorAsync(((UActorComponent)racingBetsMainView.GetItem(35)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponent_003Ed__37>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDangoActorList_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter<List<TsUiSceneDangoActor>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter<List<TsUiSceneDangoActor>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				if (racingBetsMainView.ActorShowType == ERacingBetsMainViewShowType.OneDango)
				{
					racingBetsMainView.DestroyBettingDangoActor();
					racingBetsMainView.BettingDangoActorDataList = new List<IRacingBetsDangoActorData>();
					IRacingBetsDangoActorData championDangoActorData = racingBetsMainView.ShowLegMatchData.GetChampionDangoActorData();
					racingBetsMainView.DestroyWinnerDangoActor();
					val = UiSceneManager.Instance.LoadDangoActorList(new List<IRacingBetsDangoActorData> { championDangoActorData }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CInitDangoActorList_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_00b5;
				}
				racingBetsMainView.DestroyWinnerDangoActor();
				List<IRacingBetsDangoActorData> allDangoActorDataList = racingBetsMainView.ShowLegMatchData.GetAllDangoActorDataList();
				if (allDangoActorDataList.Count <= 0 || racingBetsMainView.BettingDangoActorDataList != allDangoActorDataList || racingBetsMainView.BettingDangoActorList.Count != allDangoActorDataList.Count)
				{
					racingBetsMainView.DestroyBettingDangoActor();
					racingBetsMainView.BettingDangoActorDataList = allDangoActorDataList;
					val = UiSceneManager.Instance.LoadDangoActorList(racingBetsMainView.BettingDangoActorDataList).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<TsUiSceneDangoActor>>, _003CInitDangoActorList_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				goto end_IL_000e;
				IL_017a:
				List<TsUiSceneDangoActor> result = val.GetResult();
				racingBetsMainView.BettingDangoActorList = result;
				goto end_IL_000e;
				IL_00b5:
				result = val.GetResult();
				racingBetsMainView.WinnerDangoActorList = result;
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
	private struct _003CMatchStateChange_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				_ = 1;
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
							goto IL_00e1;
						}
						val2 = RacingBetsController.Instance.RacingBetsMatchInfoRequestAsync(racingBetsMainView.SeasonData.Id);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMatchStateChange_003Ed__70>(ref val, ref this);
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
					val2 = racingBetsMainView.RefreshBySeasonData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMatchStateChange_003Ed__70>(ref val, ref this);
						return;
					}
					goto IL_00e1;
					IL_00e1:
					val.GetResult();
					if (RacingBetsModel.Instance.IsFinalLegMatch(racingBetsMainView.ShowLegMatchData.Id) && racingBetsMainView.CurMatchState == ERacingBetsLegMatchState.EndOfMatch)
					{
						racingBetsMainView.PlaySequence("Champion");
					}
				}
				finally
				{
					if (num < 0)
					{
						racingBetsMainView.IsMatchStateChangePending = false;
					}
				}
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsMainView.ApplyMainViewDisplayRule();
					racingBetsMainView.NextLegMatchData = racingBetsMainView.SeasonData.GetNextLegMatchData(racingBetsMainView.ShowLegMatchData.Id);
					racingBetsMainView.CurMatchState = racingBetsMainView.ShowLegMatchData.GetLegMatchState();
					racingBetsMainView.ActorShowType = racingBetsMainView.ShowLegMatchData.GetRacingBetsMainViewActorShowType(racingBetsMainView.CurMatchState);
					racingBetsMainView.CameraHandleName = racingBetsMainView.ShowLegMatchData.GetMainViewCameraHandleName(racingBetsMainView.ActorShowType);
					UniTask val = racingBetsMainView.InitDangoActorList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__35>(ref val2, ref this);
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
				UiCameraModel.Instance.PushCameraHandleByHandleName(racingBetsMainView.CameraHandleName, blend: true, playSequence: true, "1001");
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsMainView.SeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
					UniTask val = racingBetsMainView.InitComponent();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val2, ref this);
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
				racingBetsMainView.InitButtonItem();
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
	private struct _003CRefreshBySeasonData_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0164;
				}
				if (num != 1)
				{
					int id = racingBetsMainView.ShowLegMatchData.Id;
					ERacingBetsLegMatchState curMatchState = racingBetsMainView.CurMatchState;
					ERacingBetsMainViewShowType actorShowType = racingBetsMainView.ActorShowType;
					bool isViewingPreviousResult = racingBetsMainView.IsViewingPreviousResult;
					racingBetsMainView.ApplyMainViewDisplayRule();
					racingBetsMainView.NextLegMatchData = racingBetsMainView.SeasonData.GetNextLegMatchData(racingBetsMainView.ShowLegMatchData.Id);
					racingBetsMainView.CurMatchState = racingBetsMainView.ShowLegMatchData.GetLegMatchState();
					racingBetsMainView.ActorShowType = racingBetsMainView.ShowLegMatchData.GetRacingBetsMainViewActorShowType(racingBetsMainView.CurMatchState);
					int num2 = ((racingBetsMainView.ActorShowType == ERacingBetsMainViewShowType.OneDango) ? 1 : racingBetsMainView.ShowLegMatchData.GetAllDangoActorDataList().Count);
					int num3 = ((racingBetsMainView.ActorShowType == ERacingBetsMainViewShowType.OneDango) ? racingBetsMainView.WinnerDangoActorList.Count : racingBetsMainView.BettingDangoActorList.Count);
					UniTask val2;
					if (id == racingBetsMainView.ShowLegMatchData.Id && curMatchState == racingBetsMainView.CurMatchState && actorShowType == racingBetsMainView.ActorShowType && isViewingPreviousResult == racingBetsMainView.IsViewingPreviousResult)
					{
						if (num2 > 0 && num2 != num3)
						{
							val2 = racingBetsMainView.InitDangoActorList();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBySeasonData_003Ed__76>(ref val, ref this);
								return;
							}
							goto IL_0164;
						}
						goto IL_016b;
					}
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsMainView, show: true);
					val2 = racingBetsMainView.InitDangoActorList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBySeasonData_003Ed__76>(ref val, ref this);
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
				racingBetsMainView.RefreshUi();
				racingBetsMainView.RefreshDangoOddsInfo();
				racingBetsMainView.CameraHandleName = racingBetsMainView.ShowLegMatchData.GetMainViewCameraHandleName(racingBetsMainView.ActorShowType);
				UiCameraModel.Instance.PushCameraHandleByHandleName(racingBetsMainView.CameraHandleName, blend: true, playSequence: true, "1001");
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsMainView, show: false);
				goto end_IL_000e;
				IL_016b:
				racingBetsMainView.RefreshUi();
				racingBetsMainView.RefreshDangoOddsInfo();
				goto end_IL_000e;
				IL_0164:
				val.GetResult();
				goto IL_016b;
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
	private struct _003CSwitchBackToBettingMode_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01de;
				}
				if (racingBetsMainView.IsViewingPreviousResult)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("PrevShowLegId", racingBetsMainView.ShowLegMatchData.Id);
					buffer[1] = ("ActualLegId", racingBetsMainView.ActualLegMatchData?.Id ?? (-1));
					buffer[2] = ("ActualLegState", racingBetsMainView.ActualLegMatchData?.GetLegMatchState() ?? ((ERacingBetsLegMatchState)(-1)));
					instance.Info((ELogModule)242, (ELogAuthor)79, "[SwitchBack] begin", (ReadOnlySpan<(string, object)>)buffer);
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsMainView, show: true);
					if (!racingBetsMainView.SeasonData.CheckLegMatchIsCloseSettle(racingBetsMainView.ShowLegMatchData.Id))
					{
						RacingBetsController.Instance.RacingBetsCloseSettleMenuRequest(racingBetsMainView.ShowLegMatchData.Id);
					}
					racingBetsMainView.ShowLegMatchData = racingBetsMainView.ActualLegMatchData;
					racingBetsMainView.NextLegMatchData = racingBetsMainView.SeasonData.GetNextLegMatchData(racingBetsMainView.ShowLegMatchData.Id);
					racingBetsMainView.IsViewingPreviousResult = false;
					racingBetsMainView.CurMatchState = racingBetsMainView.ShowLegMatchData.GetLegMatchState();
					racingBetsMainView.ActorShowType = racingBetsMainView.ShowLegMatchData.GetRacingBetsMainViewActorShowType(racingBetsMainView.CurMatchState);
					UniTask val2 = racingBetsMainView.InitDangoActorList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchBackToBettingMode_003Ed__78>(ref val, ref this);
						return;
					}
					goto IL_01de;
				}
				Log.Instance.Info((ELogModule)242, (ELogAuthor)79, "[SwitchBack] abort: not viewing prev", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01de:
				val.GetResult();
				racingBetsMainView.RefreshUi();
				racingBetsMainView.RefreshDangoOddsInfo();
				racingBetsMainView.CameraHandleName = racingBetsMainView.ShowLegMatchData.GetMainViewCameraHandleName(racingBetsMainView.ActorShowType);
				UiCameraModel.Instance.PushCameraHandleByHandleName(racingBetsMainView.CameraHandleName, blend: true, playSequence: true, "1001");
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsMainView, show: false);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ShowLegId", racingBetsMainView.ShowLegMatchData.Id);
				buffer2[1] = ("ShowLegState", racingBetsMainView.CurMatchState);
				instance2.Info((ELogModule)242, (ELogAuthor)79, "[SwitchBack] end", (ReadOnlySpan<(string, object)>)buffer2);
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
	private struct _003CSwitchToViewPreviousResult_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMainView racingBetsMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				}
				RacingBetsLegMatchData endOfMatchLegMatchData = racingBetsMainView.SeasonData.GetEndOfMatchLegMatchData();
				if (endOfMatchLegMatchData != null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("PrevShowLegId", racingBetsMainView.ShowLegMatchData.Id);
					buffer[1] = ("endOfMatchLegId", endOfMatchLegMatchData.Id);
					instance.Info((ELogModule)242, (ELogAuthor)79, "[SwitchToViewPrev] begin", (ReadOnlySpan<(string, object)>)buffer);
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsMainView, show: true);
					racingBetsMainView.ActualLegMatchData = racingBetsMainView.ShowLegMatchData;
					racingBetsMainView.IsViewingPreviousResult = true;
					racingBetsMainView.ShowLegMatchData = endOfMatchLegMatchData;
					racingBetsMainView.NextLegMatchData = racingBetsMainView.SeasonData.GetNextLegMatchData(racingBetsMainView.ShowLegMatchData.Id);
					racingBetsMainView.CurMatchState = endOfMatchLegMatchData.GetLegMatchState();
					racingBetsMainView.ActorShowType = racingBetsMainView.ShowLegMatchData.GetRacingBetsMainViewActorShowType(racingBetsMainView.CurMatchState);
					UniTask val2 = racingBetsMainView.InitDangoActorList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchToViewPreviousResult_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_0180;
				}
				Log.Instance.Info((ELogModule)242, (ELogAuthor)79, "[SwitchToViewPrev] abort: no endOfMatchLeg", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0180:
				val.GetResult();
				racingBetsMainView.RefreshUi();
				racingBetsMainView.RefreshDangoOddsInfo();
				racingBetsMainView.CameraHandleName = racingBetsMainView.ShowLegMatchData.GetMainViewCameraHandleName(racingBetsMainView.ActorShowType);
				UiCameraModel.Instance.PushCameraHandleByHandleName(racingBetsMainView.CameraHandleName, blend: true, playSequence: true, "1001");
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsMainView, show: false);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("ShowLegId", racingBetsMainView.ShowLegMatchData.Id);
				buffer2[1] = ("ActualLegId", racingBetsMainView.ActualLegMatchData.Id);
				buffer2[2] = ("ActualLegState", racingBetsMainView.ActualLegMatchData.GetLegMatchState());
				instance2.Info((ELogModule)242, (ELogAuthor)79, "[SwitchToViewPrev] end", (ReadOnlySpan<(string, object)>)buffer2);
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

	private bool IsFirstShow = true;

	private string CameraHandleName = "";

	private ERacingBetsMainViewShowType ActorShowType = ERacingBetsMainViewShowType.SixDango;

	private ERacingBetsLegMatchState CurMatchState;

	private RacingBetsSeasonData SeasonData;

	private RacingBetsLegMatchData ShowLegMatchData;

	private RacingBetsLegMatchData? NextLegMatchData;

	private bool IsViewingPreviousResult;

	private RacingBetsLegMatchData ActualLegMatchData;

	private bool IsMatchStateChangePending;

	private TimerHandle? MatchStateChangeDelayTimer;

	private RacingBetsLegMatchTabItem FirstLegMatchItem;

	private RacingBetsLegMatchTabItem SecondLegMatchItem;

	private CommonCurrencyItem CommonCurrencyItem;

	private RacingBetsCostItem BetsCostItem;

	private RacingBetsCostItem BetRewardItem;

	private RacingBetsChampionRewardItem ChampionRewardItem;

	private RacingBetsDangoBroadcastItem BroadcastItem;

	private GenericLayout<RacingBetsLegMatchResultItem, IRacingBetsLegMatchResultData> MatchResultLayout;

	private List<TsUiSceneDangoActor> BettingDangoActorList = new List<TsUiSceneDangoActor>();

	private List<IRacingBetsDangoActorData> BettingDangoActorDataList = new List<IRacingBetsDangoActorData>();

	private List<TsUiSceneDangoActor> WinnerDangoActorList = new List<TsUiSceneDangoActor>();

	private RacingBetsButtonItem ReplayButton;

	private RacingBetsButtonItem ReplayChampionButton;

	private RacingBetsButtonItem BetButton;

	private RacingBetsButtonItem RankButton;

	private RacingBetsButtonItem HistoryButton;

	private RacingBetsButtonItem ScheduleButton;

	private RacingBetsButtonItem ActivityInternalRewardButton;

	private RacingBetsButtonItem ActivityRewardButton;

	private RacingBetsButtonItem ToBetButton;

	private TsUiSceneDangoActor? HoverDango;

	protected override void OnRegisterComponent()
	{
		int num = 37;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIText));
		num2++;
		span[num2] = (32, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRaycastButton));
		num++;
		span2[num] = (1, new Action(OnClickCloseButton));
		num++;
		span2[num] = (32, new Action(OnClickMatchResultDetailButton));
		num++;
		span2[num] = (34, new Action(OnClickViewPreviousResultButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__35))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyMainViewDisplayRule()
	{
		int curLegMatchDataIndex = SeasonData.GetCurLegMatchDataIndex();
		RacingBetsLegMatchData legMatchDataByIndex = SeasonData.GetLegMatchDataByIndex(curLegMatchDataIndex);
		int id = SeasonData.Id;
		RacingBetsLegMatchData endOfMatchLegMatchData = SeasonData.GetEndOfMatchLegMatchData();
		RacingBetsLegMatchData racingBetsLegMatchData = ((legMatchDataByIndex.GetLegMatchState() == ERacingBetsLegMatchState.BettingPeriod) ? legMatchDataByIndex : null);
		if (endOfMatchLegMatchData != null && racingBetsLegMatchData != null && endOfMatchLegMatchData.Id != racingBetsLegMatchData.Id)
		{
			if (RacingBetsModel.Instance.HasEnteredBettingMainView(id, endOfMatchLegMatchData.Id))
			{
				if (IsViewingPreviousResult && ShowLegMatchData?.Id == endOfMatchLegMatchData.Id)
				{
					ShowLegMatchData = endOfMatchLegMatchData;
					ActualLegMatchData = racingBetsLegMatchData;
					IsViewingPreviousResult = true;
				}
				else
				{
					ShowLegMatchData = racingBetsLegMatchData;
					ActualLegMatchData = racingBetsLegMatchData;
					IsViewingPreviousResult = false;
				}
			}
			else
			{
				ShowLegMatchData = endOfMatchLegMatchData;
				ActualLegMatchData = racingBetsLegMatchData;
				IsViewingPreviousResult = true;
			}
		}
		else if (endOfMatchLegMatchData != null)
		{
			RacingBetsLegMatchData nextLegMatchData = SeasonData.GetNextLegMatchData(endOfMatchLegMatchData.Id);
			if (nextLegMatchData == null || nextLegMatchData.GetLegMatchState() != ERacingBetsLegMatchState.BettingPeriod)
			{
				ShowLegMatchData = endOfMatchLegMatchData;
				ActualLegMatchData = nextLegMatchData ?? legMatchDataByIndex;
				IsViewingPreviousResult = false;
			}
			else
			{
				ShowLegMatchData = legMatchDataByIndex;
				ActualLegMatchData = legMatchDataByIndex;
				IsViewingPreviousResult = false;
			}
		}
		else
		{
			ShowLegMatchData = legMatchDataByIndex;
			ActualLegMatchData = legMatchDataByIndex;
			IsViewingPreviousResult = false;
		}
	}

	[AsyncStateMachine(typeof(_003CInitComponent_003Ed__37))]
	private UniTask InitComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitComponent_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitComponent_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitButtonItem()
	{
		ActivityInternalRewardButton.BindRedDot(ERedDotName.RedDotRacingBetsActivityInternalReward);
		ActivityRewardButton.BindRedDot(ERedDotName.RedDotRacingBetsActivityReward);
		HistoryButton.SetRedDotVisible(bVisible: false);
		ReplayButton.SetFunction(OnClickReplayButton);
		ReplayChampionButton.SetFunction(OnClickReplayButton);
		BetButton.SetFunction(OnClickBetButton);
		RankButton.SetFunction(OnClickRankButton);
		HistoryButton.SetFunction(OnClickBettingHistoryButton);
		ScheduleButton.SetFunction(OnClickScheduleButton);
		ActivityInternalRewardButton.SetFunction(OnClickActivityInternalRewardButton);
		ActivityRewardButton.SetFunction(OnClickActivityRewardButton);
		ToBetButton.SetFunction(OnClickToBetButton);
	}

	private RacingBetsLegMatchResultItem ResultItemProxyCreate()
	{
		return new RacingBetsLegMatchResultItem();
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)"Camera_DangoPreview_Start", viewId, operationType);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnRacingBetsCloseLoading);
		EventSystem.Instance.Add(EEventName.OnRacingBetsDangoOddsUpdate, (Action)OnRacingBetsDangoOddsUpdate);
		EventSystem.Instance.Add<RacingBetsSeasonData>(EEventName.OnRacingBetsDataRefresh, OnRacingBetsDataRefresh);
		EventSystem.Instance.Add(EEventName.OnRacingBetsRedDotUpdate, (Action)OnRacingBetsRedDotUpdate);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
	}

	protected override void OnBeforeShow()
	{
		if (RacingBetsModel.Instance.IsFinalLegMatch(ShowLegMatchData.Id) && CurMatchState == ERacingBetsLegMatchState.EndOfMatch)
		{
			PlaySequence("Champion");
		}
		RefreshUi();
	}

	protected override void OnAfterShow()
	{
		RefreshDangoOddsInfo();
		EventSystem.Instance.Emit(EEventName.OnRacingBetsViewAfterShow);
		if (!RacingBetsController.Instance.TryOpenRacingBetsLegMatchResultView() && !IsFirstShow)
		{
			RacingBetsController.Instance.TryStartRacingBetsGaming(ShowLegMatchData.Id);
			if (ActorShowType == ERacingBetsMainViewShowType.SixDango)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RacingBetsMainSixDango");
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RacingBetsMainOneDango");
			}
		}
	}

	private void RefreshUi()
	{
		FirstLegMatchItem.RefreshUi(ShowLegMatchData);
		SecondLegMatchItem.RefreshUi(NextLegMatchData);
		BroadcastItem.Init(ShowLegMatchData);
		RefreshCurrencyItem(SeasonData);
		RefreshResultPanel(ShowLegMatchData);
		RefreshBetPanel(ShowLegMatchData);
		RefreshTimePanel(ShowLegMatchData);
		RefreshAudio(ShowLegMatchData);
		RefreshButtonShowState(ShowLegMatchData);
		RefreshButtonRedDot();
	}

	private void RefreshCurrencyItem(RacingBetsSeasonData seasonData)
	{
		CommonCurrencyItem.RefreshTemp(seasonData.GetCurrencyItemId(), seasonData.GetCurrencyCount().ToString());
		CommonCurrencyItem.SetButtonActive(bActive: false);
	}

	private void RefreshResultPanel(RacingBetsLegMatchData legMatchData)
	{
		bool flag = RacingBetsModel.Instance.IsFinalLegMatch(legMatchData.Id);
		bool flag2 = legMatchData.IsLegMatchFinished();
		GetItem(27).SetUIActive(!flag & flag2);
		GetItem(28).SetUIActive(flag & flag2);
		GetItem(30).SetUIActive(flag & flag2);
		GetItem(12).SetUIActive(flag2);
		if (flag2)
		{
			if (flag)
			{
				RefreshFinalResultPanel(legMatchData);
			}
			else
			{
				RefreshNormalResultPanel(legMatchData);
			}
		}
	}

	private void RefreshNormalResultPanel(RacingBetsLegMatchData legMatchData)
	{
		List<IRacingBetsLegMatchResultData> legMatchResultList = legMatchData.GetLegMatchResultList();
		GetText(14).ShowTextNew(legMatchData.Name);
		MatchResultLayout.RefreshByData(legMatchResultList);
		ReplayChampionButton.SetActive(visibility: false);
		ReplayButton.SetActive(visibility: true);
	}

	private void RefreshFinalResultPanel(RacingBetsLegMatchData legMatchData)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsChampionRewardItem championRewardItem = ChampionRewardItem;
		RacingBetsSeason seasonConfig = SeasonData.GetSeasonConfig();
		championRewardItem.Refresh(seasonConfig.EndReward);
		int championDangoId = legMatchData.GetChampionDangoId();
		DangoData dangoData = DangoManager.Instance.GetDangoData(championDangoId);
		GetText(31).ShowTextNew(dangoData.NameKey);
		ReplayChampionButton.SetActive(visibility: true);
		ReplayButton.SetActive(visibility: false);
	}

	private void RefreshBetPanel(RacingBetsLegMatchData legMatchData)
	{
		ERacingBetsLegMatchState curMatchState = CurMatchState;
		if (curMatchState != ERacingBetsLegMatchState.BettingPeriod && curMatchState != ERacingBetsLegMatchState.EndOfBetting && curMatchState != ERacingBetsLegMatchState.MatchPeriod)
		{
			GetItem(19).SetUIActive(false);
			return;
		}
		GetItem(19).SetUIActive(true);
		if (!legMatchData.HasBetting)
		{
			GetItem(20).SetUIActive(false);
			GetItem(25).SetUIActive(true);
			return;
		}
		GetItem(20).SetUIActive(true);
		GetItem(25).SetUIActive(false);
		GetText(24).SetText($"×{legMatchData.Odds / 100}", true);
		int currencyItemId = SeasonData.GetCurrencyItemId();
		BetsCostItem.RefreshUi(currencyItemId, legMatchData.BetGearCash);
		BetRewardItem.RefreshUi(currencyItemId, legMatchData.GetOddsRewardCount());
	}

	private void RefreshTimePanel(RacingBetsLegMatchData legMatchData)
	{
		ERacingBetsLegMatchState legMatchState = legMatchData.GetLegMatchState();
		UUIText text = GetText(3);
		double num = 0.0;
		switch (legMatchState)
		{
		case ERacingBetsLegMatchState.EndOfMatch:
		{
			RacingBetsLegMatchData nextLegMatchData = NextLegMatchData;
			if (nextLegMatchData != null)
			{
				num = nextLegMatchData.GetLegRemindTime();
			}
			break;
		}
		default:
			num = legMatchData.GetLegRemindTime();
			break;
		case ERacingBetsLegMatchState.MatchPeriod:
			break;
		}
		switch (legMatchState)
		{
		case ERacingBetsLegMatchState.NotOpen:
			text.ShowTextNew("Dango_MainPage_StatusTime_Bet");
			break;
		case ERacingBetsLegMatchState.BettingPeriod:
			text.ShowTextNew("Dango_MainPage_StatusTime_Bet");
			break;
		case ERacingBetsLegMatchState.EndOfBetting:
			text.ShowTextNew("Dango_MainPage_StatusTime_Wait");
			break;
		case ERacingBetsLegMatchState.MatchPeriod:
			text.ShowTextNew("Dango_MainPage_StatusTime_Race");
			break;
		case ERacingBetsLegMatchState.EndOfMatch:
		case ERacingBetsLegMatchState.End:
			if (RacingBetsModel.Instance.IsFinalLegMatch(legMatchData.Id))
			{
				text.ShowTextNew("Dango_MainPage_StatusTime_FinalRaceEnd");
			}
			else
			{
				text.ShowTextNew("Dango_MainPage_StatusTime_Settle");
			}
			break;
		}
		if (num > 0.0)
		{
			UUIText? text2 = GetText(4);
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(num);
			text2.SetText(((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? "", true);
			((UUIItem)text2).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetText(4)).SetUIActive(false);
		}
	}

	private void RefreshAudio(RacingBetsLegMatchData legMatchData)
	{
		if (CurMatchState == ERacingBetsLegMatchState.EndOfMatch)
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.RaceFinals.ToString(), true);
		}
		else
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.None.ToString(), true);
		}
	}

	private void RefreshButtonShowState(RacingBetsLegMatchData legMatchData)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurMatchState == ERacingBetsLegMatchState.BettingPeriod;
		RacingBetsLegMatchData endOfMatchLegMatchData = SeasonData.GetEndOfMatchLegMatchData();
		if (IsViewingPreviousResult)
		{
			bool active = endOfMatchLegMatchData != null && endOfMatchLegMatchData.Id == ShowLegMatchData.Id;
			((ULGUIBehaviour)GetButton(34)).RootUIComp.Get().SetUIActive(false);
			ToBetButton.SetActive(active);
		}
		else
		{
			bool uIActive = flag && endOfMatchLegMatchData != null;
			((ULGUIBehaviour)GetButton(34)).RootUIComp.Get().SetUIActive(uIActive);
			ToBetButton.SetActive(visibility: false);
		}
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(flag && !IsViewingPreviousResult);
		ERacingBetsLegMatchState legMatchState = SeasonData.GetCurLegMatchData().GetLegMatchState();
		((ULGUIBehaviour)GetButton(32)).RootUIComp.Get().SetUIActive(legMatchState != ERacingBetsLegMatchState.End && legMatchState != ERacingBetsLegMatchState.EndOfMatch && !IsViewingPreviousResult);
		BetButton.SetActive(legMatchState != ERacingBetsLegMatchState.End && legMatchState != ERacingBetsLegMatchState.EndOfMatch && !IsViewingPreviousResult);
	}

	private void RefreshButtonRedDot()
	{
		if (ShowLegMatchData != null)
		{
			ERacingBetsLegMatchState legMatchState = ShowLegMatchData.GetLegMatchState();
			RacingBetsRedDotState player = LocalStorage.GetPlayer<RacingBetsRedDotState>(ELocalStoragePlayerKey.RacingBetsMatchViewRecord);
			ScheduleButton.SetRedDotVisible(!(player?.HasViewed ?? true));
			RacingBetsRedDotState player2 = LocalStorage.GetPlayer<RacingBetsRedDotState>(ELocalStoragePlayerKey.RacingBetsRankViewRecord);
			bool flag = SeasonData.CheckRankOpen();
			RankButton.SetRedDotVisible(!(player2?.HasViewed ?? true) & flag);
			int player3 = LocalStorage.GetPlayer(ELocalStoragePlayerKey.RacingBetsReplayGameRecord, 0);
			bool redDotVisible = legMatchState == ERacingBetsLegMatchState.EndOfMatch && ShowLegMatchData.Id > player3;
			ReplayButton.SetRedDotVisible(redDotVisible);
			ReplayChampionButton.SetRedDotVisible(redDotVisible);
			bool redDotVisible2 = false;
			int betDangoId = ShowLegMatchData.BetDangoId;
			switch (legMatchState)
			{
			case ERacingBetsLegMatchState.BettingPeriod:
				redDotVisible2 = betDangoId == 0;
				break;
			case ERacingBetsLegMatchState.MatchPeriod:
			{
				int player4 = LocalStorage.GetPlayer(ELocalStoragePlayerKey.RacingBetsWatchGameRecord, 0);
				redDotVisible2 = ShowLegMatchData.Id > player4;
				break;
			}
			}
			BetButton.SetRedDotVisible(redDotVisible2);
			bool redDotVisible3 = IsViewingPreviousResult && ActualLegMatchData != null && ActualLegMatchData.GetLegMatchState() == ERacingBetsLegMatchState.BettingPeriod && ActualLegMatchData.BetDangoId == 0;
			ToBetButton.SetRedDotVisible(redDotVisible3);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnRacingBetsCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDangoOddsUpdate, (Action)OnRacingBetsDangoOddsUpdate);
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDataRefresh, (Delegate)new Action<RacingBetsSeasonData>(OnRacingBetsDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnRacingBetsRedDotUpdate, (Action)OnRacingBetsRedDotUpdate);
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)"Camera_DangoPreview_Start", nextViewName, closeViewId, operationType);
	}

	protected override void OnBeforeHide()
	{
		RefreshDangoListOddsVisible(BettingDangoActorList, visible: false);
	}

	protected override void OnAfterHide()
	{
		if (HoverDango != null)
		{
			UiModelUtil.Instance.SelectDangoActor(HoverDango, isSelect: false);
			HoverDango = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (MatchStateChangeDelayTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(MatchStateChangeDelayTimer);
			MatchStateChangeDelayTimer = null;
		}
		DestroyDangoActor();
	}

	[AsyncStateMachine(typeof(_003CInitDangoActorList_003Ed__59))]
	private UniTask InitDangoActorList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDangoActorList_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDangoActorList_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDangoOddsInfo()
	{
		if (ActorShowType != ERacingBetsMainViewShowType.OneDango)
		{
			RefreshDangoActorOdds(BettingDangoActorList, ShowLegMatchData);
			RefreshDangoListOddsVisible(BettingDangoActorList, !IsViewingPreviousResult);
		}
		else
		{
			RefreshDangoListOddsVisible(BettingDangoActorList, visible: false);
		}
	}

	private void RefreshDangoActorOdds(List<TsUiSceneDangoActor> dangoActorList, RacingBetsLegMatchData legMatchData)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = legMatchData.Type == 2;
		for (int i = 0; i < dangoActorList.Count - 1; i++)
		{
			TsUiSceneDangoActor tsUiSceneDangoActor = dangoActorList[i];
			UiDangoDataComponent uiDangoDataComponent = tsUiSceneDangoActor.Model.CheckGetComponent<UiDangoDataComponent>();
			int dangoId = uiDangoDataComponent.DangoId;
			Nullable val = DangoConfig.Instance?.GetDangoById(dangoId);
			if (val.HasValue)
			{
				Dango valueOrDefault = val.GetValueOrDefault();
				if (valueOrDefault.Type == 1)
				{
					continue;
				}
			}
			IRacingBetsDangoActorData dangoActorData = legMatchData.GetDangoActorData(dangoId);
			UiDangoOddsComponent? uiDangoOddsComponent = tsUiSceneDangoActor.Model.CheckGetComponent<UiDangoOddsComponent>();
			int rank = (flag ? (i + 1) : 0);
			bool isBet = legMatchData.BetDangoId == uiDangoDataComponent.DangoId;
			uiDangoOddsComponent.SetOffset(dangoActorData.DangoOffset);
			uiDangoOddsComponent.Refresh(dangoActorData.Odds / 100, rank, isBet);
		}
	}

	private void RefreshDangoListOddsVisible(List<TsUiSceneDangoActor> dangoActorList, bool visible)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		foreach (TsUiSceneDangoActor dangoActor in dangoActorList)
		{
			UiDangoDataComponent uiDangoDataComponent = dangoActor.Model.CheckGetComponent<UiDangoDataComponent>();
			Nullable val = DangoConfig.Instance?.GetDangoById(uiDangoDataComponent.DangoId);
			int num;
			if (!val.HasValue)
			{
				num = 0;
			}
			else
			{
				Dango valueOrDefault = val.GetValueOrDefault();
				num = ((valueOrDefault.Type == 1) ? 1 : 0);
			}
			bool flag = (byte)num != 0;
			dangoActor.Model.CheckGetComponent<UiDangoOddsComponent>().SetVisible(!flag && visible);
		}
	}

	private void DestroyDangoActor()
	{
		DestroyBettingDangoActor();
		DestroyWinnerDangoActor();
	}

	private void DestroyBettingDangoActor()
	{
		if (BettingDangoActorList.Count == 0)
		{
			return;
		}
		foreach (TsUiSceneDangoActor bettingDangoActor in BettingDangoActorList)
		{
			UiSceneManager.Instance.DestroyDangoActor(bettingDangoActor);
		}
		BettingDangoActorList = new List<TsUiSceneDangoActor>();
	}

	private void DestroyWinnerDangoActor()
	{
		if (WinnerDangoActorList.Count == 0)
		{
			return;
		}
		foreach (TsUiSceneDangoActor winnerDangoActor in WinnerDangoActorList)
		{
			UiSceneManager.Instance.DestroyDangoActor(winnerDangoActor);
		}
		WinnerDangoActorList = new List<TsUiSceneDangoActor>();
	}

	protected override void OnTick(float delta)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		RefreshTimePanel(ShowLegMatchData);
		BroadcastItem.OnTick(delta);
		CheckHoverDango();
		if (RacingBetsModel.Instance.UseGmState)
		{
			return;
		}
		if (IsViewingPreviousResult)
		{
			RacingBetsLegMatchData endOfMatchLegMatchData = SeasonData.GetEndOfMatchLegMatchData();
			if (endOfMatchLegMatchData == null || endOfMatchLegMatchData.Id != ShowLegMatchData.Id)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("endOfMatchLegId", endOfMatchLegMatchData?.Id ?? (-1));
				buffer[1] = ("ShowLegId", ShowLegMatchData.Id);
				instance.Info((ELogModule)242, (ELogAuthor)79, "[OnTick] AutoSwitchBack triggered", (ReadOnlySpan<(string, object)>)buffer);
				UniTaskExtensions.Forget(SwitchBackToBettingMode());
			}
			return;
		}
		RacingBetsLegMatchData curLegMatchData = SeasonData.GetCurLegMatchData();
		if (curLegMatchData != null && (curLegMatchData.GetLegMatchState() != CurMatchState || curLegMatchData.Id != ShowLegMatchData.Id) && !IsMatchStateChangePending)
		{
			IsMatchStateChangePending = true;
			bool flag = curLegMatchData.Id != ShowLegMatchData.Id;
			bool flag2 = SeasonData.GetEndOfMatchLegMatchData() != null;
			if (flag && !flag2)
			{
				MatchStateChangeDelayTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)OnMatchStateChangeDelayTimerEnd, 10000f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				UniTaskExtensions.Forget(MatchStateChange());
			}
		}
	}

	private void CheckHoverDango()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInKeyBoard())
		{
			return;
		}
		ERacingBetsLegMatchState legMatchState = ShowLegMatchData.GetLegMatchState();
		if (!IsShowOrShowing || legMatchState != ERacingBetsLegMatchState.BettingPeriod)
		{
			if (HoverDango != null)
			{
				UiModelUtil.Instance.SelectDangoActor(HoverDango, isSelect: false);
				HoverDango = null;
			}
			return;
		}
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		if (!pointerEventDataPosition.HasValue)
		{
			return;
		}
		TsUiSceneDangoActor tsUiSceneDangoActor = UiSceneManager.Instance.RayTraceDangoActor(pointerEventDataPosition.Value);
		if (tsUiSceneDangoActor == HoverDango)
		{
			return;
		}
		if (tsUiSceneDangoActor == null)
		{
			if (HoverDango != null)
			{
				UiModelUtil.Instance.SelectDangoActor(HoverDango, isSelect: false);
			}
			HoverDango = null;
			return;
		}
		if (HoverDango != null)
		{
			UiModelUtil.Instance.SelectDangoActor(HoverDango, isSelect: false);
		}
		HoverDango = tsUiSceneDangoActor;
		UiModelUtil.Instance.SelectDangoActor(HoverDango, isSelect: true);
	}

	private void OnMatchStateChangeDelayTimerEnd(float _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		MatchStateChangeDelayTimer = null;
		UniTaskExtensions.Forget(MatchStateChange());
	}

	[AsyncStateMachine(typeof(_003CMatchStateChange_003Ed__70))]
	private UniTask MatchStateChange()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMatchStateChange_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMatchStateChange_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRacingBetsDangoOddsUpdate()
	{
		RefreshDangoActorOdds(BettingDangoActorList, ShowLegMatchData);
	}

	private void OnRacingBetsCloseLoading()
	{
		AudioSystem.Instance.PostEvent("play_ui_fx_spl_rsnt_weapon_cam_in");
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (!(handleData.GetHandleName() != CameraHandleName) && IsFirstShow)
		{
			RacingBetsController.Instance.TryStartRacingBetsGaming(ShowLegMatchData.Id);
			IsFirstShow = false;
		}
	}

	private void OnRacingBetsRedDotUpdate()
	{
		RefreshButtonRedDot();
	}

	private void OnRacingBetsDataRefresh(RacingBetsSeasonData seasonData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowOrShowing && seasonData != null && seasonData.Id == SeasonData.Id)
		{
			UniTaskExtensions.Forget(RefreshBySeasonData());
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshBySeasonData_003Ed__76))]
	private UniTask RefreshBySeasonData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBySeasonData_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBySeasonData_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchToViewPreviousResult_003Ed__77))]
	private UniTask SwitchToViewPreviousResult()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchToViewPreviousResult_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchToViewPreviousResult_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchBackToBettingMode_003Ed__78))]
	private UniTask SwitchBackToBettingMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchBackToBettingMode_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchBackToBettingMode_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickRaycastButton()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		if (pointerEventDataPosition.HasValue)
		{
			TsUiSceneDangoActor tsUiSceneDangoActor = UiSceneManager.Instance.RayTraceDangoActor(pointerEventDataPosition.Value);
			if (tsUiSceneDangoActor != null)
			{
				UiDangoDataComponent uiDangoDataComponent = tsUiSceneDangoActor.Model?.CheckGetComponent<UiDangoDataComponent>();
				RacingBetsBettingViewData param = new RacingBetsBettingViewData
				{
					SelectDangoId = uiDangoDataComponent.DangoId,
					LegMatchData = ShowLegMatchData,
					DangoActorList = BettingDangoActorList
				};
				AudioSystem.Instance.PostEvent("play_ui_tuanzi_saima_click_large");
				UiManager.Instance.OpenView(EUiViewName.RacingBetsBettingView, param);
			}
		}
	}

	private void OnClickCloseButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RacingBetsExitDungeonBackFightConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickActivityRewardButton()
	{
		RacingBetsGroupRewardData item = SeasonData?.GetGroupRewardData(ERacingBetsRewardType.BetsCount);
		RacingBetsGroupRewardData item2 = SeasonData?.GetGroupRewardData(ERacingBetsRewardType.DailyEarn);
		UiManager.Instance.OpenView(EUiViewName.RacingBetsActivityRewardView, new List<RacingBetsGroupRewardData> { item, item2 });
	}

	private void OnClickActivityInternalRewardButton()
	{
		RacingBetsGroupRewardData item = SeasonData?.GetGroupRewardData(ERacingBetsRewardType.DailyGameEarn);
		UiManager.Instance.OpenView(EUiViewName.RacingBetsRewardView, new List<RacingBetsGroupRewardData> { item });
	}

	private void OnClickBettingHistoryButton()
	{
		UiManager.Instance.OpenView(EUiViewName.RacingBetsHistoryView);
	}

	private void OnClickRankButton()
	{
		RacingBetsController.Instance.RacingBetsRankRequest(SeasonData.Id, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.RacingBetsRankView);
		});
		RacingBetsModel.Instance.SetViewRedDotState(ELocalStoragePlayerKey.RacingBetsRankViewRecord);
	}

	private void OnClickScheduleButton()
	{
		RacingBetsModel.Instance.SetViewRedDotState(ELocalStoragePlayerKey.RacingBetsMatchViewRecord);
		UiManager.Instance.OpenView(EUiViewName.RacingBetsMatchView);
	}

	private void OnClickReplayButton()
	{
		RacingBetsController.Instance.RacingBetMatchActionRequest(SeasonData.Id, ShowLegMatchData.Id);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsReplayGameRecord, ShowLegMatchData.Id);
	}

	private void OnClickMatchResultDetailButton()
	{
		int id = SeasonData.GetCurLegMatchData().Id;
		RacingBetsController.Instance.RacingBetsMatchInfoRequest(SeasonData.Id, id);
	}

	private void OnClickBetButton()
	{
		if (CurMatchState == ERacingBetsLegMatchState.NotOpen || CurMatchState == ERacingBetsLegMatchState.EndOfBetting)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Dango_MainPage_MatchNotStart");
		}
		else if (CurMatchState == ERacingBetsLegMatchState.BettingPeriod)
		{
			MarkCurrentOverlapAsEnteredBetting();
			UiDangoDataComponent uiDangoDataComponent = BettingDangoActorList[0].Model?.CheckGetComponent<UiDangoDataComponent>();
			RacingBetsBettingViewData param = new RacingBetsBettingViewData
			{
				SelectDangoId = uiDangoDataComponent.DangoId,
				LegMatchData = ShowLegMatchData,
				DangoActorList = BettingDangoActorList
			};
			UiManager.Instance.OpenView(EUiViewName.RacingBetsBettingView, param);
		}
		else
		{
			RacingBetsController.Instance.RacingBetMatchActionRequest(SeasonData.Id, ShowLegMatchData.Id);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsWatchGameRecord, ShowLegMatchData.Id);
		}
	}

	private void OnClickViewPreviousResultButton()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("IsViewingPrev", IsViewingPreviousResult);
		buffer[1] = ("ShowLegId", ShowLegMatchData?.Id ?? (-1));
		instance.Info((ELogModule)242, (ELogAuthor)79, "[OnClickViewPreviousResult]", (ReadOnlySpan<(string, object)>)buffer);
		if (!IsViewingPreviousResult)
		{
			UniTaskExtensions.Forget(SwitchToViewPreviousResult());
		}
	}

	private void OnClickToBetButton()
	{
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("IsViewingPrev", IsViewingPreviousResult);
		buffer[1] = ("ShowLegId", ShowLegMatchData?.Id ?? (-1));
		buffer[2] = ("ActualLegId", ActualLegMatchData?.Id ?? (-1));
		buffer[3] = ("ActualLegState", ActualLegMatchData?.GetLegMatchState() ?? ((ERacingBetsLegMatchState)(-1)));
		instance.Info((ELogModule)242, (ELogAuthor)79, "[OnClickToBet] enter", (ReadOnlySpan<(string, object)>)buffer);
		if (IsViewingPreviousResult)
		{
			RacingBetsLegMatchData actualLegMatchData = ActualLegMatchData;
			ERacingBetsLegMatchState eRacingBetsLegMatchState = actualLegMatchData?.GetLegMatchState() ?? ((ERacingBetsLegMatchState)(-1));
			int num = actualLegMatchData?.GetAllDangoActorDataList().Count ?? 0;
			if (actualLegMatchData == null || eRacingBetsLegMatchState != ERacingBetsLegMatchState.BettingPeriod || num <= 0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ActualLegState", eRacingBetsLegMatchState);
				buffer2[1] = ("DangoCount", num);
				instance2.Info((ELogModule)242, (ELogAuthor)79, "[OnClickToBet] block: data not ready", (ReadOnlySpan<(string, object)>)buffer2);
				ScrollingTipsController.Instance.ShowTipsByTextId("Dango_MainPage_MatchNotOpen");
			}
			else
			{
				Log.Instance.Info((ELogModule)242, (ELogAuthor)79, "[OnClickToBet] proceed switch back", default(ReadOnlySpan<(string, object)>));
				MarkCurrentOverlapAsEnteredBetting();
				UniTaskExtensions.Forget(SwitchBackToBettingMode());
			}
		}
	}

	private void MarkCurrentOverlapAsEnteredBetting()
	{
		RacingBetsLegMatchData endOfMatchLegMatchData = SeasonData.GetEndOfMatchLegMatchData();
		if (endOfMatchLegMatchData != null)
		{
			RacingBetsModel.Instance.MarkBettingMainViewEntered(SeasonData.Id, endOfMatchLegMatchData.Id);
		}
	}
}
