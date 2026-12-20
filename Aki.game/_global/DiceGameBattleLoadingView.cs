using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

public sealed class DiceGameBattleLoadingView : LoadingViewBase
{
	private enum EComponents
	{
		PlayerInfoRoot,
		OpponentInfoRoot,
		ProgressArtText,
		MatchTypeText,
		PnlChallenge
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleLoadingView diceGameBattleLoadingView = _003C_003E4__this;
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
						goto IL_01fb;
					}
					diceGameBattleLoadingView.Self = new DiceGameLoadingInfoPanel();
					diceGameBattleLoadingView.Opponent = new DiceGameLoadingInfoPanel();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						diceGameBattleLoadingView.Self.CreateThenShowByActorAsync(((UActorComponent)diceGameBattleLoadingView.GetItem(0)).GetOwner()),
						diceGameBattleLoadingView.Opponent.CreateThenShowByActorAsync(((UActorComponent)diceGameBattleLoadingView.GetItem(1)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				DiceGameEntryContext context = diceGameBattleLoadingView.GetContext();
				int activityId = context?.ActivityId ?? 0;
				DiceGameEntryController.CheckActivityId(activityId, "DiceGameBattleLoadingView");
				int num2 = context?.NpcId ?? 0;
				UniTask[] array = new UniTask[2]
				{
					diceGameBattleLoadingView.Self.RefreshAsync(activityId, context?.RankLevel ?? 0, PlayerInfoModel.Instance?.GetPlayerName() ?? string.Empty, DiceGameUtil.GetPlayerPortrait(activityId)),
					default
				};
				DiceGameLoadingInfoPanel? opponent = diceGameBattleLoadingView.Opponent;
				int rankLevel = context?.NpcRankLevel ?? 0;
				string npcName = DiceGameEntryController.GetNpcName(num2);
				Nullable npc = DiceGameConfig.Instance.GetNpc(num2);
				object obj;
				if (!npc.HasValue)
				{
					obj = null;
				}
				else
				{
					DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
					obj = valueOrDefault.NpcPose;
				}
				if (obj == null)
				{
					obj = string.Empty;
				}
				array[1] = opponent.RefreshAsync(activityId, rankLevel, npcName, (string)obj);
				val2 = UniTask.WhenAll(array);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_01fb;
				IL_01fb:
				val.GetResult();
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleLoadingView _003C_003E4__this;

		private int _003CwaitStartTick_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleLoadingView diceGameBattleLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				bool flag = diceGameBattleLoadingView.TryBeginNativeStartSequence();
				BlackScreenController.Instance.RemoveBlackScreen("None", "PreWarLeaveScene");
				BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
				BlackScreenController.Instance.RemoveBlackScreen("None", "LoginFinish");
				if (flag)
				{
					_003CwaitStartTick_003E5__2 = Environment.TickCount;
					goto IL_0077;
				}
				goto end_IL_000e;
				IL_0077:
				if (diceGameBattleLoadingView.IsNativeStartSequencePlaying() && Environment.TickCount - _003CwaitStartTick_003E5__2 < 2000)
				{
					UniTask val2 = UniTaskEx.NextFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00e5;
				}
				diceGameBattleLoadingView.ReleaseNativeStartSequenceCache();
				goto end_IL_000e;
				IL_00e5:
				val.GetResult();
				goto IL_0077;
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

	private DiceGameLoadingInfoPanel? Self;

	private DiceGameLoadingInfoPanel? Opponent;

	public DiceGameBattleLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		viewInfo.SetContainerLayerType(ELayerType.Loading);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		GameAudioController.Instance.UpdateLoadingType(ELoadingPerform.Loading);
		RefreshMatchType(GetContext());
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__7))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		GameAudioController.Instance.UpdateLoadingType(null);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		GameAudioController.Instance.UpdateLoadingType(null);
	}

	private bool TryBeginNativeStartSequence()
	{
		if (!IsDestroyOrDestroying)
		{
			AActor? rootActor = GetRootActor();
			AUIBaseActor val = (AUIBaseActor)(object)((rootActor is AUIBaseActor) ? rootActor : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.PlayLevelSequenceByKey("Start");
				ALevelSequenceActor sequencePlayerByKey = val.GetSequencePlayerByKey("Start");
				ULevelSequencePlayer val2 = ((sequencePlayerByKey != null && ((UnrealObject)sequencePlayerByKey).IsValid()) ? sequencePlayerByKey.SequencePlayer : null);
				if (val2 == null || !((UnrealObject)val2).IsValid() || ((UMovieSceneSequencePlayer)val2).IsStopped())
				{
					return false;
				}
				((UMovieSceneSequencePlayer)val2).JumpToSeconds(0f);
				return true;
			}
		}
		return false;
	}

	private bool IsNativeStartSequencePlaying()
	{
		if (!IsDestroyOrDestroying)
		{
			AActor? rootActor = GetRootActor();
			AUIBaseActor val = (AUIBaseActor)(object)((rootActor is AUIBaseActor) ? rootActor : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				ALevelSequenceActor sequencePlayerByKey = val.GetSequencePlayerByKey("Start");
				ULevelSequencePlayer val2 = ((sequencePlayerByKey != null && ((UnrealObject)sequencePlayerByKey).IsValid()) ? sequencePlayerByKey.SequencePlayer : null);
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					return !((UMovieSceneSequencePlayer)val2).IsStopped();
				}
				return false;
			}
		}
		return false;
	}

	private void ReleaseNativeStartSequenceCache()
	{
		if (!IsDestroyOrDestroying)
		{
			AActor? rootActor = GetRootActor();
			AUIBaseActor val = (AUIBaseActor)(object)((rootActor is AUIBaseActor) ? rootActor : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.CleanIdleAnimSeqActorCache();
			}
		}
	}

	private DiceGameEntryContext? GetContext()
	{
		return (OpenParam as DiceGameEntryContext) ?? DiceGameEntryState.Current;
	}

	private void RefreshMatchType(DiceGameEntryContext? context)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(3);
		if (text != null)
		{
			UUIItem? item = GetItem(4);
			bool flag = context != null && DiceGameEntryController.IsRankChallenge(context.IsBoss, context.ChallengeType, context.IsFirstClear);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "FateDice_Ingame_Challenge");
			}
		}
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		int num = (int)MathF.Round(value);
		GetArtText(2).SetText(num.ToString());
	}
}
