using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sharphereal.UniTaskExtensions.Threading.Tasks;

public readonly struct YieldAwaitable(PlayerLoopTiming timing)
{
	public readonly struct Awaiter(PlayerLoopTiming timing) : ICriticalNotifyCompletion, INotifyCompletion
	{
		private readonly PlayerLoopTiming timing = timing;

		public bool IsCompleted => false;

		public void GetResult()
		{
		}

		public void OnCompleted(Action continuation)
		{
			TickHelper.AddContinuation(timing, continuation);
		}

		public void UnsafeOnCompleted(Action continuation)
		{
			TickHelper.AddContinuation(timing, continuation);
		}
	}

	private readonly PlayerLoopTiming timing = timing;

	public Awaiter GetAwaiter()
	{
		return new Awaiter(timing);
	}

	public UniTask ToUniTask()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return UniTaskEx.Yield(timing, CancellationToken.None);
	}
}
