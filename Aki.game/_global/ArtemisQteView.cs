using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisQteView : UiTickViewBase
{
	private class EComponents
	{
		public const int CenterPanel = 0;

		public const int BtnControl = 1;

		public const int QteTipUiItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisQteView artemisQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					artemisQteView.GameplayStart((artemisQteView.OpenParam as ArtemisQteViewParams)?.GamePlayId ?? 0, 1);
					artemisQteView.ViewSequencePlayer = new LevelSequencePlayer(artemisQteView.RootItem);
					List<UniTask> list = new List<UniTask>();
					artemisQteView.ProgressItem = new ArtemisQteProgressItem();
					int getCurrentGameplayId = artemisQteView.GetCurrentGameplayId;
					artemisQteView.ProgressItem.Init(getCurrentGameplayId, artemisQteView.GameInfo);
					AActor owner = ((UActorComponent)artemisQteView.GetItem(0)).GetOwner();
					list.Add(artemisQteView.ProgressItem.CreateThenShowByActorAsync(owner));
					artemisQteView.TipsItem = new ArtemisQteClickTipsItem();
					AActor owner2 = ((UActorComponent)artemisQteView.GetItem(2)).GetOwner();
					list.Add(artemisQteView.TipsItem.CreateThenShowByActorAsync(owner2));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisQteView _003C_003E4__this;

		private void MoveNext()
		{
			ArtemisQteView artemisQteView = _003C_003E4__this;
			try
			{
				artemisQteView.ProgressItem?.PlayAnim("Close");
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

	private const int MAX_QTE_ROUNG = 1;

	private const int GAME_END_TIME = 800;

	protected ArtemisQteGameInfo GameInfo;

	private ArtemisQteProgressItem? ProgressItem;

	private readonly Action? FinishCallback;

	private ArtemisQteClickTipsItem? TipsItem;

	private LevelSequencePlayer? ViewSequencePlayer;

	public int CurrentGameplayId;

	private int AccumulatePerfectComboInternal;

	public int GetCurrentGameplayId => CurrentGameplayId;

	public int ScoreUp
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			Nullable currentPlayConfig = GetCurrentPlayConfig();
			if (currentPlayConfig.HasValue)
			{
				ArtemisQte value = currentPlayConfig.Value;
				return value.ScoreUp;
			}
			return 0;
		}
	}

	public int HitAreaScore
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			Nullable currentPlayConfig = GetCurrentPlayConfig();
			if (currentPlayConfig.HasValue)
			{
				ArtemisQte value = currentPlayConfig.Value;
				return value.HitAreaScore;
			}
			return 0;
		}
	}

	public int PerfectScore
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			Nullable currentPlayConfig = GetCurrentPlayConfig();
			if (currentPlayConfig.HasValue)
			{
				ArtemisQte value = currentPlayConfig.Value;
				return value.PerfectScore;
			}
			return 0;
		}
	}

	protected int AccumulatePerfectCombo
	{
		get
		{
			return AccumulatePerfectComboInternal;
		}
		set
		{
			AccumulatePerfectComboInternal = value;
			RefreshAccumulatePerfectCombo();
		}
	}

	public ArtemisQteView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickFishButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		PlayAnim(ViewSequencePlayer, "Start");
		ProgressItem?.PlayAnim("Start");
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__14))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnArtemisQteAreaChange, (Delegate)new Action<int>(OnFishingQteAreaChange));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnArtemisQteAreaChange, (Delegate)new Action<int>(OnFishingQteAreaChange));
	}

	protected override void OnStart()
	{
		Init();
		ProgressItem?.InitRing();
		TipsItem?.SetActive(visibility: false);
	}

	private void Init()
	{
		GameInfo.SetGameStage(EArtemisQteStage.Ready);
		GameInfo.GetRingInfo().EnterNextValidArea();
		SetGameStart();
	}

	protected override void OnBeforeDestroy()
	{
		FinishCallback?.Invoke();
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	protected override void OnTick(float delta)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ProgressItem?.OnTick(delta);
		if (!GameInfo.IsGamePause())
		{
			float num = delta / 1000f;
			GameInfo.CurrentScore += (int)((float)ScoreUp * num);
			Nullable currentPlayConfig = GetCurrentPlayConfig();
			int num2;
			if (!currentPlayConfig.HasValue)
			{
				num2 = 0;
			}
			else
			{
				ArtemisQte valueOrDefault = currentPlayConfig.GetValueOrDefault();
				num2 = valueOrDefault.MaxScore;
			}
			int num3 = num2;
			if (GameInfo.CurrentScore >= num3)
			{
				EnterNextRound();
			}
		}
	}

	private void EnterNextRound()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		GameInfo.CurrentRound = Math.Min(GameInfo.CurrentRound + 1, GameInfo.MaxRound);
		Nullable currentPlayConfig = GetCurrentPlayConfig();
		if (GameInfo.CurrentRound != GameInfo.MaxRound)
		{
			ArtemisQteGameInfo gameInfo = GameInfo;
			int currentScore = gameInfo.CurrentScore;
			ArtemisQte value = currentPlayConfig.Value;
			gameInfo.CurrentScore = currentScore - value.MaxScore;
		}
		else
		{
			GameInfo.SetGameStage(EArtemisQteStage.End);
		}
		ProgressItem.EnterNextRound();
		if (GameInfo.CurrentRound == GameInfo.MaxRound)
		{
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				SetGameEnd();
			}), 800f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnFishingQteAreaChange(int areaRelativeIndex)
	{
		ProgressItem.OnArrowStayAreaUpdate(areaRelativeIndex);
	}

	private void OnClickFishButton()
	{
		if (GameInfo.IsGamePause())
		{
			return;
		}
		ArtemisQteRingInfo ringInfo = GameInfo.GetRingInfo();
		int currentArrowStayCellIndex = ringInfo.CurrentArrowStayCellIndex;
		ContinuousRingArea continuousRingArea = ringInfo.CheckInArea(ringInfo.GetPerfectAreas(), currentArrowStayCellIndex);
		if (continuousRingArea != null)
		{
			OnAreaClick(EArtemisAreaType.PerfectArea, continuousRingArea);
			return;
		}
		ContinuousRingArea continuousRingArea2 = ringInfo.CheckInArea(ringInfo.GetQteAreas(), currentArrowStayCellIndex);
		if (continuousRingArea2 != null)
		{
			OnAreaClick(EArtemisAreaType.QteArea, continuousRingArea2);
		}
		else
		{
			OnAreaClick(EArtemisAreaType.BlankArea, null);
		}
	}

	private void SetGameStart()
	{
		GameInfo.SetGameStage(EArtemisQteStage.OnGoing);
	}

	private void SetGameEnd()
	{
		CloseMe();
		(OpenParam as ArtemisQteViewParams)?.CallBack();
	}

	private void OnAreaClick(EArtemisAreaType areaType, ContinuousRingArea? area)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ProgressItem.OnAreaClick(areaType, area);
		Nullable currentPlayConfig = GetCurrentPlayConfig();
		int num;
		if (!currentPlayConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			ArtemisQte valueOrDefault = currentPlayConfig.GetValueOrDefault();
			num = valueOrDefault.MaxScore;
		}
		int num2 = num;
		switch (areaType)
		{
		case EArtemisAreaType.PerfectArea:
		{
			ProgressItem.StartAnimProgress();
			PlayAnim(ViewSequencePlayer, "Perfect");
			OnPerfectOn();
			ArtemisQteRingInfo ringInfo = GameInfo.GetRingInfo();
			if (!ringInfo.IsWholeRing)
			{
				ringInfo.EnterNextValidArea();
			}
			if (GameInfo.CurrentScore < num2 && area != null)
			{
				ProgressItem.SpawnContinuousArea(area.ContinuousIndex, EArtemisAreaType.PerfectArea);
			}
			TipsItem?.ShowTip(EArtemisTipsType.Perfect);
			break;
		}
		case EArtemisAreaType.QteArea:
		{
			ProgressItem.StartAnimProgress();
			PlayAnim(ViewSequencePlayer, "Success");
			OnQteOn();
			ArtemisQteRingInfo ringInfo2 = GameInfo.GetRingInfo();
			if (!ringInfo2.IsWholeRing)
			{
				ringInfo2.EnterNextValidArea();
			}
			if (GameInfo.CurrentScore < num2 && area != null)
			{
				ProgressItem.SpawnContinuousArea(area.ContinuousIndex);
			}
			TipsItem?.ShowTip(EArtemisTipsType.None);
			break;
		}
		case EArtemisAreaType.BlankArea:
			PlayAnim(ViewSequencePlayer, "Miss");
			OnMissOn();
			TipsItem?.ShowTip(EArtemisTipsType.Miss);
			break;
		}
	}

	private void PlayAnim(LevelSequencePlayer? player, string sequenceName)
	{
		if (player != null)
		{
			if (player.GetCurrentSequence() == sequenceName)
			{
				player.ReplaySequenceByKey(sequenceName);
				return;
			}
			player.StopPlayingSequence();
			player.PlayLevelSequenceByName(sequenceName);
		}
	}

	public bool GameplayStart(int configId, int maxRound)
	{
		CurrentGameplayId = configId;
		return InitialGameInfo(maxRound);
	}

	public Nullable GetCurrentPlayConfig()
	{
		return ArtemisActivityConfig.Instance.GetArtemisQteConfigById(CurrentGameplayId);
	}

	private bool InitialGameInfo(int maxRound)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (GameInfo == null)
		{
			GameInfo = new ArtemisQteGameInfo();
		}
		GameInfo.Clear();
		Nullable currentPlayConfig = GetCurrentPlayConfig();
		ArtemisQte valueOrDefault;
		int num;
		if (currentPlayConfig.HasValue)
		{
			valueOrDefault = currentPlayConfig.GetValueOrDefault();
			if (valueOrDefault.IsAnticlockwise)
			{
				num = 1;
				goto IL_0046;
			}
		}
		num = 0;
		goto IL_0046;
		IL_0046:
		EArrowDirection arrowDirection = (EArrowDirection)num;
		GameInfo.CreateRingInfo(arrowDirection);
		GameInfo.MaxRound = maxRound;
		int num2;
		if (!currentPlayConfig.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = currentPlayConfig.GetValueOrDefault();
			num2 = valueOrDefault.InvalidAreaLength;
		}
		int num3 = num2;
		GameInfo.GetRingInfo().IsWholeRing = num3 == 0;
		AccumulatePerfectCombo = 0;
		return true;
	}

	public void OnQteOn()
	{
		GameInfo.CurrentScore += HitAreaScore;
		AccumulatePerfectCombo++;
	}

	public void OnPerfectOn()
	{
		GameInfo.CurrentScore += PerfectScore;
		AccumulatePerfectCombo++;
	}

	public void OnMissOn()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentPlayConfig = GetCurrentPlayConfig();
		ArtemisQteGameInfo gameInfo = GameInfo;
		int currentScore = GameInfo.CurrentScore;
		ArtemisQte value = currentPlayConfig.Value;
		gameInfo.CurrentScore = Math.Max(0, currentScore - value.MistakeScore);
		AccumulatePerfectCombo = 0;
	}

	private void RefreshAccumulatePerfectCombo()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int accumulatePerfectCombo = AccumulatePerfectCombo;
		Nullable currentPlayConfig = GetCurrentPlayConfig();
		if (currentPlayConfig.HasValue)
		{
			ArtemisQte config = currentPlayConfig.Value;
			Dictionary<int, int> keyValueMap = BuildDictFromConfigArray(config.CursorSpeedLength, (int j) => config.CursorSpeed(j));
			Dictionary<int, int> keyValueMap2 = BuildDictFromConfigArray(config.RouletteRotateSpeedLength, (int j) => config.RouletteRotateSpeed(j));
			Dictionary<int, int> keyValueMap3 = BuildDictFromConfigArray(config.PerfectAppearRateLength, (int j) => config.PerfectAppearRate(j));
			GameInfo.CursorSpeed = RefreshInfoByKey(accumulatePerfectCombo, keyValueMap);
			GameInfo.RingSpeed = RefreshInfoByKey(accumulatePerfectCombo, keyValueMap2);
			GameInfo.PerfectAppearRate = RefreshInfoByKey(accumulatePerfectCombo, keyValueMap3);
		}
	}

	private static Dictionary<int, int> BuildDictFromConfigArray(int length, Func<int, Nullable> getItem)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < length; i++)
		{
			Nullable val = getItem(i);
			if (val.HasValue)
			{
				DicIntInt value = val.Value;
				dictionary[value.Key] = value.Value;
			}
		}
		return dictionary;
	}

	private static int RefreshInfoByKey(int currentKey, Dictionary<int, int> keyValueMap)
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, int> item4 in keyValueMap)
		{
			list.Add((item4.Key, item4.Value));
		}
		for (int i = 0; i < list.Count; i++)
		{
			int item = list[i].Item1;
			int item2 = list[i].Item2;
			if (i < list.Count - 1)
			{
				int item3 = list[i + 1].Item1;
				if (item <= currentKey && currentKey < item3)
				{
					return item2;
				}
				continue;
			}
			return item2;
		}
		return 0;
	}
}
