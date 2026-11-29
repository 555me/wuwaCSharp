using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BlackScreen;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineScreenCover
{
	private enum EState
	{
		NotCovered,
		Covering,
		Covered
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCoverAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int generation;

		public ComboTimelineScreenCover _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineScreenCover comboTimelineScreenCover = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = BlackScreenController.Instance.AddBlackScreenAsync("Start", "ComboTimeline.Rollback");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCoverAsync_003Ed__8>(ref val2, ref this);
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
				if (generation == comboTimelineScreenCover.CoverGeneration && comboTimelineScreenCover.State == EState.Covering)
				{
					comboTimelineScreenCover.State = EState.Covered;
					Log.Instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 回退黑幕已盖屏", default(ReadOnlySpan<(string, object)>));
				}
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

	private const string COVER_TAG = "ComboTimeline.Rollback";

	private EState State;

	private int CoverGeneration;

	public bool IsCoverDone => State == EState.Covered;

	public void Cover()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (State == EState.NotCovered)
		{
			State = EState.Covering;
			CoverAsync(++CoverGeneration);
		}
	}

	public void Reveal()
	{
		if (State != EState.NotCovered)
		{
			State = EState.NotCovered;
			CoverGeneration++;
			BlackScreenController.Instance.RemoveBlackScreen("Close", "ComboTimeline.Rollback");
			Log.Instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 回退黑幕揭开", default(ReadOnlySpan<(string, object)>));
		}
	}

	[AsyncStateMachine(typeof(_003CCoverAsync_003Ed__8))]
	private UniTask CoverAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCoverAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCoverAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
