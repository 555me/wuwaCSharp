using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;
using AkiClient.Game.Aki.Character.NPC.RoleNPC;
using AkiClient.Game.Aki.Character.Role.Common.ABP_Gameplay;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class GuessJokerGamePlayModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseGamePlayViewAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerGamePlayModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayModel guessJokerGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UiManager.Instance.CloseViewAsync(EUiViewName.GuessJokerGamePlayView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseGamePlayViewAsync_003Ed__52>(ref val, ref this);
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
				guessJokerGamePlayModel.GameEnd();
				guessJokerGamePlayModel.GamePlayView = null;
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
	private struct _003COpenSelectRoleView_003Ed__111 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int levelId;

		public GuessJokerGamePlayModel _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayModel guessJokerGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				if (SpringManorModel.Instance.ActivityData != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.GuessJokerSelectRoleView, (levelId == 0) ? guessJokerGamePlayModel.LevelId : levelId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenSelectRoleView_003Ed__111>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				val.GetResult();
				guessJokerGamePlayModel.ShowAllGuessJokerNpc();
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
	private struct _003CRematchGame_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerGamePlayModel _003C_003E4__this;

		public JokerGuessInitGame response;

		public int levelId;

		public string serverTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayModel guessJokerGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (guessJokerGamePlayModel.GamePlayView == null)
					{
						goto IL_0074;
					}
					UniTask val = guessJokerGamePlayModel.CloseGamePlayViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRematchGame_003Ed__34>(ref val2, ref this);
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
				goto IL_0074;
				IL_0074:
				guessJokerGamePlayModel.ClearData();
				guessJokerGamePlayModel.EnterGame(response, levelId, serverTime);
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

	private GuessJokerStageFsm GuessJokerFsm;

	private bool InGamePlay;

	public bool IsExit;

	private GuessJokerGamePlayView GamePlayView;

	private TimerHandle? GamePlayTimerHandle;

	private TimerHandle? NpcSitTimerHandle;

	private int LevelId = -1;

	private string S_Track_Id = "";

	private int RoleId = -1;

	public bool IsFinish;

	private GuessJokerRoleData AiRoleData;

	private GuessJokerRoleData PlayerRoleData;

	private readonly Dictionary<int, GuessJokerCardData> CardDataMap = new Dictionary<int, GuessJokerCardData>();

	public int RoundNumber;

	private readonly List<JokerGuessOp> TaskDataList = new List<JokerGuessOp>();

	public EGuessJokerPlayerType FirstPlayerTurn = EGuessJokerPlayerType.Ai;

	private EGuessJokerPlayerType Winner = EGuessJokerPlayerType.Ai;

	private GuessJokerActionRunner<GuessJokerActionBase> ActionRunner;

	private GuessJokerPlotActionRunner PlotActionRunner;

	public bool ShowInitialNoPairTip = true;

	private readonly Dictionary<int, int> LastUsedPlotIdMap = new Dictionary<int, int>();

	private GuessJokerDialogLogic ActiveDialogLogic;

	private int? PlayerDrawnCardId;

	private int? AiDrawnCardId;

	private readonly Dictionary<EGuessJokerPlayerType, bool> RoundStartTipShownMap = new Dictionary<EGuessJokerPlayerType, bool>();

	private readonly HashSet<int> HiddenGuessJokerNpcSet = new HashSet<int>();

	private readonly HashSet<int> PendingNpcSitSet = new HashSet<int>();

	public bool IsShowAiCards;

	private static GuessJokerGamePlayModel? _Instance;

	public bool InGame => InGamePlay;

	public int EntityId
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(RoleId);
			if (!jokerAiConfigByRoleId.HasValue)
			{
				return -1;
			}
			GuessJokerAiConfig value = jokerAiConfigByRoleId.Value;
			return value.NpcId;
		}
	}

	public static GuessJokerGamePlayModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<GuessJokerLevel> jokerLevelList = GuessJokerConfig.Instance.GetJokerLevelList();
		if (jokerLevelList.Count == 0)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker初始化失败：关卡配置表为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		GuessJokerLevel val = jokerLevelList[0];
		LevelId = val.Id;
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.PlotSequenceEnd, (Action)OnPlotSequenceEnd);
		PendingNpcSitSet.Clear();
		return true;
	}

	private void OnPlotSequenceEnd()
	{
		if (GetGamePlayView() != null)
		{
			OpenGamePlayView();
		}
	}

	public void InitGame()
	{
		InGamePlay = true;
		CardDataMap.Clear();
		RoundStartTipShownMap.Clear();
	}

	public void EnterGame(JokerGuessInitGame response, int levelId, string serverTime)
	{
		if (SpringManorModel.Instance.ActivityData == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker进入游戏失败：活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (InGamePlay)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker进入游戏失败：游戏已经开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InitGame();
		InitData(response, levelId, serverTime);
		InitStateMachine();
		ChangeState(EGuessJokerCardStateType.GameStart);
		InitTimerSystem();
	}

	public void NextRound()
	{
		RoundNumber++;
		RoundStartTipShownMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CRematchGame_003Ed__34))]
	public UniTask RematchGame(JokerGuessInitGame response, int levelId, string serverTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRematchGame_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.response = response;
		obj.levelId = levelId;
		obj.serverTime = serverTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRematchGame_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ExitGame()
	{
		if (!IsExit)
		{
			IsExit = true;
			ChangeState(EGuessJokerCardStateType.GameExit);
		}
	}

	public void GameEnd()
	{
		SetNpcPokerState(EPokerStateType.Idel);
		UiCameraModel.Instance.EnablePlayerActor();
		ClearData();
	}

	public void SettleGameClear()
	{
		InGamePlay = false;
	}

	public void InitData(JokerGuessInitGame gameData, int levelId, string serverTime)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		LevelId = levelId;
		S_Track_Id = serverTime;
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(levelId);
		if (!jokerLevelById.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker初始化数据失败：关卡配置不存在", new ReadOnlySpan<(string, object)>(("levelId", (object)levelId)));
			return;
		}
		GuessJokerLevel value = jokerLevelById.Value;
		RoleId = value.AiRole;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("levelId", levelId);
		buffer[1] = ("RoleId", RoleId);
		instance.Info((ELogModule)322, (ELogAuthor)79, "GuessJoker初始化Npc roleId", (ReadOnlySpan<(string, object)>)buffer);
		if (gameData.AiHandCards != null && gameData.AiHandCards.CardIds != null)
		{
			foreach (int cardId in gameData.AiHandCards.CardIds)
			{
				GuessJokerCardData guessJokerCardData = new GuessJokerCardData(cardId);
				guessJokerCardData.SetBelongPlayerType(EGuessJokerPlayerType.Ai);
				CardDataMap[cardId] = guessJokerCardData;
			}
			Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "GuessJoker初始化AI手牌", new ReadOnlySpan<(string, object)>(("cardIdList", (object)string.Join(",", (IEnumerable<int>)gameData.AiHandCards.CardIds))));
		}
		if (gameData.PlayerHandCards != null && gameData.PlayerHandCards.CardIds != null)
		{
			foreach (int cardId2 in gameData.PlayerHandCards.CardIds)
			{
				GuessJokerCardData guessJokerCardData2 = new GuessJokerCardData(cardId2);
				guessJokerCardData2.SetBelongPlayerType(EGuessJokerPlayerType.Me);
				CardDataMap[cardId2] = guessJokerCardData2;
			}
			Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "GuessJoker初始化玩家手牌", new ReadOnlySpan<(string, object)>(("cardIdList", (object)string.Join(",", (IEnumerable<int>)gameData.PlayerHandCards.CardIds))));
		}
		RoundNumber = 0;
		FirstPlayerTurn = GuessJokerUtils.ServerPlayerTransToClient(gameData.FirstActor);
		value = jokerLevelById.Value;
		int initHP = value.InitHP;
		AiRoleData = new GuessJokerRoleData(EGuessJokerPlayerType.Ai, initHP);
		PlayerRoleData = new GuessJokerRoleData(EGuessJokerPlayerType.Me, initHP);
		IsFinish = SpringManorModel.Instance.ActivityData.GetGuessJokerGameData(LevelId)?.FirstPass ?? false;
		ShowInitialNoPairTip = !CheckPlayerHasPair(EGuessJokerPlayerType.Ai) || !CheckPlayerHasPair(EGuessJokerPlayerType.Me);
	}

	public GuessJokerCardData GetBlankCardData()
	{
		foreach (GuessJokerCardData value in CardDataMap.Values)
		{
			if (value.Type == EGuessJokerCardType.Blank)
			{
				return value;
			}
		}
		return null;
	}

	public int GetJokerCardId()
	{
		foreach (GuessJokerCardData value in CardDataMap.Values)
		{
			if (value.Type == EGuessJokerCardType.Joker)
			{
				return value.Id;
			}
		}
		Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker获取鬼牌失败：鬼牌数据不存在", default(ReadOnlySpan<(string, object)>));
		return -1;
	}

	public void RemoveCardData(int[] cardIdList)
	{
		foreach (int key in cardIdList)
		{
			if (CardDataMap.TryGetValue(key, out GuessJokerCardData _))
			{
				CardDataMap.Remove(key);
			}
		}
	}

	public void ClearData()
	{
		InGamePlay = false;
		IsExit = false;
		CardDataMap.Clear();
		ActionRunner?.Destroy();
		ActionRunner = null;
		PlotActionRunner?.Destroy();
		PlotActionRunner = null;
		ClearTimerHandle();
		AiRoleData = null;
		PlayerRoleData = null;
		ShowInitialNoPairTip = true;
		RoleId = -1;
		S_Track_Id = "";
		LastUsedPlotIdMap.Clear();
		ActiveDialogLogic?.Clear();
		ActiveDialogLogic = null;
		PlayerDrawnCardId = null;
		AiDrawnCardId = null;
		GuessJokerFsm = null;
	}

	private void InitTimerSystem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (GamePlayTimerHandle != null)
		{
			ClearTimerHandle();
		}
		GamePlayTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)GamePlayTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void GamePlayTick(float deltaTime)
	{
		GuessJokerFsm.Tick(deltaTime);
		ActionRunner?.Tick(deltaTime);
		PlotActionRunner?.Tick(deltaTime);
	}

	private void NpcSitTick(float deltaTime)
	{
		ProcessPendingNpcSit();
	}

	private void ClearTimerHandle()
	{
		if (GamePlayTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(GamePlayTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(GamePlayTimerHandle);
			GamePlayTimerHandle = null;
		}
		if (NpcSitTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(NpcSitTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(NpcSitTimerHandle);
			NpcSitTimerHandle = null;
		}
	}

	public void InitStateMachine()
	{
		GuessJokerFsm = new GuessJokerStageFsm();
		GuessJokerFsm.Init();
	}

	public void ChangeState(EGuessJokerCardStateType state)
	{
		GuessJokerFsm.ChangeState(state);
	}

	public void OpenGamePlayView(Action finishCallback = null)
	{
		UiCameraModel.Instance.DisablePlayerActor();
		UiManager.Instance.OpenView(EUiViewName.GuessJokerGamePlayView, EntityId, (bool isSuccess, int viewId) =>
		{
			if (!isSuccess)
			{
				Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker打开游戏界面失败", default(ReadOnlySpan<(string, object)>));
				ExitGame();
			}
			else
			{
				GamePlayView = UiManager.Instance.GetView(viewId) as GuessJokerGamePlayView;
				if (ActionRunner == null)
				{
					ActionRunner = new GuessJokerActionRunner<GuessJokerActionBase>();
				}
				if (PlotActionRunner == null)
				{
					PlotActionRunner = new GuessJokerPlotActionRunner();
				}
				SetNpcPokerState(EPokerStateType.Idel);
				finishCallback?.Invoke();
			}
		});
	}

	[AsyncStateMachine(typeof(_003CCloseGamePlayViewAsync_003Ed__52))]
	public UniTask CloseGamePlayViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseGamePlayViewAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseGamePlayViewAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public GuessJokerGamePlayView GetGamePlayView()
	{
		if (GamePlayView == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker获取游戏界面失败：游戏界面未打开", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return GamePlayView;
	}

	public void PushActions(IReadOnlyList<GuessJokerActionBase> actions)
	{
		if (ActionRunner == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker PushActions Fail：ActionRunner is undefined", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ActionRunner.PushActions(actions);
		}
	}

	public void PushPlotActions(GuessJokerPlotAction[] actions)
	{
		if (PlotActionRunner == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker PushPlotActions Fail：PlotActionRunner is undefined", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			PlotActionRunner.PushPlotActions(actions);
		}
	}

	public void SetWinner(JokerGuessActor winner)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Winner = GuessJokerUtils.ServerPlayerTransToClient(winner);
	}

	public EGuessJokerPlayerType GetWinner()
	{
		return Winner;
	}

	public int GetLevelId()
	{
		return LevelId;
	}

	public void UpdateTaskData(IEnumerable<JokerGuessOp> taskList)
	{
		TaskDataList.Clear();
		TaskDataList.AddRange(taskList);
		EventSystem.Instance.Emit(EEventName.GuessJokerCardUpdateTaskData);
	}

	public List<JokerGuessOp> GetTaskDataList()
	{
		List<JokerGuessOp> result = new List<JokerGuessOp>(TaskDataList);
		TaskDataList.Clear();
		return result;
	}

	private bool CheckPlayerHasPair(EGuessJokerPlayerType playerType)
	{
		List<GuessJokerCardData> handCardsByPlayer = GetHandCardsByPlayer(playerType);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GuessJokerCardData item in handCardsByPlayer)
		{
			int value = item.Value;
			if (!hashSet.Contains(value))
			{
				hashSet.Add(value);
				continue;
			}
			return true;
		}
		return false;
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public GuessJokerRoleData GetRoleData(EGuessJokerPlayerType playerType)
	{
		if (playerType == EGuessJokerPlayerType.Ai)
		{
			if (AiRoleData == null)
			{
				Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker获取角色数据失败：AI角色数据不存在", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return AiRoleData;
		}
		if (PlayerRoleData == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker获取角色数据失败：玩家角色数据不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return PlayerRoleData;
	}

	public void UpdateHp(EGuessJokerPlayerType playerType, int value)
	{
		GetRoleData(playerType).SetHp(value);
	}

	public List<IPlayCardInfo> GetPlayerPlayCardIdList()
	{
		List<GuessJokerCardData> handCardsByPlayer = GetHandCardsByPlayer(EGuessJokerPlayerType.Me);
		Dictionary<int, List<GuessJokerCardData>> dictionary = new Dictionary<int, List<GuessJokerCardData>>();
		foreach (GuessJokerCardData item in handCardsByPlayer)
		{
			int value = item.Value;
			if (!dictionary.ContainsKey(value))
			{
				dictionary[value] = new List<GuessJokerCardData>();
			}
			dictionary[value].Add(item);
		}
		List<IPlayCardInfo> list = new List<IPlayCardInfo>();
		foreach (KeyValuePair<int, List<GuessJokerCardData>> item2 in dictionary)
		{
			List<GuessJokerCardData> value2 = item2.Value;
			int count = value2.Count;
			if (count < 2)
			{
				continue;
			}
			if (count > 2)
			{
				for (int num = value2.Count - 1; num >= 0; num--)
				{
					if (value2[num].Type == EGuessJokerCardType.Blank)
					{
						value2.RemoveAt(num);
					}
				}
			}
			List<int> list2 = new List<int>();
			foreach (GuessJokerCardData item3 in value2)
			{
				list2.Add(item3.Id);
			}
			list.Add(new PlayCardInfo
			{
				Value = item2.Key,
				CardIdList = list2.ToArray()
			});
		}
		return list;
	}

	public List<GuessJokerCardData> GetAllCardDataList()
	{
		return new List<GuessJokerCardData>(CardDataMap.Values);
	}

	public GuessJokerCardData GetCardDataById(int cardId)
	{
		if (!CardDataMap.TryGetValue(cardId, out GuessJokerCardData value))
		{
			return null;
		}
		return value;
	}

	public List<GuessJokerCardData> QueryCards(Func<GuessJokerCardData, bool> predicate)
	{
		List<GuessJokerCardData> list = new List<GuessJokerCardData>();
		foreach (GuessJokerCardData value in CardDataMap.Values)
		{
			if (predicate(value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<GuessJokerCardData> GetHandCardsByPlayer(EGuessJokerPlayerType playerType)
	{
		return QueryCards((GuessJokerCardData card) => card.GetBelongPlayerType() == playerType);
	}

	public List<GuessJokerCardData> GetAllCardsByPlayer(EGuessJokerPlayerType playerType)
	{
		return QueryCards((GuessJokerCardData card) => card.GetBelongPlayerType() == playerType);
	}

	public void UpdateCardBelongPlayerType(IReadOnlyList<int> cardIdList, EGuessJokerPlayerType? playerType = null)
	{
		Log.Instance.Warn((ELogModule)322, (ELogAuthor)79, $"更新卡牌归属玩家类型：{string.Join(",", cardIdList)}, {playerType}", default(ReadOnlySpan<(string, object)>));
		foreach (int cardId in cardIdList)
		{
			if (CardDataMap.TryGetValue(cardId, out GuessJokerCardData value))
			{
				value.SetBelongPlayerType(playerType);
			}
		}
	}

	public int GetLevelIdByNpcId(int npcId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerLevelByNpcId = GuessJokerConfig.Instance.GetJokerLevelByNpcId(npcId);
		if (!jokerLevelByNpcId.HasValue)
		{
			return -1;
		}
		GuessJokerLevel valueOrDefault = jokerLevelByNpcId.GetValueOrDefault();
		return valueOrDefault.Id;
	}

	public int? GetLastUsedPlotId(int aiPlotConfigId)
	{
		if (!LastUsedPlotIdMap.TryGetValue(aiPlotConfigId, out var value))
		{
			return null;
		}
		return value;
	}

	public void SetLastUsedPlotId(int aiPlotConfigId, int plotId)
	{
		LastUsedPlotIdMap[aiPlotConfigId] = plotId;
	}

	public bool CheckBlankCardDisable()
	{
		foreach (GuessJokerCardData value in CardDataMap.Values)
		{
			if (value.Type == EGuessJokerCardType.Blank)
			{
				return false;
			}
		}
		return true;
	}

	public int GetAiSkillId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(LevelId);
		if (!jokerLevelById.HasValue)
		{
			return -1;
		}
		GuessJokerLevel valueOrDefault = jokerLevelById.GetValueOrDefault();
		return valueOrDefault.AiCardSkill;
	}

	public void MarkRoundStartTipShown(EGuessJokerPlayerType playerType)
	{
		RoundStartTipShownMap[playerType] = true;
	}

	public bool HasShownRoundStartTip(EGuessJokerPlayerType playerType)
	{
		bool value;
		return RoundStartTipShownMap.TryGetValue(playerType, out value) & value;
	}

	public bool IsInFirstTutorial()
	{
		if (!InGamePlay)
		{
			return false;
		}
		if (LevelId != 1010)
		{
			return false;
		}
		IGuessJokerLevelInfo guessJokerGameData = SpringManorModel.Instance.ActivityData.GetGuessJokerGameData(LevelId);
		if (guessJokerGameData == null)
		{
			return false;
		}
		return !guessJokerGameData.FirstPass;
	}

	public string GetPlayerNameByType(EGuessJokerPlayerType playerType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (playerType == EGuessJokerPlayerType.Me)
		{
			return FunctionModel.Instance.GetPlayerName();
		}
		int roleId = GetRoleId();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			string name = value.Name;
			return ConfigMultiTextLang.GetLocalTextNew(name, (string)null) ?? name;
		}
		return "";
	}

	public bool EnterNpcPokerState(int npcPbDataId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(npcPbDataId);
		if (entityByPbDataId == null || entityByPbDataId.Entity == null)
		{
			return false;
		}
		((Entity)entityByPbDataId.Entity).GetComponent<CharacterLinkedAnimInstComponent>()?.SyncLinkGameplayAnimBlueprint(EGameplayABPType.Poker);
		BaseMoveComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<BaseMoveComponent>();
		if (component == null)
		{
			return false;
		}
		component.IsRegionMoveMode = true;
		CharacterActorComponent component2 = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterActorComponent>();
		object obj;
		if (component2 == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = component2.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val = (USkeletalMeshComponent)obj;
		if (val == null)
		{
			return false;
		}
		if (!(val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY) is ABP_BaseRole_Gameplay_Poker_C aBP_BaseRole_Gameplay_Poker_C))
		{
			return false;
		}
		aBP_BaseRole_Gameplay_Poker_C.SetPokerState(EPokerStateType.Idel);
		return true;
	}

	public bool SetNpcPokerState(EPokerStateType state)
	{
		ABP_BaseRole_Gameplay_Poker_C npcAnimInst = GetNpcAnimInst(EntityId);
		if (npcAnimInst == null)
		{
			return false;
		}
		if (state == EPokerStateType.BeChosenCardStrong || state == EPokerStateType.BeChosenCardWeak)
		{
			int beChooseEmotionIndex = new Random().Next(2);
			npcAnimInst.SetBeChooseEmotionIndex(beChooseEmotionIndex);
		}
		npcAnimInst.SetPokerState(state);
		return true;
	}

	public void SetNpcEnterInteractiveStage(bool isInteractive)
	{
		GetNpcAnimInst(EntityId)?.SetPlayerInteractiveStage(isInteractive);
	}

	public void UpdateNpcIdleState()
	{
		List<GuessJokerCardData> handCardsByPlayer = GetHandCardsByPlayer(EGuessJokerPlayerType.Ai);
		List<GuessJokerCardData> handCardsByPlayer2 = GetHandCardsByPlayer(EGuessJokerPlayerType.Me);
		int count = handCardsByPlayer.Count;
		int count2 = handCardsByPlayer2.Count;
		bool flag = false;
		foreach (GuessJokerCardData item in handCardsByPlayer)
		{
			if (item.Type == EGuessJokerCardType.Joker)
			{
				flag = true;
				break;
			}
		}
		EPokerIdleState ePokerIdleState = EPokerIdleState.Normal;
		ePokerIdleState = ((count2 <= 4) ? (((count2 < 4) & flag) ? EPokerIdleState.Disadvantage : (((count < 4) & flag) ? EPokerIdleState.Advantage : EPokerIdleState.Normal)) : EPokerIdleState.Normal);
		SetNpcIdleState(ePokerIdleState);
	}

	public bool SetNpcIdleState(EPokerIdleState state)
	{
		ABP_BaseRole_Gameplay_Poker_C npcAnimInst = GetNpcAnimInst(EntityId);
		if (npcAnimInst == null)
		{
			return false;
		}
		npcAnimInst.SetPokerIdleState(state);
		return true;
	}

	public ABP_BaseRole_Gameplay_Poker_C GetNpcAnimInst(int entityId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
		if (entityByPbDataId == null || entityByPbDataId.Entity == null)
		{
			return null;
		}
		CharacterActorComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterActorComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = component.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val = (USkeletalMeshComponent)obj;
		if (val == null)
		{
			return null;
		}
		ABP_BaseRole_Gameplay_Poker_C aBP_BaseRole_Gameplay_Poker_C = val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY) as ABP_BaseRole_Gameplay_Poker_C;
		if (aBP_BaseRole_Gameplay_Poker_C == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NpcId", entityId);
			buffer[1] = ("AnimInstance", (aBP_BaseRole_Gameplay_Poker_C != null) ? "存在" : "不存在");
			instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker获取NPC动画实例失败：动画实例不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return aBP_BaseRole_Gameplay_Poker_C;
	}

	public List<int> GetLevelIdList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<GuessJokerLevel> jokerLevelList = GuessJokerConfig.Instance.GetJokerLevelList();
		List<int> list = new List<int>();
		foreach (GuessJokerLevel item in jokerLevelList)
		{
			GuessJokerLevel current = item;
			list.Add(current.Id);
		}
		if (list.Count == 0)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker获取关卡ID列表失败：关卡配置表为空", default(ReadOnlySpan<(string, object)>));
			return new List<int>();
		}
		return list;
	}

	public void SetActiveDialogLogic(GuessJokerDialogLogic logic)
	{
		ActiveDialogLogic = logic;
	}

	public GuessJokerDialogLogic GetActiveDialogLogic()
	{
		return ActiveDialogLogic;
	}

	public void SetPlayerDrawnCard(int cardId)
	{
		PlayerDrawnCardId = cardId;
	}

	public void SetAiDrawnCard(int cardId)
	{
		AiDrawnCardId = cardId;
	}

	public bool HasPlayerNewCardInHand()
	{
		if (!PlayerDrawnCardId.HasValue)
		{
			return false;
		}
		GuessJokerCardData guessJokerCardData = (CardDataMap.TryGetValue(PlayerDrawnCardId.Value, out GuessJokerCardData value) ? value : null);
		if (guessJokerCardData != null)
		{
			return guessJokerCardData.GetBelongPlayerType() == EGuessJokerPlayerType.Me;
		}
		return false;
	}

	public bool HasAiNewCardInHand()
	{
		if (!AiDrawnCardId.HasValue)
		{
			return false;
		}
		GuessJokerCardData guessJokerCardData = (CardDataMap.TryGetValue(AiDrawnCardId.Value, out GuessJokerCardData value) ? value : null);
		if (guessJokerCardData != null)
		{
			return guessJokerCardData.GetBelongPlayerType() == EGuessJokerPlayerType.Ai;
		}
		return false;
	}

	public void ClearPlayerDrawnCard()
	{
		PlayerDrawnCardId = null;
	}

	public void ClearAiDrawnCard()
	{
		AiDrawnCardId = null;
	}

	public void EnableGuessJokerNpcSit(int pdDataId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		int num = 0;
		int num2 = 0;
		foreach (IGuessJokerNpcAndChairInfo item in GuessJokerConfig.Instance.GetNpcAndChairMatchInfo())
		{
			if (item.NpcId == pdDataId || item.ChairId == pdDataId)
			{
				num = item.ChairId;
				num2 = item.NpcId;
				break;
			}
		}
		if (num != 0 && num2 != 0)
		{
			PendingNpcSitSet.Add(num2);
			if (NpcSitTimerHandle == null)
			{
				NpcSitTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)NpcSitTick, 20f, 1f, (Stat)null, (string)null, true);
			}
		}
	}

	private void ProcessPendingNpcSit()
	{
		if (PendingNpcSitSet.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in PendingNpcSitSet)
		{
			List<IGuessJokerNpcAndChairInfo> npcAndChairMatchInfo = GuessJokerConfig.Instance.GetNpcAndChairMatchInfo();
			int num = 0;
			foreach (IGuessJokerNpcAndChairInfo item2 in npcAndChairMatchInfo)
			{
				if (item2.NpcId == item)
				{
					num = item2.ChairId;
					break;
				}
			}
			if (num == 0)
			{
				list.Add(item);
			}
			else if (CheckNpcIsReady(item) && CheckChairIsReady(num))
			{
				GuessJokerDoSitDown(item, num);
				list.Add(item);
			}
		}
		foreach (int item3 in list)
		{
			PendingNpcSitSet.Remove(item3);
		}
		if (PendingNpcSitSet.Count == 0 && NpcSitTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(NpcSitTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(NpcSitTimerHandle);
			NpcSitTimerHandle = null;
		}
	}

	private bool CheckNpcIsReady(int npcPbDataId)
	{
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(npcPbDataId)?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		return ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<NpcSitOnChairComponent>() : null) != null;
	}

	private bool CheckChairIsReady(int chairPbDataId)
	{
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(chairPbDataId)?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		PawnInteractNewComponent component = ((Entity)worldEntity).GetComponent<PawnInteractNewComponent>();
		if (component == null)
		{
			return false;
		}
		if (!(component.GetSubEntityInteractLogicController() is PawnChairController pawnChairController) || !pawnChairController.IsSceneInteractionLoadCompleted())
		{
			return false;
		}
		return true;
	}

	public void GuessJokerDoSitDown(int npcPbDataId, int chairPbDataId)
	{
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(npcPbDataId)?.Entity;
		if (worldEntity == null)
		{
			return;
		}
		NpcSitOnChairComponent npcSitOnChairComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<NpcSitOnChairComponent>() : null);
		WorldEntity worldEntity2 = CreatureModel.Instance.GetEntityByPbDataId(chairPbDataId)?.Entity;
		if (npcSitOnChairComponent != null && worldEntity2 != null && ((Entity)worldEntity2).GetComponent<PawnInteractNewComponent>()?.GetSubEntityInteractLogicController() is PawnChairController pawnChairController && pawnChairController.IsSceneInteractionLoadCompleted())
		{
			pawnChairController?.Possess((Entity)(object)worldEntity);
			pawnChairController?.IgnoreCollision();
			npcSitOnChairComponent.DoSitDownAction((Entity)(object)worldEntity2);
			ABP_BaseRoleNPC_C aBP_BaseRoleNPC_C = ((Entity)worldEntity).GetComponent<CharacterAnimationComponent>()?.MainAnimInstance as ABP_BaseRoleNPC_C;
			if (((aBP_BaseRoleNPC_C != null) ? ((UKuroAnimInstanceChar)aBP_BaseRoleNPC_C).LogicParams : null) != null)
			{
				((UKuroAnimInstanceChar)aBP_BaseRoleNPC_C).LogicParams.SitDownType = 1;
				((UKuroAnimInstanceChar)aBP_BaseRoleNPC_C).LogicParams.bSitDown = true;
			}
			EnterNpcPokerState(npcPbDataId);
		}
	}

	public List<int> GetAllGuessJokerNpcIds()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<GuessJokerLevel> jokerLevelList = GuessJokerConfig.Instance.GetJokerLevelList();
		List<int> list = new List<int>();
		foreach (GuessJokerLevel item in jokerLevelList)
		{
			GuessJokerLevel current = item;
			Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(current.AiRole);
			if (jokerAiConfigByRoleId.HasValue)
			{
				GuessJokerAiConfig value = jokerAiConfigByRoleId.Value;
				list.Add(value.NpcId);
			}
		}
		return list;
	}

	public bool CheckIsGuessJokerEntityId(int entityId)
	{
		bool result = false;
		foreach (IGuessJokerNpcAndChairInfo item in GuessJokerConfig.Instance.GetNpcAndChairMatchInfo())
		{
			if (item.NpcId == entityId || item.ChairId == entityId)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void HideAllGuessJokerNpc()
	{
		foreach (int allGuessJokerNpcId in GetAllGuessJokerNpcIds())
		{
			HideGuessJokerNpc(allGuessJokerNpcId);
		}
	}

	public void ShowAllGuessJokerNpc()
	{
		foreach (int allGuessJokerNpcId in GetAllGuessJokerNpcIds())
		{
			ShowGuessJokerNpc(allGuessJokerNpcId);
		}
	}

	public void ShowOnlyGuessJokerNpc(int npcId)
	{
		foreach (int allGuessJokerNpcId in GetAllGuessJokerNpcIds())
		{
			if (allGuessJokerNpcId == npcId)
			{
				ShowGuessJokerNpc(allGuessJokerNpcId);
			}
			else
			{
				HideGuessJokerNpc(allGuessJokerNpcId);
			}
		}
	}

	public void HideGuessJokerNpc(int npcId)
	{
		if (!HiddenGuessJokerNpcSet.Contains(npcId) && GetAllGuessJokerNpcIds().Contains(npcId))
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(npcId);
			if (entityByPbDataId != null && entityByPbDataId.Valid && entityByPbDataId.Entity != null)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entityByPbDataId.Entity, enable: false, "[GuessJoker] 隐藏猜鬼牌NPC");
				HiddenGuessJokerNpcSet.Add(npcId);
			}
		}
	}

	private void ShowGuessJokerNpc(int npcId)
	{
		if (HiddenGuessJokerNpcSet.Contains(npcId))
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(npcId);
			if (entityByPbDataId == null || !entityByPbDataId.Valid || entityByPbDataId.Entity == null)
			{
				HiddenGuessJokerNpcSet.Remove(npcId);
				return;
			}
			CreatureController.Instance.SetEntityEnable((Entity?)(object)entityByPbDataId.Entity, enable: true, "[GuessJoker] 显示猜鬼牌NPC");
			HiddenGuessJokerNpcSet.Remove(npcId);
		}
	}

	public void ClearHideJokerNpcRecord(int npcId)
	{
		HiddenGuessJokerNpcSet.Remove(npcId);
	}

	[AsyncStateMachine(typeof(_003COpenSelectRoleView_003Ed__111))]
	public UniTask OpenSelectRoleView(int levelId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSelectRoleView_003Ed__111 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSelectRoleView_003Ed__111>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckRedDot()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.IsFunctionUnlocked(ESpringFunctionType.Card))
		{
			return false;
		}
		int num = 0;
		bool flag = false;
		foreach (GuessJokerLevel jokerLevel in GuessJokerConfig.Instance.GetJokerLevelList())
		{
			GuessJokerLevel current = jokerLevel;
			IGuessJokerLevelInfo guessJokerGameData = activityData.GetGuessJokerGameData(current.Id);
			if (guessJokerGameData != null)
			{
				if (guessJokerGameData.FirstPass && !guessJokerGameData.RewardGet)
				{
					flag = true;
					break;
				}
				if (guessJokerGameData.Unlock && !guessJokerGameData.FirstPass)
				{
					num = current.Id;
					break;
				}
			}
		}
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.GuessJokerUnlockLevelClicked) ?? new HashSet<int>();
		if (!flag)
		{
			if (num != 0)
			{
				return !hashSet.Contains(num);
			}
			return false;
		}
		return true;
	}

	public EGuessJokerSkillEffectPlayStrategy GetSkillEffectPlayStrategy(int skillId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(skillId);
		if (!jokerSkill.HasValue)
		{
			return EGuessJokerSkillEffectPlayStrategy.Always;
		}
		JokerSkill value = jokerSkill.Value;
		if (value.EffectPlayStrategy != 1)
		{
			return EGuessJokerSkillEffectPlayStrategy.Always;
		}
		return EGuessJokerSkillEffectPlayStrategy.NotOnce;
	}

	public bool ShouldPlaySkillEffect(int skillId)
	{
		return GetSkillEffectPlayStrategy(skillId) switch
		{
			EGuessJokerSkillEffectPlayStrategy.Always => true, 
			EGuessJokerSkillEffectPlayStrategy.NotOnce => false, 
			_ => true, 
		};
	}

	public bool ShowPlayGiveUpSkillTip(int skillId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(skillId);
		if (!jokerSkill.HasValue)
		{
			return false;
		}
		JokerSkill value = jokerSkill.Value;
		return value.ShowGiveUpTip;
	}

	public void GuessJokerExitSaveReport()
	{
		if (InGamePlay)
		{
			GuessJokerExitSaveReport guessJokerExitSaveReport = new GuessJokerExitSaveReport();
			guessJokerExitSaveReport.i_level_id = LevelId;
			guessJokerExitSaveReport.s_trace_id = S_Track_Id;
			guessJokerExitSaveReport.i_turn_id = RoundNumber;
			int i_role_hp = GetRoleData(EGuessJokerPlayerType.Me)?.GetHp() ?? 0;
			int i_enemy_hp = GetRoleData(EGuessJokerPlayerType.Ai)?.GetHp() ?? 0;
			guessJokerExitSaveReport.i_role_hp = i_role_hp;
			guessJokerExitSaveReport.i_enemy_hp = i_enemy_hp;
			LogReportController.Instance.LogReport(guessJokerExitSaveReport);
		}
	}

	public static GuessJokerGamePlayModel GetOrCreateInstance()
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
		_Instance = new GuessJokerGamePlayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuessJokerGamePlayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
