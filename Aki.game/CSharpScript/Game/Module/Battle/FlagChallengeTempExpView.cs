using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.FlagChallenge;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengeTempExpView : BattleVisibleChildView
{
	private enum EAnimState
	{
		None,
		StepByStep,
		CrossLevel,
		ReduceExp,
		ReduceLevel,
		MaxLevel
	}

	private enum EComponentType
	{
		LevelText,
		LevelMaxSprite,
		ItemPanel,
		UnitItem,
		LevelAnimItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddExpItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeTempExpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeTempExpView flagChallengeTempExpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FlagChallengeTempExpItem flagChallengeTempExpItem = new FlagChallengeTempExpItem();
					flagChallengeTempExpView.ExpItems.Add(flagChallengeTempExpItem);
					UniTask val = flagChallengeTempExpItem.CreateByResourceIdAsync("UiItem_FlagChallengeFightBarArrow");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddExpItem_003Ed__24>(ref val2, ref this);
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
	private struct _003COnCreateAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeTempExpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeTempExpView flagChallengeTempExpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>(10);
					for (int i = 0; i < 10; i++)
					{
						list.Add(flagChallengeTempExpView.AddExpItem());
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__20>(ref val2, ref this);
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

	private UUIArtText? LevelText;

	private UUIItem? ItemPanel;

	private UUISprite? LevelMaxSprite;

	private UUIItem? LevelAnimItem;

	private readonly List<FlagChallengeTempExpItem> ExpItems = new List<FlagChallengeTempExpItem>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private int CurrentLevel;

	private int TargetLevel;

	private int MaxLevel;

	private float TargetExpProgress;

	private bool IsAddProgress;

	private int CurrentItemIndex = -1;

	private TimerHandle? TweenAnimTimer;

	private EAnimState AnimState;

	private bool IsPendingPlayNext;

	private int ExpItemTweenInterval = 20;

	private int CrossLevelDiff = 3;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__20))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		InitChildType(EBattleUiChild.RoleState);
		AddEvents();
		MaxLevel = FlagChallengeBattleModel.Instance.GetTempFlagChallengeMaxLevel();
		ExpItemTweenInterval = Math.Max(20, FlagChallengeConfig.Instance.GetTempExpItemInterval());
		CrossLevelDiff = FlagChallengeConfig.Instance.GetTempExpCrossLevel();
		LevelText = GetArtText(0);
		ItemPanel = GetItem(2);
		LevelMaxSprite = GetSprite(1);
		UUISprite? levelMaxSprite = LevelMaxSprite;
		if (levelMaxSprite != null)
		{
			((UUIItem)levelMaxSprite).SetUIActive(false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		LevelAnimItem = GetItem(4);
		UUIItem? levelAnimItem = LevelAnimItem;
		if (levelAnimItem != null)
		{
			levelAnimItem.SetUIActive(false);
		}
		FRotator val = new FRotator(0f, 180f, 0f);
		for (int i = 0; i < ExpItems.Count; i++)
		{
			FlagChallengeTempExpItem flagChallengeTempExpItem = ExpItems[i];
			flagChallengeTempExpItem.SetIndex(i);
			if (i % 2 == 1)
			{
				flagChallengeTempExpItem.GetRootItem().SetUIRelativeRotation(ref val);
			}
			flagChallengeTempExpItem.GetRootItem().SetUIParent(ItemPanel, false);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (FlagChallengeTempExpItem expItem in ExpItems)
		{
			expItem.Clean();
		}
		ExpItems.Clear();
		base.OnBeforeDestroy();
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	[AsyncStateMachine(typeof(_003CAddExpItem_003Ed__24))]
	private UniTask AddExpItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddExpItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddExpItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnFlagChallengeTempExpChanged, (Delegate)new Action<int, int, int, int>(OnFlagChallengeTempExpChanged));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeTempExpChanged, (Delegate)new Action<int, int, int, int>(OnFlagChallengeTempExpChanged));
	}

	protected override void OnShowBattleChildView()
	{
		RefreshFlagChallengeInfo();
	}

	protected override void OnHideBattleChildView()
	{
		StopCurrentState();
		AnimState = EAnimState.None;
	}

	private void RefreshFlagChallengeInfo()
	{
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		CurrentLevel = instance.GetTempLevel();
		TargetLevel = CurrentLevel;
		TargetExpProgress = instance.GetTempExpProgress();
		MaxLevel = instance.GetTempFlagChallengeMaxLevel();
		ResetAllItem(TargetExpProgress);
		RefreshTempLevelText(TargetLevel);
		bool uIActive = TargetLevel == MaxLevel;
		UUIItem? levelAnimItem = LevelAnimItem;
		if (levelAnimItem != null)
		{
			levelAnimItem.SetUIActive(uIActive);
		}
		UUISprite? levelMaxSprite = LevelMaxSprite;
		if (levelMaxSprite != null)
		{
			((UUIItem)levelMaxSprite).SetUIActive(uIActive);
		}
	}

	private void RefreshTempLevelText(int tempLevel)
	{
		int num = FlagChallengeBattleModel.Instance.GetCalculatedLevel() + tempLevel;
		UUIArtText? levelText = LevelText;
		if (levelText != null)
		{
			levelText.SetText(num.ToString());
		}
	}

	private void OnFlagChallengeTempExpChanged(int oldExp, int newExp, int oldLevel, int newLevel)
	{
		if (!GetVisible() || (oldExp == newExp && oldLevel == newLevel))
		{
			return;
		}
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		if (newLevel == oldLevel)
		{
			IsAddProgress = newExp > oldExp;
		}
		else
		{
			IsAddProgress = newLevel > oldLevel;
			MaxLevel = instance.GetTempFlagChallengeMaxLevel();
		}
		if (IsAddProgress)
		{
			bool flag = false;
			if (AnimState != EAnimState.CrossLevel && newLevel - oldLevel >= CrossLevelDiff)
			{
				flag = true;
			}
			if (AnimState == EAnimState.None && !flag)
			{
				(int, int) tempLevelExpRange = instance.GetTempLevelExpRange(oldLevel);
				int tempLevelUpExp = instance.GetTempLevelUpExp(oldLevel);
				int item = tempLevelExpRange.Item1;
				float progress = (float)(oldExp - item) / (float)tempLevelUpExp;
				TargetExpProgress = instance.GetTempExpProgress();
				CurrentLevel = oldLevel;
				TargetLevel = newLevel;
				RefreshTempLevelText(oldLevel);
				ResetAllItem(progress);
				PlayTweenByNextItem(needOffset: true);
			}
			else if ((AnimState == EAnimState.CrossLevel) | flag)
			{
				TargetExpProgress = instance.GetTempExpProgress();
				CurrentLevel = newLevel;
				TargetLevel = newLevel;
				if (flag)
				{
					PlayCrossLevelAnim();
				}
			}
			else if (AnimState == EAnimState.StepByStep)
			{
				TargetExpProgress = instance.GetTempExpProgress();
				TargetLevel = newLevel;
			}
			else if (AnimState == EAnimState.ReduceLevel || AnimState == EAnimState.ReduceExp)
			{
				TargetExpProgress = instance.GetTempExpProgress();
				TargetLevel = newLevel;
				IsPendingPlayNext = true;
			}
		}
		else
		{
			TargetExpProgress = instance.GetTempExpProgress();
			CurrentLevel = newLevel;
			TargetLevel = newLevel;
			ResetAllItem(TargetExpProgress, EFlagChallengeExpItemTweenAnimType.Red);
			RefreshTempLevelText(newLevel);
			if (oldLevel == newLevel)
			{
				PlayReduceExpAnim();
			}
			else
			{
				PlayReduceLevelAnim();
			}
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "YJ" && AnimState == EAnimState.CrossLevel)
		{
			AnimState = EAnimState.None;
			PlayLevelUpAnim();
			ResetAllItem(TargetExpProgress);
			RefreshTempLevelText(TargetLevel);
			UUIItem? levelAnimItem = LevelAnimItem;
			if (levelAnimItem != null)
			{
				levelAnimItem.SetUIActive(false);
			}
			if (TargetLevel == MaxLevel)
			{
				PlayMaxLevelAnim();
			}
		}
		else if ((sequenceName == "Decline" && AnimState == EAnimState.ReduceLevel) || (sequenceName == "Decline01" && AnimState == EAnimState.ReduceExp))
		{
			AnimState = EAnimState.None;
			if (IsPendingPlayNext)
			{
				PlayTweenByNextItem();
				IsPendingPlayNext = false;
			}
		}
	}

	private void PlayLevelUpAnim()
	{
		LevelSequencePlayer?.PlaySequencePurely("Up");
	}

	private void PlayCrossLevelAnim()
	{
		StopCurrentState();
		LevelSequencePlayer?.PlaySequencePurely("YJ");
		UUIItem? levelAnimItem = LevelAnimItem;
		if (levelAnimItem != null)
		{
			levelAnimItem.SetUIActive(true);
		}
		AnimState = EAnimState.CrossLevel;
	}

	private void PlayReduceExpAnim()
	{
		StopCurrentState();
		LevelSequencePlayer?.PlaySequencePurely("Decline01");
		UUIItem? itemPanel = ItemPanel;
		if (itemPanel != null)
		{
			itemPanel.SetUIActive(true);
		}
		UUIItem? levelAnimItem = LevelAnimItem;
		if (levelAnimItem != null)
		{
			levelAnimItem.SetUIActive(false);
		}
		UUISprite? levelMaxSprite = LevelMaxSprite;
		if (levelMaxSprite != null)
		{
			((UUIItem)levelMaxSprite).SetUIActive(false);
		}
		AnimState = EAnimState.ReduceExp;
	}

	private void PlayReduceLevelAnim()
	{
		StopCurrentState();
		LevelSequencePlayer?.PlaySequencePurely("Decline");
		UUIItem? itemPanel = ItemPanel;
		if (itemPanel != null)
		{
			itemPanel.SetUIActive(true);
		}
		UUIItem? levelAnimItem = LevelAnimItem;
		if (levelAnimItem != null)
		{
			levelAnimItem.SetUIActive(false);
		}
		UUISprite? levelMaxSprite = LevelMaxSprite;
		if (levelMaxSprite != null)
		{
			((UUIItem)levelMaxSprite).SetUIActive(false);
		}
		AnimState = EAnimState.ReduceLevel;
	}

	private void PlayMaxLevelAnim()
	{
		StopCurrentState();
		LevelSequencePlayer?.PlaySequencePurely("MaxStart");
		UUIItem? levelAnimItem = LevelAnimItem;
		if (levelAnimItem != null)
		{
			levelAnimItem.SetUIActive(true);
		}
		UUISprite? levelMaxSprite = LevelMaxSprite;
		if (levelMaxSprite != null)
		{
			((UUIItem)levelMaxSprite).SetUIActive(true);
		}
		AnimState = EAnimState.MaxLevel;
	}

	private void StopCurrentState()
	{
		switch (AnimState)
		{
		case EAnimState.CrossLevel:
		{
			LevelSequencePlayer? levelSequencePlayer4 = LevelSequencePlayer;
			if (levelSequencePlayer4 != null && levelSequencePlayer4.IsPlayingSequence("YJ"))
			{
				LevelSequencePlayer?.StopSequenceByKey("YJ", needEvent: false, toLastFrame: true);
			}
			break;
		}
		case EAnimState.ReduceExp:
		{
			LevelSequencePlayer? levelSequencePlayer2 = LevelSequencePlayer;
			if (levelSequencePlayer2 != null && levelSequencePlayer2.IsPlayingSequence("Decline01"))
			{
				LevelSequencePlayer?.StopSequenceByKey("Decline01", needEvent: false, toLastFrame: true);
			}
			break;
		}
		case EAnimState.ReduceLevel:
		{
			LevelSequencePlayer? levelSequencePlayer3 = LevelSequencePlayer;
			if (levelSequencePlayer3 != null && levelSequencePlayer3.IsPlayingSequence("Decline"))
			{
				LevelSequencePlayer?.StopSequenceByKey("Decline", needEvent: false, toLastFrame: true);
			}
			break;
		}
		case EAnimState.MaxLevel:
		{
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("MaxStart"))
			{
				LevelSequencePlayer?.StopSequenceByKey("MaxStart", needEvent: false, toLastFrame: true);
			}
			AUIBaseActor? rootActor = RootActor;
			if (rootActor != null)
			{
				rootActor.StopSequenceByKey("MaxLoop");
			}
			break;
		}
		}
	}

	private void ResetAllItem(float progress, EFlagChallengeExpItemTweenAnimType? playTween = null)
	{
		CurrentItemIndex = -1;
		foreach (FlagChallengeTempExpItem expItem in ExpItems)
		{
			expItem.Reset();
			if (expItem.IsShowItem(progress))
			{
				CurrentItemIndex = expItem.GetIndex();
				expItem.ShowItem();
				if (playTween.HasValue)
				{
					expItem.PlayTweenAnim(playTween.Value);
				}
			}
			else
			{
				expItem.HideItem();
			}
		}
	}

	private void PlayTweenByNextItem(bool needOffset = false)
	{
		int num = (IsAddProgress ? (CurrentItemIndex + 1) : (CurrentItemIndex - 1));
		if (needOffset && !IsAddProgress)
		{
			num++;
		}
		if (num >= 10)
		{
			if (CurrentLevel != TargetLevel)
			{
				CurrentLevel++;
				RefreshTempLevelText(CurrentLevel);
				ResetAllItem(0f);
				PlayLevelUpAnim();
				if (CurrentLevel == MaxLevel)
				{
					PlayMaxLevelAnim();
				}
				else
				{
					PlayTweenByNextItem();
				}
			}
			else if (CurrentLevel == MaxLevel - 1 && TargetExpProgress == 1f)
			{
				PlayMaxLevelAnim();
			}
			else
			{
				AnimState = EAnimState.None;
			}
			return;
		}
		if (num < 0)
		{
			if (CurrentLevel != TargetLevel)
			{
				CurrentLevel--;
				RefreshTempLevelText(CurrentLevel);
				ResetAllItem(1f);
				PlayTweenByNextItem(needOffset: true);
			}
			else
			{
				AnimState = EAnimState.None;
			}
			return;
		}
		FlagChallengeTempExpItem flagChallengeTempExpItem = ExpItems[num];
		float progress = TargetExpProgress;
		if (CurrentLevel < TargetLevel)
		{
			progress = 1f;
		}
		else if (CurrentLevel > TargetLevel)
		{
			progress = 0f;
		}
		if (IsAddProgress)
		{
			if (flagChallengeTempExpItem.IsShowItem(progress))
			{
				CurrentItemIndex = num;
				flagChallengeTempExpItem.ShowItem();
				flagChallengeTempExpItem.PlayTweenIn();
				DelayPlayNextTween();
				AnimState = EAnimState.StepByStep;
			}
			else
			{
				AnimState = EAnimState.None;
			}
		}
		else if (flagChallengeTempExpItem.IsHideItem(progress))
		{
			CurrentItemIndex = num;
			flagChallengeTempExpItem.HideItem();
			DelayPlayNextTween();
		}
	}

	private void DelayPlayNextTween()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		StopPlayNextTween();
		TweenAnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			TweenAnimTimer = null;
			PlayTweenByNextItem();
		}), (float)Math.Max(20, ExpItemTweenInterval), (Stat)null, (string)null, true, 1f);
	}

	private void StopPlayNextTween()
	{
		if (TweenAnimTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TweenAnimTimer);
		}
		TweenAnimTimer = null;
	}

	public override void ShowBattleVisibleChildView(bool checkVisible = false)
	{
		base.ShowBattleVisibleChildView(checkVisible);
		EventSystem.Instance.Emit(EEventName.OnMoraleTempExpViewVisibleChanged, p1: true);
	}

	public override void HideBattleVisibleChildView()
	{
		base.HideBattleVisibleChildView();
		EventSystem.Instance.Emit(EEventName.OnMoraleTempExpViewVisibleChanged, p1: false);
	}
}
