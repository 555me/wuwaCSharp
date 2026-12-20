using Aki.Common;
using UnrealEngine;

namespace CSharpScript.Core.GameBudgetAllocator;

internal sealed class JitBucketOnceProvider : BucketOnceConsumerBase
{
	private const float LoadingBudgetMs = 30f;

	public override int PendingUnits => JitProfile.RemainingEntries;

	protected override double OptionalFrameBudgetMs => Budget.IsOnceLoading ? 30f : 0f;

	public JitBucketOnceProvider(GameBudgetInterfaceController budget)
		: base(budget, "GameBudget_OnceBuckets.JIT")
	{
		Register(300, 0f, budget.IsOnceLoading ? 30f : 0.5f);
	}

	public void UpdateLoading(bool loading)
	{
		if (BucketId != -1)
		{
			UKuroGameBudgetAllocatorCSharpInterface.UpdateBucketGuarantee(BucketId, loading ? 30f : 0.5f);
		}
	}

	protected override void ConsumeWork(FBucketOnceConsumeContext context, double startMs, double deadlineMs)
	{
		double num = deadlineMs - BucketOnceConsumerBase.NowMs;
		if (num <= 0.0)
		{
			StopReason = BucketOnceStopReason.TimeExhausted;
		}
		else if (!JitProfile.IsWaitingExternalPump)
		{
			StopReason = BucketOnceStopReason.Cancelled;
			Dispose();
		}
		else if (JitProfile.PumpFor(num))
		{
			StopReason = BucketOnceStopReason.Empty;
			Dispose();
		}
		else
		{
			StopReason = BucketOnceStopReason.TimeExhausted;
		}
	}
}
