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

public class FlagChallengeExpView : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		Default = 1
	}

	private enum EComponentType
	{
		AddExpBar,
		ChangeExpBar,
		LevelText,
		ExpValuePanel,
		AddExpText,
		CurrentExpText,
		MoraleAnimItem,
		LevelMaxItem,
		LevelMaxLightTexture,
		LevelMaxBgTexture,
		LevelMaxText,
		LevelBgTexture,
		LevelBgSprite,
		DisableItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeExpView _003C_003E4__this;

		private FlagChallengeAnimItem _003CflagChallengeAnimItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeExpView flagChallengeExpView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				_003CflagChallengeAnimItem_003E5__2 = new FlagChallengeAnimItem();
				UUIItem item = flagChallengeExpView.GetItem(6);
				if (item != null)
				{
					UniTask val2 = _003CflagChallengeAnimItem_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
				val.GetResult();
				flagChallengeExpView.FlagChallengeAnimItem = _003CflagChallengeAnimItem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CflagChallengeAnimItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CflagChallengeAnimItem_003E5__2 = null;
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

	private const float UI_BAR_MIN_PERCENT = 0f;

	private const float UI_BAR_MAX_PERCENT = 0.3f;

	private const float PROGRESS_ANIM_DURATION = 1000f;

	private const float EXP_TEXT_STAY_DURATION = 2000f;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]FlagChallengeExpView", "", "");

	private UUISprite? AddExpBar;

	private UUISprite? ChangeExpBar;

	private UUIArtText? LevelText;

	private UUIItem? ExpValuePanel;

	private UUIText? AddExpText;

	private UUIText? CurrentExpText;

	private UUITexture? LevelMaxLightTexture;

	private UUITexture? LevelMaxBgTexture;

	private UUITexture? LevelMaxText;

	private UUISprite? LevelBgSprite;

	private UUIItem? DisableItem;

	private FlagChallengeAnimItem? FlagChallengeAnimItem;

	private int CacheOldExp;

	private int CacheOldLevel;

	private bool IsPlaying;

	private int CurrentLevel;

	private float CurrentExpProgress;

	private int TargetLevel;

	private float TargetExpProgress;

	private float ProgressAnimSpeed;

	private bool IsAddProgress = true;

	private bool IsLevelUp;

	private int MaxLevel;

	private bool IsPendingChangeInfo;

	private bool IsShowFlagChallengeUi;

	private LevelSequencePlayer? LevelSequencePlayer;

	private TimerHandle? ExpTextTimer;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__35))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddExpBar = GetSprite(0);
		ChangeExpBar = GetSprite(1);
		LevelText = GetArtText(2);
		ExpValuePanel = GetItem(3);
		AddExpText = GetText(4);
		CurrentExpText = GetText(5);
		LevelMaxLightTexture = GetTexture(8);
		LevelMaxBgTexture = GetTexture(9);
		LevelMaxText = GetTexture(10);
		LevelBgSprite = GetSprite(12);
		DisableItem = GetItem(13);
		UUISprite? addExpBar = AddExpBar;
		if (addExpBar != null)
		{
			addExpBar.SetFillAmount(0f);
		}
		UUISprite? changeExpBar = ChangeExpBar;
		if (changeExpBar != null)
		{
			changeExpBar.SetFillAmount(0f);
		}
		UUIArtText? levelText = LevelText;
		if (levelText != null)
		{
			levelText.SetText("1");
		}
		UUIItem? expValuePanel = ExpValuePanel;
		if (expValuePanel != null)
		{
			expValuePanel.SetUIActive(false);
		}
		UUISprite? changeExpBar2 = ChangeExpBar;
		if (changeExpBar2 != null)
		{
			((UUIItem)changeExpBar2).SetUIActive(false);
		}
		FlagChallengeAnimItem?.SetUiActive(visibility: false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer?.BindSequenceCloseEvent(OnSequenceEnd);
	}

	protected override void OnBeforeDestroy()
	{
		if (ExpTextTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(ExpTextTimer);
			ExpTextTimer = null;
		}
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		AddEvents();
	}

	public override void Reset()
	{
		RemoveEvents();
		LevelSequencePlayer?.Clear();
		IsPendingChangeInfo = false;
		FlagChallengeAnimItem?.Clear();
		base.Reset();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnFlagChallengeExpChanged, (Delegate)new Action<int, int, int, int>(OnFlagChallengeExpChanged));
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Add(EEventName.LoadingViewOnAfterShow, (Action)OnRefreshPendingChangeInfo);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeExpChanged, (Delegate)new Action<int, int, int, int>(OnFlagChallengeExpChanged));
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.LoadingViewOnAfterShow, (Action)OnRefreshPendingChangeInfo);
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close" && !FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			SetVisible(1, bVisible: false);
		}
	}

	public void StartShow()
	{
		IsShowFlagChallengeUi = true;
		RefreshFlagChallengeInfo();
		SetVisible(1, bVisible: true);
		PlayStartShowAnim();
		OnBattleStateChanged(FormationDataController.Instance.GlobalIsInFight);
	}

	public void EndShow()
	{
		IsShowFlagChallengeUi = false;
		PlayEndShowAnim();
	}

	private void PlayStartShowAnim()
	{
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely("Start");
		FlagChallengeAnimItem?.PlayStartShowAnim();
		FlagChallengeAnimItem?.SetUiActive(visibility: true);
	}

	private void PlayEndShowAnim()
	{
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely("Close");
		FlagChallengeAnimItem?.PlayEndShowAnim();
		FlagChallengeAnimItem?.SetUiActive(visibility: true);
	}

	private void PlayLevelUpAnim()
	{
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("Up"))
		{
			LevelSequencePlayer?.StopSequenceByKey("Up", needEvent: false, toLastFrame: true);
		}
		LevelSequencePlayer?.PlaySequencePurely("Up");
	}

	public void Tick(float delta)
	{
		if (!GetVisible() || ProgressAnimSpeed == 0f)
		{
			IsPlaying = false;
			return;
		}
		IsPlaying = true;
		float num = delta * ProgressAnimSpeed;
		CurrentExpProgress += num;
		float num2 = 0f;
		if (CurrentLevel == TargetLevel)
		{
			num2 = TargetExpProgress;
			if (IsAddProgress)
			{
				CurrentExpProgress = Math.Min(TargetExpProgress, CurrentExpProgress);
			}
			else
			{
				CurrentExpProgress = Math.Max(TargetExpProgress, CurrentExpProgress);
			}
			if (CurrentExpProgress == TargetExpProgress)
			{
				num2 = 0f;
				ProgressAnimSpeed = 0f;
				DelayHideExpText();
			}
		}
		else
		{
			if (IsAddProgress)
			{
				num2 = 1f;
			}
			if (IsAddProgress && CurrentExpProgress > 1f)
			{
				int num3 = (int)Math.Floor(CurrentExpProgress);
				CurrentLevel = Math.Min(MaxLevel, Math.Min(TargetLevel, CurrentLevel + num3));
				UUIArtText? levelText = LevelText;
				if (levelText != null)
				{
					levelText.SetText(CurrentLevel.ToString());
				}
				PlayLevelUpAnim();
				if (CurrentLevel == TargetLevel)
				{
					if (CurrentLevel == MaxLevel)
					{
						CurrentExpProgress = 1f;
						RefreshLevelMaxItem();
					}
					else
					{
						CurrentExpProgress = Math.Min(TargetExpProgress, CurrentExpProgress - 1f);
					}
				}
				else
				{
					CurrentExpProgress -= num3;
				}
			}
			else if (!IsAddProgress && CurrentExpProgress < 0f)
			{
				int num4 = (int)Math.Abs(Math.Floor(CurrentExpProgress));
				CurrentLevel = Math.Min(MaxLevel, Math.Max(TargetLevel, CurrentLevel - num4));
				UUIArtText? levelText2 = LevelText;
				if (levelText2 != null)
				{
					levelText2.SetText(CurrentLevel.ToString());
				}
				if (CurrentLevel == TargetLevel)
				{
					CurrentExpProgress = Math.Max(TargetExpProgress, CurrentExpProgress + 1f);
				}
				else
				{
					CurrentExpProgress += num4;
				}
			}
			else if (!IsAddProgress && CurrentLevel == MaxLevel)
			{
				CurrentLevel = Math.Max(TargetLevel, CurrentLevel - 1);
				UUIArtText? levelText3 = LevelText;
				if (levelText3 != null)
				{
					levelText3.SetText(CurrentLevel.ToString());
				}
				RefreshLevelMaxItem();
			}
		}
		float fillAmount = MathUtils.Instance.RangeClamp(CurrentExpProgress, 0f, 1f, 0f, 0.3f);
		UUISprite? addExpBar = AddExpBar;
		if (addExpBar != null)
		{
			addExpBar.SetFillAmount(fillAmount);
		}
		if (num2 > 0f && IsAddProgress)
		{
			float fillAmount2 = MathUtils.Instance.RangeClamp(num2, 0f, 1f, 0f, 0.3f);
			UUISprite? changeExpBar = ChangeExpBar;
			if (changeExpBar != null)
			{
				changeExpBar.SetFillAmount(fillAmount2);
			}
			UUISprite? changeExpBar2 = ChangeExpBar;
			if (changeExpBar2 != null)
			{
				((UUIItem)changeExpBar2).SetUIActive(true);
			}
		}
		else
		{
			UUISprite? changeExpBar3 = ChangeExpBar;
			if (changeExpBar3 != null)
			{
				((UUIItem)changeExpBar3).SetUIActive(false);
			}
		}
		int value = ((CurrentLevel == MaxLevel) ? (CurrentLevel - 1) : CurrentLevel);
		int targetLevelUpExp = FlagChallengeModel.Instance.GetTargetLevelUpExp(FlagChallengeBattleModel.Instance.ActivityId, value);
		UUIText? currentExpText = CurrentExpText;
		if (currentExpText != null)
		{
			currentExpText.SetText($"{Math.Floor((float)targetLevelUpExp * CurrentExpProgress)} / {targetLevelUpExp}", true);
		}
	}

	private void RefreshFlagChallengeInfo()
	{
		int activityId = FlagChallengeBattleModel.Instance.ActivityId;
		int calculatedLevel = FlagChallengeModel.Instance.GetCalculatedLevel(activityId);
		int calculatedLevelExp = FlagChallengeModel.Instance.GetCalculatedLevelExp(activityId);
		float targetLevelExpProgress = FlagChallengeModel.Instance.GetTargetLevelExpProgress(activityId, calculatedLevel, calculatedLevelExp);
		CurrentLevel = calculatedLevel;
		TargetLevel = calculatedLevel;
		UUIArtText? levelText = LevelText;
		if (levelText != null)
		{
			levelText.SetText(calculatedLevel.ToString());
		}
		CurrentExpProgress = targetLevelExpProgress;
		float fillAmount = MathUtils.Instance.RangeClamp(targetLevelExpProgress, 0f, 1f, 0f, 0.3f);
		UUISprite? addExpBar = AddExpBar;
		if (addExpBar != null)
		{
			addExpBar.SetFillAmount(fillAmount);
		}
		UUISprite? changeExpBar = ChangeExpBar;
		if (changeExpBar != null)
		{
			((UUIItem)changeExpBar).SetUIActive(false);
		}
		MaxLevel = FlagChallengeModel.Instance.GetMaxLevel(activityId);
		RefreshLevelMaxItem();
	}

	private void OnFlagChallengeExpChanged(int oldExp, int newExp, int oldLevel, int newLevel)
	{
		if (!GetVisible())
		{
			return;
		}
		if (newLevel < oldLevel || newExp < oldExp)
		{
			IsPendingChangeInfo = true;
			return;
		}
		int num = (IsPlaying ? CacheOldLevel : oldLevel);
		int num2 = (IsPlaying ? CacheOldExp : oldExp);
		int num3 = newLevel - num;
		if (num3 != 0)
		{
			if (newLevel == MaxLevel)
			{
				num3--;
			}
			else if (num == MaxLevel)
			{
				num3++;
			}
		}
		int activityId = FlagChallengeBattleModel.Instance.ActivityId;
		float targetLevelExpProgress = FlagChallengeModel.Instance.GetTargetLevelExpProgress(activityId, newLevel, newExp);
		float num4 = (float)num3 + targetLevelExpProgress - CurrentExpProgress;
		ProgressAnimSpeed = num4 / 1000f;
		TargetLevel = newLevel;
		TargetExpProgress = targetLevelExpProgress;
		IsAddProgress = ProgressAnimSpeed >= 0f;
		IsLevelUp = newLevel > num;
		if (!IsPlaying)
		{
			CurrentLevel = oldLevel;
			int targetLevelUpExp = FlagChallengeModel.Instance.GetTargetLevelUpExp(activityId, oldLevel);
			UUIText? currentExpText = CurrentExpText;
			if (currentExpText != null)
			{
				currentExpText.SetText($"{oldExp} / {targetLevelUpExp}", true);
			}
			CacheOldLevel = oldLevel;
			CacheOldExp = oldExp;
		}
		int value = newExp - num2;
		LguiUtil.Instance.SetLocalTextNew(AddExpText, "PrefabTextItem_147616326_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Abs(value)));
		UUIItem? expValuePanel = ExpValuePanel;
		if (expValuePanel != null)
		{
			expValuePanel.SetUIActive(ProgressAnimSpeed != 0f);
		}
		FlagChallengeAnimItem?.SetUiActive(visibility: false);
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowFlagChallengeUi)
		{
			UUITexture? levelMaxLightTexture = LevelMaxLightTexture;
			if (levelMaxLightTexture != null)
			{
				((UUIItem)levelMaxLightTexture).SetUIActive(!isInBattleState);
			}
			UUISprite? addExpBar = AddExpBar;
			if (addExpBar != null)
			{
				bool flag = isInBattleState;
				Nullable val = ((UUIItem)AddExpBar).changeColor;
				((UUIItem)addExpBar).SetChangeColor(flag, ref val);
			}
			UUIArtText? levelText = LevelText;
			if (levelText != null)
			{
				bool flag2 = isInBattleState;
				Nullable val = ((UUIItem)LevelText).changeColor;
				((UUIItem)levelText).SetChangeColor(flag2, ref val);
			}
			UUIArtText? levelText2 = LevelText;
			if (levelText2 != null)
			{
				((UUIItem)levelText2).SetUIActive(!isInBattleState);
			}
			UUITexture? levelMaxBgTexture = LevelMaxBgTexture;
			if (levelMaxBgTexture != null)
			{
				bool flag3 = isInBattleState;
				Nullable val = ((UUIItem)LevelMaxBgTexture).changeColor;
				((UUIItem)levelMaxBgTexture).SetChangeColor(flag3, ref val);
			}
			UUITexture? levelMaxText = LevelMaxText;
			if (levelMaxText != null)
			{
				bool flag4 = isInBattleState;
				Nullable val = ((UUIItem)LevelMaxText).changeColor;
				((UUIItem)levelMaxText).SetChangeColor(flag4, ref val);
			}
			UUISprite? levelBgSprite = LevelBgSprite;
			if (levelBgSprite != null)
			{
				bool flag5 = isInBattleState;
				Nullable val = ((UUIItem)LevelBgSprite).changeColor;
				((UUIItem)levelBgSprite).SetChangeColor(flag5, ref val);
			}
			UUIItem? disableItem = DisableItem;
			if (disableItem != null)
			{
				disableItem.SetUIActive(isInBattleState);
			}
		}
	}

	private void OnRefreshPendingChangeInfo()
	{
		if (IsPendingChangeInfo)
		{
			RefreshFlagChallengeInfo();
			IsPendingChangeInfo = false;
		}
	}

	private void DelayHideExpText()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		if (ExpTextTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(ExpTextTimer);
		}
		ExpTextTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			if (IsLevelUp)
			{
				FlagChallengeAnimItem?.PlayLevelUpAnim();
				FlagChallengeAnimItem?.SetUiActive(visibility: true);
			}
			UUIItem? expValuePanel = ExpValuePanel;
			if (expValuePanel != null)
			{
				expValuePanel.SetUIActive(false);
			}
			ExpTextTimer = null;
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private void RefreshLevelMaxItem()
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(CurrentLevel == MaxLevel);
		}
	}

	public UUIItem GetLevelBgTextureItem()
	{
		return (UUIItem)(object)GetTexture(11);
	}
}
