using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class MoraleTempExpView : BattleVisibleChildView
{
	private enum EChildType
	{
		LevelText,
		LevelMaxSprite,
		UnitPanel,
		UnitItem,
		LevelAnimItem
	}

	private enum EAnimState
	{
		None,
		StepByStep,
		CrossLevel,
		ReduceExp,
		ReduceLevel,
		MaxLevel
	}

	public enum ETweenAnimType
	{
		In,
		Out,
		Break,
		Red
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddExpUnit_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleTempExpView _003C_003E4__this;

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
			MoraleTempExpView moraleTempExpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					MoraleTempExpUnit moraleTempExpUnit = new MoraleTempExpUnit();
					moraleTempExpView.ExpUnits.Add(moraleTempExpUnit);
					UniTask val = moraleTempExpUnit.CreateByResourceIdAsync("UiItem_MoraleFightBarArrow");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddExpUnit_003Ed__29>(ref val2, ref this);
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
	private struct _003COnCreateAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleTempExpView _003C_003E4__this;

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
			MoraleTempExpView moraleTempExpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>(10);
					for (int i = 0; i < 10; i++)
					{
						list.Add(moraleTempExpView.AddExpUnit());
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__25>(ref val2, ref this);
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

	private const int EXP_UNIT_COUNT = 10;

	public const float EXP_PROGRESS_STEP = 0.1f;

	private const int EXP_UNIT_TWEEN_INTERVAL = 20;

	private const int CROSS_LEVEL_DIFF = 3;

	private UUIArtText? LevelText;

	private UUIItem? UnitPanel;

	private UUISprite? LevelMaxSprite;

	private UUIItem? LevelAnimItem;

	private readonly List<MoraleTempExpUnit> ExpUnits = new List<MoraleTempExpUnit>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private int CurrentLevel = 1;

	private int TargetLevel = 1;

	private int MaxLevel = 1;

	private float TargetExpProgress;

	private bool IsAddProgress = true;

	private int CurrentUnitIndex = -1;

	private TimerHandle? TweenAnimTimer;

	private EAnimState AnimState;

	private bool IsPendingPlayNext;

	private int ExpUnitTweenInterval = 20;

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

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__25))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		InitChildType(EBattleUiChild.RoleState);
		AddEvents();
		MaxLevel = MoraleBattleModel.Instance.GetTempMoraleMaxLevel();
		ExpUnitTweenInterval = Math.Max(20, ConfigCommonParamById.GetIntConfig("MoraleTempExpUnitInterval") ?? 20);
		CrossLevelDiff = ConfigCommonParamById.GetIntConfig("MoraleTempExpCrossLevel") ?? 3;
		LevelText = GetArtText(0);
		UnitPanel = GetItem(2);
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
		for (int i = 0; i < ExpUnits.Count; i++)
		{
			MoraleTempExpUnit moraleTempExpUnit = ExpUnits[i];
			moraleTempExpUnit.SetIndex(i);
			if (i % 2 == 1)
			{
				moraleTempExpUnit.GetRootItem().SetUIRelativeRotation(ref val);
			}
			moraleTempExpUnit.GetRootItem().SetUIParent(UnitPanel, false);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (MoraleTempExpUnit expUnit in ExpUnits)
		{
			expUnit.Clean();
		}
		ExpUnits.Clear();
		base.OnBeforeDestroy();
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	[AsyncStateMachine(typeof(_003CAddExpUnit_003Ed__29))]
	private UniTask AddExpUnit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddExpUnit_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddExpUnit_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnMoraleTempExpChanged, (Delegate)new Action<int, int, int, int>(OnMoraleTempExpChanged));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnMoraleTempExpChanged, (Delegate)new Action<int, int, int, int>(OnMoraleTempExpChanged));
	}

	protected override void OnShowBattleChildView()
	{
		RefreshMoraleInfo();
	}

	protected override void OnHideBattleChildView()
	{
		StopCurrentState();
		AnimState = EAnimState.None;
	}

	private void RefreshMoraleInfo()
	{
		MoraleBattleModel instance = MoraleBattleModel.Instance;
		CurrentLevel = instance.GetTempMoraleLevel();
		TargetLevel = CurrentLevel;
		TargetExpProgress = instance.GetTempMoraleExpProgress();
		MaxLevel = instance.GetTempMoraleMaxLevel();
		ResetAllUnit(TargetExpProgress);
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
		int num = MoraleBattleModel.Instance.GetMoraleLevel() + tempLevel;
		UUIArtText? levelText = LevelText;
		if (levelText != null)
		{
			levelText.SetText(num.ToString());
		}
	}

	private void OnMoraleTempExpChanged(int oldExp, int newExp, int oldLevel, int newLevel)
	{
		if (!GetVisible() || (oldExp == newExp && oldLevel == newLevel))
		{
			return;
		}
		MoraleBattleModel instance = MoraleBattleModel.Instance;
		if (newLevel == oldLevel)
		{
			IsAddProgress = newExp > oldExp;
		}
		else
		{
			IsAddProgress = newLevel > oldLevel;
			MaxLevel = instance.GetTempMoraleMaxLevel();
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
				int tempMoraleLevelUpExp = instance.GetTempMoraleLevelUpExp(oldLevel);
				int item = tempLevelExpRange.Item1;
				float progress = (float)(oldExp - item) / (float)tempMoraleLevelUpExp;
				TargetExpProgress = instance.GetTempMoraleExpProgress();
				CurrentLevel = oldLevel;
				TargetLevel = newLevel;
				RefreshTempLevelText(oldLevel);
				ResetAllUnit(progress);
				PlayTweenByNextUnit(needOffset: true);
			}
			else if ((AnimState == EAnimState.CrossLevel) | flag)
			{
				TargetExpProgress = instance.GetTempMoraleExpProgress();
				CurrentLevel = newLevel;
				TargetLevel = newLevel;
				if (flag)
				{
					PlayCrossLevelAnim();
				}
			}
			else if (AnimState == EAnimState.StepByStep)
			{
				TargetExpProgress = instance.GetTempMoraleExpProgress();
				TargetLevel = newLevel;
			}
			else if (AnimState == EAnimState.ReduceLevel || AnimState == EAnimState.ReduceExp)
			{
				TargetExpProgress = instance.GetTempMoraleExpProgress();
				TargetLevel = newLevel;
				IsPendingPlayNext = true;
			}
		}
		else
		{
			TargetExpProgress = instance.GetTempMoraleExpProgress();
			CurrentLevel = newLevel;
			TargetLevel = newLevel;
			ResetAllUnit(TargetExpProgress, ETweenAnimType.Red);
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
			ResetAllUnit(TargetExpProgress);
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
				PlayTweenByNextUnit();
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
		UUIItem? unitPanel = UnitPanel;
		if (unitPanel != null)
		{
			unitPanel.SetUIActive(true);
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
		UUIItem? unitPanel = UnitPanel;
		if (unitPanel != null)
		{
			unitPanel.SetUIActive(true);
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

	private void ResetAllUnit(float progress, ETweenAnimType? playTween = null)
	{
		CurrentUnitIndex = -1;
		foreach (MoraleTempExpUnit expUnit in ExpUnits)
		{
			expUnit.Reset();
			if (expUnit.IsShowUnit(progress))
			{
				CurrentUnitIndex = expUnit.Index;
				expUnit.ShowUnit();
				if (playTween.HasValue)
				{
					expUnit.PlayTweenAnim(playTween.Value);
				}
			}
			else
			{
				expUnit.HideUnit();
			}
		}
	}

	private void PlayTweenByNextUnit(bool needOffset = false)
	{
		int num = (IsAddProgress ? (CurrentUnitIndex + 1) : (CurrentUnitIndex - 1));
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
				ResetAllUnit(0f);
				PlayLevelUpAnim();
				if (CurrentLevel == MaxLevel)
				{
					PlayMaxLevelAnim();
				}
				else
				{
					PlayTweenByNextUnit();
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
				ResetAllUnit(1f);
				PlayTweenByNextUnit(needOffset: true);
			}
			else
			{
				AnimState = EAnimState.None;
			}
			return;
		}
		MoraleTempExpUnit moraleTempExpUnit = ExpUnits[num];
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
			if (moraleTempExpUnit.IsShowUnit(progress))
			{
				CurrentUnitIndex = num;
				moraleTempExpUnit.ShowUnit();
				moraleTempExpUnit.PlayTweenIn();
				DelayPlayNextTween();
				AnimState = EAnimState.StepByStep;
			}
			else
			{
				AnimState = EAnimState.None;
			}
		}
		else if (moraleTempExpUnit.IsHideUnit(progress))
		{
			CurrentUnitIndex = num;
			moraleTempExpUnit.HideUnit();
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
			PlayTweenByNextUnit();
		}), (float)Math.Max(20, ExpUnitTweenInterval), (Stat)null, (string)null, true, 1f);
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
