using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackFight : UiPanelBase
{
	private enum EComponents
	{
		BtnFight,
		PnlStart,
		PnlMatching,
		SprMatchingBar,
		PnlMatchingRotate,
		TxtLeftCost,
		TxtRightCost,
		SprDark,
		ItemIcon,
		ItemIconAddtional
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnClickFightAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackFight _003C_003E4__this;

		public DangoBrawlBattleManager manager;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackFight dangoBrawlBackpackFight = _003C_003E4__this;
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
						goto IL_011b;
					}
					dangoBrawlBackpackFight.MatchingCanceled = false;
					dangoBrawlBackpackFight.SetState(EDangoBrawlFightState.Matching);
					if (dangoBrawlBackpackFight.MatchingSeqPromise == null)
					{
						goto IL_0092;
					}
					val2 = dangoBrawlBackpackFight.MatchingSeqPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnClickFightAsync_003Ed__49>(ref val, ref this);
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
				goto IL_0092;
				IL_011b:
				val.GetResult();
				if (!dangoBrawlBackpackFight.MatchingCanceled)
				{
					dangoBrawlBackpackFight.SetState(EDangoBrawlFightState.Enter);
					EDangoBrawlFsmState stateType = (manager.NeedTrashTalk ? EDangoBrawlFsmState.TrashTalkState : EDangoBrawlFsmState.FightingState);
					manager.GetBattleFsm()?.ChangeState(stateType);
					manager.NeedTrashTalk = false;
				}
				goto end_IL_000e;
				IL_0092:
				if (!dangoBrawlBackpackFight.MatchingCanceled)
				{
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlBackpackFight.PlayMatchingProgressAsync(),
						manager.LoadEntityResource()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnClickFightAsync_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_011b;
				}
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
	private struct _003CPlayMatchingProgressAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackFight _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackFight dangoBrawlBackpackFight = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					DangoBrawlBackpackFight dangoBrawlBackpackFight2 = _003C_003E4__this;
					dangoBrawlBackpackFight.StopMatchingTick();
					dangoBrawlBackpackFight.MatchingElapsedMs = 0f;
					dangoBrawlBackpackFight.MatchingCanceled = false;
					dangoBrawlBackpackFight.SetMatchinProgress(0f);
					CustomPromise promise = new CustomPromise();
					dangoBrawlBackpackFight.MatchingPromise = promise;
					Action<float> action = (float deltaMs) =>
					{
						dangoBrawlBackpackFight2.OnMatchingTick(deltaMs, promise);
					};
					dangoBrawlBackpackFight.MatchingTickId = TickSystem.Instance.Add(action, "DangoBrawlMatchingProgress", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMatchingProgressAsync_003Ed__40>(ref val, ref this);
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
				dangoBrawlBackpackFight.MatchingPromise = null;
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

	private ActivityDangoBrawlData ActData;

	private EDangoBrawlFightState State;

	private int WinCount = -1;

	private int LoseCount = -1;

	private int MatchingTickId = -1;

	private float MatchingElapsedMs;

	private bool MatchingCanceled;

	private long MatchingBoundFrame = -1L;

	private CustomPromise? MatchingPromise;

	private CustomPromise? MatchingSeqPromise;

	private float MatchingDurationMs = 10000f;

	private bool IsExternalInteractive = true;

	private bool IsOverWeight;

	private UiSequencePlayer? SequencePlayer;

	private UUIButtonComponent? StartFightBtn => GetButton(0);

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickFight));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is ActivityDangoBrawlData activityDangoBrawlData)
		{
			ActData = activityDangoBrawlData;
			Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(activityDangoBrawlData.Id);
			int? num;
			if (!activityConfigById.HasValue)
			{
				num = null;
			}
			else
			{
				DangoBrawlActivity valueOrDefault = activityConfigById.GetValueOrDefault();
				num = valueOrDefault.StartFightDuringTime;
			}
			MatchingDurationMs = ((float?)num) ?? MatchingDurationMs;
			CreateSequencePlayer();
			SetState(EDangoBrawlFightState.Default);
			RefreshView();
			RefreshFightEnable();
			BindEvents();
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnbindGlobalInput();
		StopMatchingTick();
		ClearSequencePlayer();
		UnbindEvents();
	}

	public void ClickFight()
	{
		OnClickFight();
	}

	public bool IsFightBtnInteractive()
	{
		if (IsExternalInteractive)
		{
			return !IsOverWeight;
		}
		return false;
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlLoseCountChanged, (Action)OnLoseCountChanged);
	}

	private void UnbindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlLoseCountChanged, (Action)OnLoseCountChanged);
	}

	private void CreateSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnStartSequenceEvent(OnStartSequenceEvent);
			SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void BindGlobalInput()
	{
		MatchingBoundFrame = UKismetSystemLibrary.GetFrameCount();
		EventSystem.Instance.Add<bool, FKey>(EEventName.OnInputAnyKey, OnGlobalAnyKey);
		InputDistributeController.Instance.BindTouch(0, OnGlobalTouchAction);
	}

	private void UnbindGlobalInput()
	{
		MatchingBoundFrame = -1L;
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnGlobalAnyKey));
		InputDistributeController.Instance.UnBindTouch(0, OnGlobalTouchAction);
	}

	private void TryCancelMatchingByHit()
	{
		if (State == EDangoBrawlFightState.Matching)
		{
			UUIItem nowHitComponent = LguiEventSystemManager.Instance.GetNowHitComponent();
			if (!IsHitOnFightButton(nowHitComponent))
			{
				CancelMatching();
			}
		}
	}

	private void CancelMatching()
	{
		if (State == EDangoBrawlFightState.Matching)
		{
			MatchingCanceled = true;
			StopMatchingTick();
			MatchingElapsedMs = 0f;
			SetState(EDangoBrawlFightState.Default);
			CompleteMatchingSeq();
			CustomPromise? matchingPromise = MatchingPromise;
			if (matchingPromise != null)
			{
				matchingPromise.SetResult();
			}
		}
	}

	private void CompleteMatchingSeq()
	{
		CustomPromise? matchingSeqPromise = MatchingSeqPromise;
		MatchingSeqPromise = null;
		if (matchingSeqPromise != null)
		{
			matchingSeqPromise.SetResult();
		}
	}

	private bool IsHitOnFightButton(UUIItem? hit)
	{
		if (hit == null)
		{
			return false;
		}
		UUIButtonComponent? startFightBtn = StartFightBtn;
		UUIItem val = ((startFightBtn != null) ? ((ULGUIBehaviour)startFightBtn).GetRootComponent() : null);
		if (val == null)
		{
			return false;
		}
		UUIItem val2 = hit;
		int num = 0;
		while (val2 != null && num < 32)
		{
			if (val2 == val)
			{
				return true;
			}
			val2 = val2.GetParentAsUIItem();
			num++;
		}
		return false;
	}

	private void SetState(EDangoBrawlFightState val)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		EDangoBrawlFightState state = State;
		State = val;
		if (state != EDangoBrawlFightState.Matching && val == EDangoBrawlFightState.Matching)
		{
			BindGlobalInput();
			MatchingSeqPromise = new CustomPromise();
			SequencePlayer?.PlaySequencePurely("Matching");
		}
		else if (state == EDangoBrawlFightState.Matching && val != EDangoBrawlFightState.Matching)
		{
			UnbindGlobalInput();
			if (val == EDangoBrawlFightState.Default)
			{
				SequencePlayer?.PlaySequencePurely("Return");
			}
		}
		UpdateStateView();
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlFightStateModify, val, state);
	}

	private void UpdateStateView()
	{
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		switch (State)
		{
		case EDangoBrawlFightState.Default:
			UpdateWatingState();
			break;
		case EDangoBrawlFightState.Matching:
			UpdateMatchingState();
			break;
		}
	}

	private void UpdateWatingState()
	{
		GetItem(1).SetUIActive(true);
	}

	private void UpdateMatchingState()
	{
		GetItem(2).SetUIActive(true);
		SetMatchinProgress(0f);
	}

	private void RefreshView()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlInstBaseNotify instBase = ActData.InstBase;
		if (instBase == null)
		{
			return;
		}
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(instBase.ChallengeId);
		if (challengeConfigById.HasValue)
		{
			int winCount = instBase.WinCount;
			int loseCount = instBase.LoseCount;
			DangoBrawlChallenge value = challengeConfigById.Value;
			int winCount2 = value.WinCount;
			value = challengeConfigById.Value;
			int additionRound = value.AdditionRound;
			value = challengeConfigById.Value;
			int hpCount = value.HpCount;
			bool flag = winCount >= winCount2 && additionRound > 0;
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(flag ? $"{winCount - winCount2}/{additionRound}" : $"{winCount}/{winCount2}", true);
			}
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				text2.SetText($"{hpCount - loseCount}/{hpCount}", true);
			}
			if (LoseCount >= 0 && LoseCount > loseCount)
			{
				SequencePlayer?.PlaySequencePurely("HeartUp");
			}
			WinCount = winCount;
			LoseCount = loseCount;
		}
	}

	private void SetMatchinProgress(float val)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.166f + 0.668f * val;
		GetSprite(3).SetFillAmount(num);
		float num2 = (1f - num) * 360f;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			FRotator val2 = new FRotator(0f, num2, 0f);
			item.SetUIRelativeRotation(ref val2);
		}
	}

	public void SetFightBtnInteractive(bool interactive)
	{
		IsExternalInteractive = interactive;
		RefreshFightBtnInteractive();
	}

	private void RefreshFightBtnInteractive()
	{
		bool flag = IsExternalInteractive && !IsOverWeight;
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayMatchingProgressAsync_003Ed__40))]
	private UniTask PlayMatchingProgressAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMatchingProgressAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMatchingProgressAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopMatchingTick()
	{
		if (MatchingTickId != -1)
		{
			TickSystem.Instance.Remove(MatchingTickId);
			MatchingTickId = -1;
		}
	}

	private void RefreshFightEnable()
	{
		UUIButtonComponent? startFightBtn = StartFightBtn;
		if (startFightBtn != null)
		{
			((UUISelectableComponent)startFightBtn).SetSelfInteractive(true);
		}
		int num = DangoBrawlModel.Instance.GetDataController()?.GetViewCost() ?? 0;
		int num2 = ActData.FightersServerData.GetSelfFighter()?.Cost ?? 0;
		bool flag = num > num2;
		UUIButtonComponent? startFightBtn2 = StartFightBtn;
		if (startFightBtn2 != null)
		{
			((ULGUIBehaviour)startFightBtn2).SetEnable(!flag);
		}
		IsOverWeight = flag;
		RefreshFightBtnInteractive();
	}

	private void OnStartSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnEndSequenceEvent(string sequenceStartEvent)
	{
		if (sequenceStartEvent == "Matching")
		{
			CompleteMatchingSeq();
		}
	}

	private void OnMatchingTick(float deltaMs, CustomPromise promise)
	{
		MatchingElapsedMs += deltaMs;
		float num = MatchingElapsedMs / MatchingDurationMs;
		if (num >= 1f)
		{
			num = 1f;
			SetMatchinProgress(num);
			StopMatchingTick();
			promise.SetResult();
		}
		else
		{
			SetMatchinProgress(num);
		}
	}

	private void OnGlobalAnyKey(bool bPress, FKey key)
	{
		if (bPress && UKismetSystemLibrary.GetFrameCount() != MatchingBoundFrame)
		{
			TryCancelMatchingByHit();
		}
	}

	private void OnGlobalTouchAction(string _, InputDistributeDefine.ITouchData touchData, InputIdentification __)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchEnd && UKismetSystemLibrary.GetFrameCount() != MatchingBoundFrame)
		{
			TryCancelMatchingByHit();
		}
	}

	private void OnClickFight()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (State == EDangoBrawlFightState.Matching)
		{
			CancelMatching();
		}
		else if (!DangoBrawlViewManager.TryBlockIfHolding() && !DangoBrawlViewManager.TryBlockIfLayerMode() && !DangoBrawlViewManager.TryBlockIfThreeChoose() && !DangoBrawlViewManager.TryBlockIfOverWeight() && !DangoBrawlViewManager.TryBlockIfLayerMode())
		{
			DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
			UniTaskExtensions.Forget(OnClickFightAsync(battleManager));
		}
	}

	[AsyncStateMachine(typeof(_003COnClickFightAsync_003Ed__49))]
	private UniTask OnClickFightAsync(DangoBrawlBattleManager manager)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickFightAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.manager = manager;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickFightAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCostChanged()
	{
		RefreshFightEnable();
	}

	private void OnLoseCountChanged()
	{
		RefreshView();
	}
}
