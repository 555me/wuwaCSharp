using System;
using System.Diagnostics;
using UnrealEngine;

namespace CSharpScript.Core.GameBudgetAllocator;

public abstract class BucketOnceConsumerBase : IDisposable
{
	protected readonly GameBudgetInterfaceController Budget;

	private readonly Stat ConsumeStat;

	private FGameBudgetBucketOnceConsumeDelegate? Callback;

	private long ConsumeFrameId = -1L;

	private double FrameConsumeMs;

	protected int BucketId { get; private set; } = -1;

	public BucketOnceStopReason StopReason { get; protected set; }

	public int ProcessedUnits { get; protected set; }

	public double LastConsumeMs { get; private set; }

	public virtual int PendingUnits => 0;

	public virtual int HighLoadExitPendingCount => int.MaxValue;

	public bool AllowHighLoad => PendingUnits <= HighLoadExitPendingCount;

	protected virtual bool HasQuantityGuarantee => false;

	protected virtual double PrivateExtraRemainingMs => 0.0;

	protected virtual double OptionalFrameBudgetMs => 0.0;

	protected static double NowMs => (double)Stopwatch.GetTimestamp() * (1000.0 / (double)Stopwatch.Frequency);

	protected BucketOnceConsumerBase(GameBudgetInterfaceController budget, string statName)
	{
		Budget = budget;
		ConsumeStat = Stat.Create(statName);
	}

	protected void Register(int order, float firstPhaseMs, float guaranteeMs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Callback = new FGameBudgetBucketOnceConsumeDelegate();
		Callback.Bind((Action<FBucketOnceConsumeContext>)Consume);
		BucketId = UKuroGameBudgetAllocatorCSharpInterface.RegisterBucket(order, firstPhaseMs, guaranteeMs, ref Callback);
		if (BucketId == -1)
		{
			((UnrealProxyObject)Callback).Dispose();
			Callback = null;
			Log.Instance.Error((ELogModule)23, (ELogAuthor)37, "[OnceBuckets] 桶注册失败", ("Order", (object)order));
		}
		else
		{
			Budget.RegisterOnceBucketConsumer(this);
		}
	}

	private void Consume(FBucketOnceConsumeContext context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (ConsumeFrameId != context.FrameId)
		{
			ConsumeFrameId = context.FrameId;
			FrameConsumeMs = 0.0;
		}
		ProcessedUnits = 0;
		LastConsumeMs = 0.0;
		ResetConsumeDiagnostics();
		StopReason = BucketOnceStopReason.NoProgress;
		double num = context.GrantedMs;
		if ((int)context.Pass == 2)
		{
			if (!Budget.UpdateOptionalOnceAllowance())
			{
				StopReason = BucketOnceStopReason.HighLoad;
				return;
			}
			double optionalFrameBudgetMs = OptionalFrameBudgetMs;
			if (optionalFrameBudgetMs > 0.0)
			{
				num = Math.Max(optionalFrameBudgetMs - FrameConsumeMs, 0.0);
				context.GrantedMs = (float)num;
			}
			else
			{
				num = Math.Max(num, PrivateExtraRemainingMs);
			}
		}
		if (!double.IsFinite(num) || (num <= 0.0 && ((int)context.Pass != 1 || !HasQuantityGuarantee)))
		{
			StopReason = BucketOnceStopReason.TimeExhausted;
			return;
		}
		double nowMs = NowMs;
		try
		{
			ConsumeWork(context, nowMs, nowMs + Math.Max(num, 0.0));
		}
		finally
		{
			LastConsumeMs = NowMs - nowMs;
			FrameConsumeMs += LastConsumeMs;
		}
	}

	protected virtual void ResetConsumeDiagnostics()
	{
	}

	protected abstract void ConsumeWork(FBucketOnceConsumeContext context, double startMs, double deadlineMs);

	public virtual void Dispose()
	{
		if (BucketId != -1)
		{
			Budget.UnregisterOnceBucketConsumer(this);
			if (GameBudgetInterfaceController.IsEnvironmentValid())
			{
				UKuroGameBudgetAllocatorCSharpInterface.UnregisterBucket(BucketId);
			}
			BucketId = -1;
		}
		FGameBudgetBucketOnceConsumeDelegate? callback = Callback;
		if (callback != null)
		{
			((UnrealProxyObject)callback).Dispose();
		}
		Callback = null;
	}
}
