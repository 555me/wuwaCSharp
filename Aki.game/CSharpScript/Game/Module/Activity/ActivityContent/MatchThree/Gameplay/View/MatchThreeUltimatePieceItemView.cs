using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeUltimatePieceItemView : MatchThreePieceItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayFullAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeUltimatePieceItemView _003C_003E4__this;

		public Action onFullUp;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeUltimatePieceItemView matchThreeUltimatePieceItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					matchThreeUltimatePieceItemView.ReleaseFullUpCallback();
					matchThreeUltimatePieceItemView.FullUpCallback = onFullUp;
					matchThreeUltimatePieceItemView.FullUpReceived = false;
					UniTask val = matchThreeUltimatePieceItemView.PlayAnimAsync("Full");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFullAsync_003Ed__3>(ref val2, ref this);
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
				matchThreeUltimatePieceItemView.ReleaseFullUpCallback();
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

	private Action? FullUpCallback;

	private bool FullUpReceived;

	protected override void OnStart()
	{
		base.OnStart();
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayFullAsync_003Ed__3))]
	public UniTask PlayFullAsync(Action onFullUp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFullAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.onFullUp = onFullUp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFullAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!(sequenceName != "Full") && !(eventName != "Up") && !FullUpReceived)
		{
			FullUpReceived = true;
			ReleaseFullUpCallback();
		}
	}

	private void ReleaseFullUpCallback()
	{
		Action? fullUpCallback = FullUpCallback;
		FullUpCallback = null;
		fullUpCallback?.Invoke();
	}

	protected override void OnBeforeDestroy()
	{
		ReleaseFullUpCallback();
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		base.OnBeforeDestroy();
	}
}
