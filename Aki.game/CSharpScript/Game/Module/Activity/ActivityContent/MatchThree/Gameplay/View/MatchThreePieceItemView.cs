using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreePieceItemView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceItemView matchThreePieceItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = matchThreePieceItemView.PrepareAppearanceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	protected EPieceType Type;

	protected Piece? Piece;

	protected UiSequencePlayer? SequencePlayer;

	private bool SkipInitialVisualReset;

	public void BindData(EPieceType type, bool skipInitialVisualReset = false)
	{
		Type = type;
		SkipInitialVisualReset = skipInitialVisualReset;
	}

	public void SetType(EPieceType type)
	{
		Type = type;
		RefreshAppearance();
	}

	public void RefreshState(Piece? piece)
	{
		Piece = piece;
		RefreshAppearance();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		if (SkipInitialVisualReset)
		{
			SkipInitialVisualReset = false;
		}
		else
		{
			ResetVisualState();
		}
	}

	protected virtual UniTask PrepareAppearanceAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RefreshAppearance();
		return UniTask.CompletedTask;
	}

	public virtual void ResetVisualState()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.MatchThreeGameplayView))
		{
			SequencePlayer?.PlaySequencePurely("Start");
			SequencePlayer?.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
			return;
		}
		AUIBaseActor? rootActor = RootActor;
		ALevelSequenceActor val = ((rootActor != null) ? rootActor.GetSequencePlayerByKey("Start") : null);
		if (RootActor != null && val != null)
		{
			ULevelSequencePlayer sequencePlayer = val.SequencePlayer;
			if (((sequencePlayer != null) ? new bool?(((UnrealObject)sequencePlayer).IsValid()) : ((bool?)null)) == true)
			{
				AUIBaseActor? rootActor2 = RootActor;
				FFrameTime time = ((UMovieSceneSequencePlayer)val.SequencePlayer).GetDuration().Time;
				rootActor2.SequenceJumpToSecondByKey("Start", ref time);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	protected virtual void RefreshAppearance()
	{
	}

	public virtual void RefreshLives(int lives)
	{
	}

	public UniTask PlayAnimAsync(string sequence)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return SequencePlayer?.PlaySequenceAsync(sequence, new CustomPromise<bool>()) ?? UniTask.CompletedTask;
	}

	public UniTask PlayBoardRefreshAsync()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		string text = EMatchThreePieceSequence.Born.ToEnumString();
		AUIBaseActor? rootActor = RootActor;
		if (((rootActor != null) ? rootActor.GetSequencePlayContextOfKey(text) : null) == null)
		{
			Log.Instance.Error((ELogModule)349, (ELogAuthor)118, "[PlayBoardRefreshAsync] 棋子缺少 Born 动效", new ReadOnlySpan<(string, object)>(("Type", (object)Type)));
			return UniTask.CompletedTask;
		}
		return PlayAnimAsync(text);
	}
}
