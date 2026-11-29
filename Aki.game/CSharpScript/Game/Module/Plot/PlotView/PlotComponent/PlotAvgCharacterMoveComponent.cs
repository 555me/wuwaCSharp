using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotAvgCharacterMoveComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCharacterMoveAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotAvgCharacterMoveComponent _003C_003E4__this;

		public IPlotAvgMoveComponentPlayContext context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvgCharacterMoveComponent plotAvgCharacterMoveComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				}
				if (!plotAvgCharacterMoveComponent.IsMoving)
				{
					CustomPromise<bool> val2 = (plotAvgCharacterMoveComponent.MovingPromise = new CustomPromise<bool>());
					plotAvgCharacterMoveComponent.MovingCharacter = context.AvgCharacter;
					plotAvgCharacterMoveComponent.MoveDuration = context.Duration;
					plotAvgCharacterMoveComponent.MoveStartPosition = context.StartPosition;
					plotAvgCharacterMoveComponent.MoveEndPosition = context.EndPosition;
					plotAvgCharacterMoveComponent.IsMoving = true;
					plotAvgCharacterMoveComponent.Tweener.PlayTween(plotAvgCharacterMoveComponent.MoveStartPosition, plotAvgCharacterMoveComponent.MoveEndPosition, plotAvgCharacterMoveComponent.MoveDuration);
					plotAvgCharacterMoveComponent.Tweener.SetCurrentEase(context.Ease);
					plotAvgCharacterMoveComponent.Tweener.BindUpdateTween(plotAvgCharacterMoveComponent.OnValueUpdate);
					plotAvgCharacterMoveComponent.Tweener.BindCompleteTween(plotAvgCharacterMoveComponent.OnMoveComplete);
					val = val2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayCharacterMoveAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0135;
				}
				result = false;
				goto end_IL_000e;
				IL_0135:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private IPlotAvgCharacterMove? MovingCharacter;

	private bool IsMoving;

	private float MoveDuration;

	private float MoveStartPosition;

	private float MoveEndPosition;

	private readonly LguiFloatTween Tweener = new LguiFloatTween();

	private CustomPromise<bool>? MovingPromise;

	[AsyncStateMachine(typeof(_003CPlayCharacterMoveAsync_003Ed__7))]
	public UniTask<bool> PlayCharacterMoveAsync(IPlotAvgMoveComponentPlayContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterMoveAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterMoveAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopCharacterMove()
	{
		ResetMove(bComplete: false);
		Tweener.KillTween();
	}

	private void OnValueUpdate(float value)
	{
		MovingCharacter?.SetPosition(value);
	}

	private void OnMoveComplete()
	{
		ResetMove(bComplete: true);
	}

	private void ResetMove(bool bComplete)
	{
		IsMoving = false;
		MovingCharacter = null;
		MoveDuration = 0f;
		MoveStartPosition = 0f;
		MoveEndPosition = 0f;
		Tweener.KillTween();
		MovingPromise?.SetResult(bComplete);
		MovingPromise = null;
	}

	public void Clear()
	{
		ResetMove(bComplete: false);
		Tweener.Destroy();
	}

	public bool GetIsMoving()
	{
		return IsMoving;
	}
}
