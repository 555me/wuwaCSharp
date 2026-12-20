using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Activity.ActivityContent.ChessGameplay.StackableChess;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RacingBets;

[Model(0)]
public class RacingBetsModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDiceMaterialParameterCollection_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UMaterialParameterCollection> _003C_003Et__builder;

		public RacingBetsModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsModel racingBetsModel = _003C_003E4__this;
			UMaterialParameterCollection diceMaterialParameterCollection;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				RacingBetsModel racingBetsModel2 = _003C_003E4__this;
				if (racingBetsModel.DiceMaterialParameterCollection == null)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>("/Game/Aki/Render/Data/MPC_DiceDate.MPC_DiceDate", (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? materialParameterCollection, string _) =>
					{
						racingBetsModel2.DiceMaterialParameterCollection = materialParameterCollection;
						promise.TrySetResult();
					}), (EResourceLoadPriority)102, "Ui.RacingBetsUi");
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDiceMaterialParameterCollection_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_00c5;
				}
				diceMaterialParameterCollection = racingBetsModel.DiceMaterialParameterCollection;
				goto end_IL_000e;
				IL_00c5:
				val.GetResult();
				diceMaterialParameterCollection = racingBetsModel.DiceMaterialParameterCollection;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(diceMaterialParameterCollection);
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
	private struct _003COnDangoDungeonEnd_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsModel CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = RacingBetsController.Instance.RacingBetsMatchInfoRequestAsync(CS_0024_003C_003E8__locals6.SeasonData.Id);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDangoDungeonEnd_003Ed__53>(ref val2, ref this);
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
				UiSceneDangoActorManager.SetAllActorVisible(visible: true);
				CS_0024_003C_003E8__locals6.RefreshDangoActivityAudio();
				CS_0024_003C_003E8__locals6.ClearDungeonEffects();
				UiManager.Instance.CloseView(EUiViewName.RacingBetsGamePlayView, (bool _) =>
				{
					CS_0024_003C_003E8__locals6.HideAllDangoEntity();
				});
				CS_0024_003C_003E8__locals6.IsDungeonPlaying = false;
				if (CS_0024_003C_003E8__locals6.LeaveDungeonOnEnd)
				{
					UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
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

	private RacingBetsSeasonData? SeasonData;

	private RacingBetLegMatchResultNotify? LegMatchResult;

	public bool UseGmState;

	private readonly Dictionary<int, RacingBetsDungeonDangoInfo> DungeonDangoMap = new Dictionary<int, RacingBetsDungeonDangoInfo>();

	private List<RacingBetsDungeonDangoInfo> DungeonDangoSortList = new List<RacingBetsDungeonDangoInfo>();

	private List<RacingBetsDungeonDangoInfo> DungeonAllDangoList = new List<RacingBetsDungeonDangoInfo>();

	private readonly DangoDungeonCommandQueue CommandQueue = new DangoDungeonCommandQueue();

	private UMaterialParameterCollection? DiceMaterialParameterCollection;

	public bool IsDungeonPlaying;

	public int DungeonMatchId;

	public bool IsReplayDungeon;

	public bool LeaveDungeonOnEnd;

	private readonly List<int> DungeonEffectHandles = new List<int>();

	private readonly Dictionary<int, List<IRacingBetsEffectData>> DungeonPointEffectMap = new Dictionary<int, List<IRacingBetsEffectData>>();

	private List<IRacingBetsRankData> RankData = new List<IRacingBetsRankData>();

	private IRacingBetsSelfRankData? SelfRankData;

	private TimerHandle? RankTimerHandle;

	private bool IsFromActivityOpenDungeon;

	private int RayTracingShadowsValueInternal;

	private int DlssValueInternal;

	private static RacingBetsModel? _Instance;

	public int RayTracingShadowsValue => RayTracingShadowsValueInternal;

	public int DlssValue => DlssValueInternal;

	public static RacingBetsModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearDungeonEffects();
		RemoveRankTimer();
		return true;
	}

	public void OnPlayerInfoUpdate(RacingBetPlayerInfo playerInfo)
	{
		if (SeasonData == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "OnPlayerInfoUpdate SeasonData is not undefined", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SeasonData.RefreshPlayerData(playerInfo);
		}
	}

	public void OnRacingBetsTaskNotify(RacingBetsTaskNotify message)
	{
		if (SeasonData != null)
		{
			SeasonData.RefreshRewardData((IEnumerable<ConditionTaskData>)message.TaskDatas);
		}
	}

	public void OnRacingBetsMatchInfoRefresh(RacingBetsMatchInfoResponse message)
	{
		if (SeasonData != null)
		{
			SeasonData.RefreshMatchInfo(message);
		}
	}

	public void OnRacingBetsMatchResultNotify(RacingBetLegMatchResultNotify message)
	{
		if (SeasonData != null)
		{
			LegMatchResult = message;
			if (message != null)
			{
				int legMatchId = message.LegMatchId;
				SeasonData.GetLegMatchData(legMatchId)?.RefreshLegMatchResultNotify(message);
			}
		}
	}

	public void OnRacingBetsOddsUpdate(RacingBetsUpdateOddsResponse message)
	{
		if (SeasonData != null)
		{
			SeasonData.GetLegMatchData(message.LegMatchId)?.RefreshDangoOdds(message);
		}
	}

	public void OnRacingBetsCloseSettleMenu(int legMatchId)
	{
		if (SeasonData != null)
		{
			SeasonData.AddCloseSettleLegMatchId(legMatchId);
		}
	}

	public void RefreshLegMatchResult(MatchResult matchResult)
	{
		if (SeasonData == null)
		{
			return;
		}
		RacingBetsLegMatchData legMatchData = SeasonData.GetLegMatchData(matchResult.LegMatchId);
		if (legMatchData != null)
		{
			legMatchData.RefreshLegMatchResult(matchResult);
			if (matchResult.PromoteNum > 0)
			{
				legMatchData.ParentGroupMatchData.RefreshGroupMatchResult(matchResult);
			}
			CheckMatchRedDot();
		}
	}

	public RacingBetsSeasonData? GetRacingBetsSeasonData()
	{
		return SeasonData;
	}

	public void SetRacingBetsSeasonData(RacingBetsSeasonData data)
	{
		if (SeasonData != null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "SetRacingBetsSeasonData SeasonData is not undefined", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SeasonData = data;
		}
	}

	public RacingBetsLegMatchData? GetRacingBetsLegMatchData(int legMatchId)
	{
		if (SeasonData == null)
		{
			return null;
		}
		return SeasonData.GetLegMatchData(legMatchId);
	}

	public RacingBetLegMatchResultNotify? GetLegMatchResultData()
	{
		return LegMatchResult;
	}

	public void SetLegMatchResultData(RacingBetLegMatchResultNotify? data)
	{
		LegMatchResult = data;
	}

	public RacingBetsGroupMatchData? GetRacingBetsGroupMatchData(int matchId)
	{
		if (SeasonData == null)
		{
			return null;
		}
		return SeasonData.GetGroupMatchData(matchId);
	}

	public IReadOnlyList<RacingBettingGear>? GetRacingBetsGearList()
	{
		if (SeasonData == null)
		{
			return null;
		}
		return RacingBetsConfig.Instance.GetRacingBettingGearList(SeasonData.Id);
	}

	public List<RacingBetsBulletScreen> GetRacingBetsBulletScreen(ERacingBetsBulletScreenType bulletType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (SeasonData == null)
		{
			return new List<RacingBetsBulletScreen>();
		}
		List<RacingBetsBulletScreen> list = new List<RacingBetsBulletScreen>();
		foreach (RacingBetsBulletScreen racingBetsBulletScreen in RacingBetsConfig.Instance.GetRacingBetsBulletScreenList(SeasonData.Id))
		{
			RacingBetsBulletScreen current = racingBetsBulletScreen;
			if (current.Type == (int)bulletType)
			{
				if (current.DangoId == 0)
				{
					list.Add(current);
				}
				else if (GetDungeonDangoInfo(current.DangoId) != null)
				{
					list.Add(current);
				}
			}
		}
		return list;
	}

	public bool IsFinalLegMatch(int legMatchId)
	{
		if (SeasonData == null)
		{
			return false;
		}
		return SeasonData.IsFinalLegMatch(legMatchId);
	}

	public void RacingBetsMatchStart(int legMatchId, RacingBetMatchActionResponse message)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (IsDungeonPlaying)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBets玩法重复开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsDungeonPlaying = true;
		DungeonMatchId = legMatchId;
		IsReplayDungeon = message.Replay;
		InitDungeonDangoInfo((IEnumerable<RacingBetsInstanceDangoInfo>)message.DangoInfo);
		RefreshDangoDungeonAudio(legMatchId);
		CommandQueue.Init();
		CommandQueue.BindCommandQueueEndCallBack((bool isAborted) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(OnDangoDungeonEnd(isAborted));
		});
		PushDungeonInitCommand(DungeonAllDangoList);
		PushOpenGamePlayViewCommand();
		for (int num = 0; num < message.Rounds.Count; num++)
		{
			RacingBetsMatchRoundInfo roundData = message.Rounds[num];
			RacingBetsMatchRoundRefresh(legMatchId, roundData, num == message.Rounds.Count - 1);
		}
		UniTaskExtensions.Forget(CommandQueue.Execute());
	}

	private void InitDungeonDangoInfo(IEnumerable<RacingBetsInstanceDangoInfo> dangoInfoList)
	{
		DungeonDangoSortList = new List<RacingBetsDungeonDangoInfo>();
		DungeonDangoMap.Clear();
		List<RacingBetsDungeonDangoInfo> list = new List<RacingBetsDungeonDangoInfo>();
		foreach (RacingBetsInstanceDangoInfo dangoInfo in dangoInfoList)
		{
			RacingBetsDungeonDangoInfo racingBetsDungeonDangoInfo = new RacingBetsDungeonDangoInfo(dangoInfo);
			DungeonDangoMap.Add(racingBetsDungeonDangoInfo.DangoId, racingBetsDungeonDangoInfo);
			if (racingBetsDungeonDangoInfo.IsAbuDango())
			{
				list.Add(racingBetsDungeonDangoInfo);
			}
			else
			{
				DungeonDangoSortList.Add(racingBetsDungeonDangoInfo);
			}
		}
		DungeonDangoSortList.Sort((RacingBetsDungeonDangoInfo a, RacingBetsDungeonDangoInfo b) => (a.CurPoint != b.CurPoint) ? b.CurPoint.CompareTo(a.CurPoint) : b.High.CompareTo(a.High));
		for (int num = 0; num < DungeonDangoSortList.Count; num++)
		{
			DungeonDangoSortList[num].Rank = num + 1;
		}
		DungeonAllDangoList = new List<RacingBetsDungeonDangoInfo>(DungeonDangoSortList);
		DungeonAllDangoList.AddRange(list);
	}

	public void RacingBetsMatchRoundRefresh(int legMatchId, RacingBetsMatchRoundInfo roundData, bool needRequireNextRound)
	{
		RacingBetsMatchRoundActionRefresh(roundData);
		if (roundData.IsFinalRound)
		{
			RefreshLegMatchResult(roundData.Result);
			RacingBetsLegMatchData legMatchData = SeasonData.GetLegMatchData(legMatchId);
			PushOpenRacingBetsDungeonResultViewCommand(legMatchData);
		}
		else if (needRequireNextRound)
		{
			PushRacingBetsNextRoundRequestCommand(SeasonData.Id, legMatchId, roundData.RoundRank + 1);
		}
	}

	public void RacingBetsMatchPreview(int legMatchId, RacingBetMatchInfoResponse message)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (IsDungeonPlaying)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBets玩法重复开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsDungeonPlaying = true;
		DungeonMatchId = legMatchId;
		InitDungeonDangoInfo((IEnumerable<RacingBetsInstanceDangoInfo>)message.DangoInfo);
		RefreshDangoDungeonAudio(legMatchId);
		CommandQueue.Init();
		CommandQueue.BindCommandQueueEndCallBack(OnDangoDungeonPreviewEnd);
		RacingBetsLegMatchData? racingBetsLegMatchData = GetRacingBetsLegMatchData(legMatchId);
		bool num = racingBetsLegMatchData != null && racingBetsLegMatchData.Type == 1;
		List<RacingBetsDungeonDangoInfo> list = new List<RacingBetsDungeonDangoInfo>();
		if (num)
		{
			foreach (RacingBetsDungeonDangoInfo dungeonAllDango in DungeonAllDangoList)
			{
				if (dungeonAllDango.IsAbuDango())
				{
					list.Add(dungeonAllDango);
				}
			}
		}
		else
		{
			list = DungeonAllDangoList;
		}
		PushDungeonInitCommand(list);
		PushOpenGamePlayerPreviewViewCommand(canCameraInput: true);
		UniTaskExtensions.Forget(CommandQueue.Execute());
	}

	public void RacingBetsMatchRoundActionRefresh(RacingBetsMatchRoundInfo roundData)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		foreach (RacingBetsInstanceRoundAction item in roundData.RoundAction)
		{
			RacingBetsCommandBase racingBetsCommandBase = null;
			RacingBetsRoundActionType actionType = item.ActionType;
			switch ((int)actionType)
			{
			case 0:
				racingBetsCommandBase = PushRacingBetsDungeonBeginCommand();
				break;
			case 1:
				racingBetsCommandBase = PushRacingBetsRoundStartCommand();
				break;
			case 2:
				racingBetsCommandBase = PushRacingBetsDangoRoundStartCommand(item.DangoStart.DangoId);
				break;
			case 3:
				racingBetsCommandBase = PushRacingBetsDiceCommand(roundData.RoundRank, new List<DangoIdToDiceNum>((IEnumerable<DangoIdToDiceNum>)item.DiceInfo.DiceInfo));
				break;
			case 4:
				racingBetsCommandBase = PushRacingBetsDangoMoveCommand(item.Move);
				break;
			case 5:
				racingBetsCommandBase = PushRacingBetsSkillCommand(item.Skill);
				break;
			case 6:
				racingBetsCommandBase = PushRacingBetsDangoChangeHighCommand(item.ChangeHigh);
				break;
			case 7:
				racingBetsCommandBase = PushRacingBetsChangeDangoCameraBlendCommand(item.CameraMove.DangoId);
				break;
			case 8:
				racingBetsCommandBase = PushRacingBetsDangoDestinationCommand(item.Destination.DangoId);
				break;
			case 9:
				racingBetsCommandBase = PushRacingBetsDangoRankChangeCommand(new List<int>((IEnumerable<int>)item.UpdateRank.DangoId));
				break;
			case 10:
				racingBetsCommandBase = PushRacingBetsDangoTransmitCommand(item.Transmit);
				break;
			case 12:
				racingBetsCommandBase = PushRacingBetsBlackHoleTransmitCommand(item.BlackHoleTransmit);
				break;
			case 11:
				racingBetsCommandBase = PushRacingBetsOrganEffectCommand(item.OrganEffect);
				break;
			}
			racingBetsCommandBase.ActionIndex = item.ActionIndex;
			racingBetsCommandBase.PushBulletScreenTimes(new List<BulletScreenTimes>((IEnumerable<BulletScreenTimes>)item.BulletScreenTimes));
		}
	}

	public bool RefreshBetsDangoRankInfo(List<int> dangoRankList)
	{
		bool flag = false;
		int num = 1;
		foreach (int dangoRank in dangoRankList)
		{
			if (DungeonDangoMap.TryGetValue(dangoRank, out RacingBetsDungeonDangoInfo value) && !value.IsAbuDango())
			{
				if (value.Rank != num)
				{
					flag = true;
				}
				value.LastRank = value.Rank;
				value.Rank = num;
				num++;
			}
		}
		if (flag)
		{
			DungeonDangoSortList.Sort((RacingBetsDungeonDangoInfo a, RacingBetsDungeonDangoInfo b) => a.Rank.CompareTo(b.Rank));
		}
		return flag;
	}

	private RacingBetsCommandBase PushDungeonInitCommand(List<RacingBetsDungeonDangoInfo> dangoInfoList)
	{
		int id = SeasonData.Id;
		IReadOnlyList<RacingBetMapPoint> racingBetMapPointList = RacingBetsConfig.Instance.GetRacingBetMapPointList(id);
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsInitDungeonCommand(dangoInfoList, racingBetMapPointList, id);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushOpenGamePlayViewCommand()
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateOpenRacingBetsGameplayView();
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushOpenGamePlayerPreviewViewCommand(bool canCameraInput = false)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateOpenRacingBetsGamePlayPreviewView(canCameraInput);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsDungeonBeginCommand()
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsDungeonBeginCommand();
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsRoundStartCommand()
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsRoundStartCommand();
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsDangoRoundStartCommand(int dangoId)
	{
		RacingBetsDangoRoundStartCommand racingBetsDangoRoundStartCommand = DangoDungeonCommandFactory.CreateRacingBetsDangoRoundStartCommand(dangoId);
		CommandQueue.AddCommand(racingBetsDangoRoundStartCommand);
		return racingBetsDangoRoundStartCommand;
	}

	private RacingBetsCommandBase PushRacingBetsDiceCommand(int round, List<DangoIdToDiceNum> dangoDiceList)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsDiceCommand(round, dangoDiceList);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsSkillCommand(RacingBetsDangoActionSkill skillAction)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsSkillCommand(skillAction);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsDangoMoveCommand(RacingBetsDangoActionMove moveAction)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsDangoMoveCommand(moveAction);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsDangoChangeHighCommand(RacingBetsDangoActionChangeHigh changeHighAction)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsDangoChangeHighCommand(changeHighAction);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsChangeDangoCameraBlendCommand(int dangoId)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsChangeDangoCameraBlendCommand(dangoId);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsNextRoundRequestCommand(int activityId, int legMatchId, int roundId)
	{
		RacingBetsNextRoundRequestCommand racingBetsNextRoundRequestCommand = DangoDungeonCommandFactory.CreateRacingBetsNextRoundRequestCommand(activityId, legMatchId, roundId);
		CommandQueue.AddCommand(racingBetsNextRoundRequestCommand);
		return racingBetsNextRoundRequestCommand;
	}

	private RacingBetsCommandBase PushOpenRacingBetsDungeonResultViewCommand(RacingBetsLegMatchData legMatchData)
	{
		OpenRacingBetsDungeonResultViewCommand openRacingBetsDungeonResultViewCommand = DangoDungeonCommandFactory.CreateOpenRacingBetsDungeonResultView(legMatchData);
		CommandQueue.AddCommand(openRacingBetsDungeonResultViewCommand);
		return openRacingBetsDungeonResultViewCommand;
	}

	private RacingBetsCommandBase PushRacingBetsDangoDestinationCommand(int dangoId)
	{
		RacingBetsDangoDestinationCommand racingBetsDangoDestinationCommand = DangoDungeonCommandFactory.CreateRacingBetsDangoDestinationCommand(dangoId);
		CommandQueue.AddCommand(racingBetsDangoDestinationCommand);
		return racingBetsDangoDestinationCommand;
	}

	private RacingBetsCommandBase PushRacingBetsDangoRankChangeCommand(List<int> rankList)
	{
		RacingBetsDangoRankChangeCommand racingBetsDangoRankChangeCommand = DangoDungeonCommandFactory.CreateRacingBetsDangoRankChangeCommand(rankList);
		CommandQueue.AddCommand(racingBetsDangoRankChangeCommand);
		return racingBetsDangoRankChangeCommand;
	}

	private RacingBetsCommandBase PushRacingBetsDangoTransmitCommand(RacingBetsDangoActionTransmit transmitAction)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsDangoTransmitCommand(transmitAction);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsBlackHoleTransmitCommand(RacingBetsDangoActionBlackHoleTransmit transmitAction)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsBlackHoleTransmitCommand(transmitAction);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	private RacingBetsCommandBase PushRacingBetsOrganEffectCommand(RacingBetsOrganEffect organEffectAction)
	{
		RacingBetsCommandBase racingBetsCommandBase = DangoDungeonCommandFactory.CreateRacingBetsOrganEffectCommand(organEffectAction);
		CommandQueue.AddCommand(racingBetsCommandBase);
		return racingBetsCommandBase;
	}

	[AsyncStateMachine(typeof(_003COnDangoDungeonEnd_003Ed__53))]
	public UniTask OnDangoDungeonEnd(bool isAborted)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDangoDungeonEnd_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDangoDungeonEnd_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnDangoDungeonPreviewEnd(bool isAborted)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (LeaveDungeonOnEnd)
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
		}
	}

	public void CloseDangoGamePlayPreviewView()
	{
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsGamePlayPreviewView.ToString(), show: true);
		UiSceneDangoActorManager.SetAllActorVisible(visible: true);
		RefreshDangoActivityAudio();
		UiManager.Instance.CloseView(EUiViewName.RacingBetsGamePlayPreviewView, (bool _) =>
		{
			ClearDungeonEffects();
			IsDungeonPlaying = false;
			HideAllDangoEntity();
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.RacingBetsGamePlayPreviewView.ToString(), show: false);
		});
	}

	private void HideAllDangoEntity()
	{
		ChessModel.Instance.ClearAll();
		foreach (RacingBetsDungeonDangoInfo value in DungeonDangoMap.Values)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(value.EntityId);
			if (entity != null)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entity.Entity, enable: false, "RacingBetsModel inactive dango");
			}
		}
	}

	public void RacingBetsAbortDungeon()
	{
		CommandQueue?.Abort();
	}

	private void RefreshDangoDungeonAudio(int dungeonMatchId)
	{
		RacingBetsLegMatchData legMatchData = SeasonData.GetLegMatchData(dungeonMatchId);
		if (legMatchData.GroupMatchType == ERacingBetsGroupMatchType.Final)
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.RaceFinals.ToString(), true);
		}
		else if (legMatchData.Type == 1)
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.RaceGroupStage.ToString(), true);
		}
		else
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.RaceMatchPoint.ToString(), true);
		}
	}

	private void RefreshDangoActivityAudio()
	{
		if (SeasonData.GetCurLegMatchData().GetLegMatchState() == ERacingBetsLegMatchState.EndOfMatch)
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.RaceFinals.ToString(), true);
		}
		else
		{
			AudioSystem.Instance.SetState("dungeon_2_3_race_music", ERacingBetsAudioState.None.ToString(), true);
		}
	}

	public List<RacingBetsDungeonDangoInfo> GetDungeonRankDangoList()
	{
		return DungeonDangoSortList;
	}

	public List<RacingBetsDungeonDangoInfo> GetDungeonDangoListForGamePreview(RacingBetsLegMatchData legMatchData)
	{
		if (legMatchData.Type == 2)
		{
			return GetDungeonRankDangoList();
		}
		List<RacingBetsDungeonDangoInfo> list = new List<RacingBetsDungeonDangoInfo>();
		foreach (IRacingBetsDangoActorData allDangoActorData in legMatchData.GetAllDangoActorDataList())
		{
			if (!allDangoActorData.IsAbuDango)
			{
				RacingBetsDungeonDangoInfo dungeonDangoInfo = GetDungeonDangoInfo(allDangoActorData.DangoId);
				if (dungeonDangoInfo != null)
				{
					list.Add(dungeonDangoInfo);
				}
			}
		}
		return list;
	}

	public RacingBetsDungeonDangoInfo? GetDungeonDangoInfo(int dangoId)
	{
		if (DungeonDangoMap.TryGetValue(dangoId, out RacingBetsDungeonDangoInfo value))
		{
			return value;
		}
		return null;
	}

	public int GetDungeonDangoEntityId(int dangoId)
	{
		if (!DungeonDangoMap.TryGetValue(dangoId, out RacingBetsDungeonDangoInfo value))
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "团子副本无团子数据", new ReadOnlySpan<(string, object)>(("dangoId", (object)dangoId)));
			return 0;
		}
		return (int)value.EntityId;
	}

	public bool IsDungeonBettingDango(int dangoId)
	{
		RacingBetsLegMatchData racingBetsLegMatchData = GetRacingBetsLegMatchData(DungeonMatchId);
		if (racingBetsLegMatchData == null)
		{
			return false;
		}
		return racingBetsLegMatchData.BetDangoId == dangoId;
	}

	public int GetCommandActionIndex()
	{
		return CommandQueue.CurCommandActionIndex;
	}

	[AsyncStateMachine(typeof(_003CLoadDiceMaterialParameterCollection_003Ed__66))]
	public UniTask<UMaterialParameterCollection> LoadDiceMaterialParameterCollection()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDiceMaterialParameterCollection_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UMaterialParameterCollection>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDiceMaterialParameterCollection_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckInRacingBetsDungeon()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		if (instance != null)
		{
			Nullable config = instance.GetConfig(CreatureModel.Instance.GetInstanceId());
			int? num;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
			if (num == 31)
			{
				return GameModeController.Instance.IsInInstance();
			}
		}
		return false;
	}

	public void AddDungeonEffectHandle(int effectId)
	{
		if (effectId != 0)
		{
			DungeonEffectHandles.Add(effectId);
		}
	}

	public void AddPointEffect(int pointId, IRacingBetsEffectData effectData)
	{
		if (effectData.Handle != 0)
		{
			if (!DungeonPointEffectMap.TryGetValue(pointId, out List<IRacingBetsEffectData> value))
			{
				value = new List<IRacingBetsEffectData>();
				DungeonPointEffectMap[pointId] = value;
			}
			value.Add(effectData);
		}
	}

	public void RefreshPointDynamicEffect(int pointId)
	{
		if (!DungeonPointEffectMap.TryGetValue(pointId, out List<IRacingBetsEffectData> value) || value.Count == 0)
		{
			return;
		}
		IRacingBetsEffectData racingBetsEffectData = null;
		foreach (IRacingBetsEffectData item in value)
		{
			if (EffectSystem.Instance.IsValid(item.Handle) && item.Type == ERacingBetsEffectType.Dynamic)
			{
				racingBetsEffectData = item;
				break;
			}
		}
		if (racingBetsEffectData != null && ChessModel.Instance.GetChessboardPoint(pointId) is StackableChessboardPoint stackableChessboardPoint)
		{
			bool flag = stackableChessboardPoint.HasItem();
			EffectSystem.Instance.SetEffectHidden(racingBetsEffectData.Handle, flag, $"[RefreshPointDynamicEffect] Point {pointId} has item: {flag}");
		}
	}

	public void SetActivePointEffect(int pointId, ERacingBetsEffectType type, bool isActive)
	{
		if (!DungeonPointEffectMap.TryGetValue(pointId, out List<IRacingBetsEffectData> value) || value.Count == 0)
		{
			return;
		}
		IRacingBetsEffectData racingBetsEffectData = null;
		foreach (IRacingBetsEffectData item in value)
		{
			if (EffectSystem.Instance.IsValid(item.Handle) && item.Type == type)
			{
				racingBetsEffectData = item;
				break;
			}
		}
		if (racingBetsEffectData != null)
		{
			EffectSystem.Instance.SetEffectHidden(racingBetsEffectData.Handle, !isActive, $"[SetActivePointDynamicEffect] Point {pointId} is active: {isActive}");
		}
	}

	public void RefreshPointsDynamicEffects(List<int> pointIds)
	{
		foreach (int item in new HashSet<int>(pointIds))
		{
			RefreshPointDynamicEffect(item);
		}
	}

	public IRacingBetsEffectData? GetPointEffectByType(int pointId, ERacingBetsEffectType type)
	{
		if (!DungeonPointEffectMap.TryGetValue(pointId, out List<IRacingBetsEffectData> value) || value.Count == 0)
		{
			return null;
		}
		foreach (IRacingBetsEffectData item in value)
		{
			if (item.Type == type)
			{
				return item;
			}
		}
		return null;
	}

	private void ClearDungeonEffects()
	{
		foreach (int dungeonEffectHandle in DungeonEffectHandles)
		{
			if (EffectSystem.Instance.IsValid(dungeonEffectHandle))
			{
				EffectSystem.Instance.StopEffectById(dungeonEffectHandle, "[RacingBetsModel.ClearDungeonEffects]", immediately: true);
			}
		}
		DungeonEffectHandles.Clear();
		DungeonPointEffectMap.Clear();
	}

	public bool GetIsFromActivityOpenDungeon()
	{
		bool isFromActivityOpenDungeon = IsFromActivityOpenDungeon;
		IsFromActivityOpenDungeon = false;
		return isFromActivityOpenDungeon;
	}

	public void SetIsFromActivityOpenDungeon()
	{
		IsFromActivityOpenDungeon = true;
	}

	public List<IRacingBetsRankData> GetRankData()
	{
		return RankData;
	}

	public IRacingBetsSelfRankData? GetSelfRank()
	{
		return SelfRankData;
	}

	public void RacingBetsRankRefresh(RacingBetsRankResponse data)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		RankData = new List<IRacingBetsRankData>();
		if (data.SelfData == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "团子排行榜数据异常，没有自身数据", new ReadOnlySpan<(string, object)>(("data", (object)data)));
			return;
		}
		RacingBetsRankStatus status = data.Status;
		SelfRankData = new RacingBetsSelfRankData
		{
			RankStatus = status,
			RankNum = 0,
			HeadIcon = data.SelfData.HeadIcon,
			Name = data.SelfData.Name,
			HitNum = data.SelfData.HitNum,
			CashNum = data.SelfData.Cash
		};
		if ((int)status == 2)
		{
			SelfRankData.RankNum = data.PercentScore;
		}
		int? num = PlayerInfoModel.Instance?.GetId();
		foreach (RacingBetRankPlayerInfo item in data.PlayerInfo)
		{
			RacingBetsRankData racingBetsRankData = new RacingBetsRankData
			{
				PlayerId = item.PlayerId,
				PlayerHeadPhoto = item.HeadIcon,
				RankNum = item.Rank,
				Name = item.Name,
				HitNum = item.HitNum,
				CashNum = item.Cash
			};
			if ((int)status == 0 && racingBetsRankData.PlayerId == num)
			{
				SelfRankData.RankNum = racingBetsRankData.RankNum;
			}
			RankData.Add(racingBetsRankData);
		}
	}

	public List<RacingBetsLegMatchData>? GetRacingBetsHistoryData()
	{
		if (SeasonData == null)
		{
			return null;
		}
		List<RacingBetsLegMatchData>? reverseLegMatchList = SeasonData.GetReverseLegMatchList();
		List<RacingBetsLegMatchData> list = new List<RacingBetsLegMatchData>();
		foreach (RacingBetsLegMatchData item in reverseLegMatchList)
		{
			if (item.GetLegMatchState() != ERacingBetsLegMatchState.NotOpen)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void SetViewRedDotState(ELocalStoragePlayerKey localStorageKey)
	{
		RacingBetsRedDotState racingBetsRedDotState = LocalStorage.GetPlayer<RacingBetsRedDotState>(localStorageKey);
		if (racingBetsRedDotState != null)
		{
			racingBetsRedDotState.HasViewed = true;
		}
		else
		{
			racingBetsRedDotState = CreateDefaultRedDotState();
		}
		LocalStorage.SetPlayer(localStorageKey, racingBetsRedDotState);
	}

	public RacingBetsRedDotState CreateDefaultRedDotState()
	{
		return new RacingBetsRedDotState
		{
			HasViewed = true,
			LastViewedData = 0L
		};
	}

	private static object? GetSettlementMainViewRecordRaw()
	{
		return LocalStorage.GetPlayer<object>(ELocalStoragePlayerKey.RacingBetsSettlementMainViewRecord);
	}

	private static IRacingBetsSettlementMainViewRecord? ParseSettlementMainViewRecord(object? raw)
	{
		if (raw == null || !(raw is Dictionary<string, object> dictionary))
		{
			return null;
		}
		if (!dictionary.TryGetValue("SeasonId", out var value) || !(value is int seasonId))
		{
			return null;
		}
		if (!dictionary.TryGetValue("ViewedLegMatchIds", out var value2) || !(value2 is IList list))
		{
			return null;
		}
		List<int> list2 = new List<int>();
		foreach (object item2 in list)
		{
			if (item2 is int item)
			{
				list2.Add(item);
			}
		}
		return new RacingBetsSettlementMainViewRecord
		{
			SeasonId = seasonId,
			ViewedLegMatchIds = list2
		};
	}

	public bool HasViewedSettlementMainView(int seasonId, int legMatchId)
	{
		IRacingBetsSettlementMainViewRecord racingBetsSettlementMainViewRecord = ParseSettlementMainViewRecord(GetSettlementMainViewRecordRaw());
		if (racingBetsSettlementMainViewRecord == null || racingBetsSettlementMainViewRecord.SeasonId != seasonId)
		{
			return false;
		}
		return racingBetsSettlementMainViewRecord.ViewedLegMatchIds.Contains(legMatchId);
	}

	public void MarkSettlementMainViewViewed(int seasonId, int legMatchId)
	{
		IRacingBetsSettlementMainViewRecord racingBetsSettlementMainViewRecord = ParseSettlementMainViewRecord(GetSettlementMainViewRecordRaw());
		if (racingBetsSettlementMainViewRecord == null || racingBetsSettlementMainViewRecord.SeasonId != seasonId)
		{
			racingBetsSettlementMainViewRecord = new RacingBetsSettlementMainViewRecord
			{
				SeasonId = seasonId,
				ViewedLegMatchIds = new List<int>()
			};
		}
		if (!racingBetsSettlementMainViewRecord.ViewedLegMatchIds.Contains(legMatchId))
		{
			racingBetsSettlementMainViewRecord.ViewedLegMatchIds.Add(legMatchId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsSettlementMainViewRecord, racingBetsSettlementMainViewRecord);
		}
	}

	private static object? GetBettingMainViewRecordRaw()
	{
		return LocalStorage.GetPlayer<object>(ELocalStoragePlayerKey.RacingBetsBettingMainViewRecord);
	}

	public bool HasEnteredBettingMainView(int seasonId, int legMatchId)
	{
		IRacingBetsSettlementMainViewRecord racingBetsSettlementMainViewRecord = ParseSettlementMainViewRecord(GetBettingMainViewRecordRaw());
		if (racingBetsSettlementMainViewRecord == null || racingBetsSettlementMainViewRecord.SeasonId != seasonId)
		{
			return false;
		}
		return racingBetsSettlementMainViewRecord.ViewedLegMatchIds.Contains(legMatchId);
	}

	public void MarkBettingMainViewEntered(int seasonId, int legMatchId)
	{
		IRacingBetsSettlementMainViewRecord racingBetsSettlementMainViewRecord = ParseSettlementMainViewRecord(GetBettingMainViewRecordRaw());
		if (racingBetsSettlementMainViewRecord == null || racingBetsSettlementMainViewRecord.SeasonId != seasonId)
		{
			racingBetsSettlementMainViewRecord = new RacingBetsSettlementMainViewRecord
			{
				SeasonId = seasonId,
				ViewedLegMatchIds = new List<int>()
			};
		}
		if (!racingBetsSettlementMainViewRecord.ViewedLegMatchIds.Contains(legMatchId))
		{
			racingBetsSettlementMainViewRecord.ViewedLegMatchIds.Add(legMatchId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsBettingMainViewRecord, racingBetsSettlementMainViewRecord);
		}
	}

	private void SetRankRedDotTimer(int delayTime)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		RankTimerHandle = TimerSystem.RealTimeInstance.EmitOnTime((TTimerAction)((float _) =>
		{
			CheckRankRedDot();
		}), (double)(delayTime * TimeUtil.Instance.InverseMillisecond + 20), (Stat)null, (string)null, true, 1f);
	}

	private void RemoveRankTimer()
	{
		if (RankTimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(RankTimerHandle);
			RankTimerHandle = null;
		}
	}

	public void CheckRankRedDot()
	{
		if (SeasonData == null)
		{
			return;
		}
		RemoveRankTimer();
		RacingBetsRedDotState racingBetsRedDotState = LocalStorage.GetPlayer<RacingBetsRedDotState>(ELocalStoragePlayerKey.RacingBetsRankViewRecord) ?? Instance.CreateDefaultRedDotState();
		(int, int) curLegMatchRankOpenTime = SeasonData.GetCurLegMatchRankOpenTime();
		int item = curLegMatchRankOpenTime.Item1;
		int item2 = curLegMatchRankOpenTime.Item2;
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		bool hasViewed = racingBetsRedDotState.HasViewed;
		long lastViewedData = racingBetsRedDotState.LastViewedData;
		if (item > lastViewedData)
		{
			if ((double)item > serverTimeStamp)
			{
				SetRankRedDotTimer((int)((double)item - serverTimeStamp + 1.0));
				return;
			}
			racingBetsRedDotState.HasViewed = false;
			racingBetsRedDotState.LastViewedData = item;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsRankViewRecord, racingBetsRedDotState);
			EventSystem.Instance.Emit(EEventName.OnRacingBetsRedDotUpdate);
			if (item2 != 0 && (double)item2 > serverTimeStamp)
			{
				SetRankRedDotTimer((int)((double)item2 - serverTimeStamp + 1.0));
			}
		}
		else if (hasViewed && item2 != 0 && (double)item2 > serverTimeStamp)
		{
			SetRankRedDotTimer((int)((double)item2 - serverTimeStamp + 1.0));
		}
	}

	public void CheckMatchRedDot()
	{
		if (SeasonData != null)
		{
			RacingBetsRedDotState racingBetsRedDotState = LocalStorage.GetPlayer<RacingBetsRedDotState>(ELocalStoragePlayerKey.RacingBetsMatchViewRecord) ?? Instance.CreateDefaultRedDotState();
			int num = 0;
			RacingBetsLegMatchData curLegMatchData = SeasonData.GetCurLegMatchData();
			if (curLegMatchData != null)
			{
				int id = curLegMatchData.Id;
				num = ((!curLegMatchData.IsLegMatchFinished()) ? Math.Max(0, id - 1) : id);
			}
			if (!racingBetsRedDotState.HasViewed || num > racingBetsRedDotState.LastViewedData)
			{
				racingBetsRedDotState.HasViewed = false;
				racingBetsRedDotState.LastViewedData = num;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsMatchViewRecord, racingBetsRedDotState);
				EventSystem.Instance.Emit(EEventName.OnRacingBetsRedDotUpdate);
			}
		}
	}

	public int GetRacingBetsBulletScreenAlpha()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.RacingBetsBulletScreenAlphaRecord, 100);
	}

	public void SetRacingBetsBulletScreenAlpha(int alpha)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsBulletScreenAlphaRecord, alpha);
	}

	public int GetRacingBetsBulletScreenShowType()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.RacingBetsBulletScreenShowTypeRecord, 2);
	}

	public void SetRacingBetsBulletScreenShowType(int showType)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsBulletScreenShowTypeRecord, showType);
	}

	public void SetVisionValue(int rayTracingValue, int dlssValue)
	{
		RayTracingShadowsValueInternal = rayTracingValue;
		DlssValueInternal = dlssValue;
	}

	public List<int> GetAdvanceMatchDangoList(ERacingBetsMatchTableType matchType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		RacingBetsMatch value = RacingBetsConfig.Instance.GetMatchTableConfigById((int)matchType).Value;
		int[] advancedDangoIdSourceGroupMatchListArray = value.GetAdvancedDangoIdSourceGroupMatchListArray();
		foreach (int matchId in advancedDangoIdSourceGroupMatchListArray)
		{
			RacingBetsGroupMatchData racingBetsGroupMatchData = GetRacingBetsGroupMatchData(matchId);
			list.AddRange(racingBetsGroupMatchData.GetPromoteDangoList());
		}
		return list;
	}

	public static RacingBetsModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RacingBetsModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RacingBetsModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
