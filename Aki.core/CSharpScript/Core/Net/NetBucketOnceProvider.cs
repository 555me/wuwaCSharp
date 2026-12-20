using System;
using CSharpScript.Core.GameBudgetAllocator;
using UnrealEngine;

namespace CSharpScript.Core.Net;

internal sealed class NetBucketOnceProvider : BucketOnceConsumerBase
{
	private readonly SharedOnceTaskGroup Tasks;

	private readonly bool EntityPolicyEnabled;

	private readonly NetOnceEntityAllowance Allowance = new NetOnceEntityAllowance();

	private Func<NetOnceBudgetClass>? Query;

	private bool HighSpeed;

	private float ExtraRemainingMs;

	public double NormalChargedMs { get; private set; }

	public double ExtraChargedMs { get; private set; }

	public override int PendingUnits => Tasks.PendingCount;

	public override int HighLoadExitPendingCount => 100;

	protected override double OptionalFrameBudgetMs => Budget.IsOnceLoading ? 9999 : 0;

	protected override double PrivateExtraRemainingMs => Budget.IsOnceLoading ? 0f : ExtraRemainingMs;

	public NetBucketOnceProvider(GameBudgetInterfaceController budget, SharedOnceTaskGroup tasks)
		: base(budget, "GameBudget_OnceBuckets.Net")
	{
		Tasks = tasks;
		EntityPolicyEnabled = true;
		Register(100, 1f, 3f);
	}

	public void StartEntityPolicy(Func<NetOnceBudgetClass> query)
	{
		Query = query;
	}

	public void StopEntityPolicy()
	{
		Query = null;
		HighSpeed = false;
		ExtraRemainingMs = 0f;
		Allowance.Reset();
	}

	public void UpdateHighSpeed(bool active)
	{
		if (!active || !HighSpeed)
		{
			Allowance.Reset();
		}
		HighSpeed = active;
	}

	internal void PrepareFrame(bool valid, float intervalMs, float workMs)
	{
		ExtraRemainingMs = 0f;
		if ((EntityPolicyEnabled && Query != null && HighSpeed) & valid)
		{
			ExtraRemainingMs = Allowance.Calculate(intervalMs, workMs, Budget.OnceTargetFps);
		}
	}

	protected override void ResetConsumeDiagnostics()
	{
		NormalChargedMs = 0.0;
		ExtraChargedMs = 0.0;
	}

	protected override void ConsumeWork(FBucketOnceConsumeContext context, double startMs, double deadlineMs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		double num = context.GrantedMs;
		double num2 = startMs;
		double num4;
		double num5;
		do
		{
			bool flag = (int)context.Pass == 2 && !Budget.IsOnceLoading && ExtraRemainingMs > 0f && Query != null;
			var (source, netOnceBudgetClass) = SelectNextWork(flag);
			if (source == SharedOnceTaskGroup.Source.None)
			{
				StopReason = BucketOnceStopReason.Empty;
				return;
			}
			double nowMs = BucketOnceConsumerBase.NowMs;
			num -= nowMs - num2;
			if (((source == SharedOnceTaskGroup.Source.Primary && netOnceBudgetClass == NetOnceBudgetClass.Normal && num <= 0.0) & flag) && ExtraRemainingMs > 0f && Tasks.CanBorrowSecondary)
			{
				source = SharedOnceTaskGroup.Source.SecondaryBorrow;
				netOnceBudgetClass = NetOnceBudgetClass.ClientEntityLifecycle;
			}
			bool flag2 = ((netOnceBudgetClass == NetOnceBudgetClass.EntityLifecycle || netOnceBudgetClass == NetOnceBudgetClass.ClientEntityLifecycle) ? true : false);
			bool flag3 = flag2;
			double num3 = (flag3 ? ExtraRemainingMs : 0f);
			num4 = (flag3 ? (Math.Max(num, 0.0) + num3) : num);
			if (num4 <= 0.0)
			{
				StopReason = BucketOnceStopReason.TimeExhausted;
				return;
			}
			Tasks.Consume(source);
			num5 = BucketOnceConsumerBase.NowMs - nowMs;
			double num6 = Math.Min(num5, num3);
			ExtraRemainingMs -= (float)num6;
			num -= num5 - num6;
			ExtraChargedMs += num6;
			NormalChargedMs += num5 - num6;
			int processedUnits = ProcessedUnits + 1;
			ProcessedUnits = processedUnits;
			num2 = BucketOnceConsumerBase.NowMs;
		}
		while (!(num5 >= num4));
		StopReason = BucketOnceStopReason.TimeExhausted;
	}

	private (SharedOnceTaskGroup.Source Source, NetOnceBudgetClass BudgetClass) SelectNextWork(bool allowExtra)
	{
		SharedOnceTaskGroup.Source source = Tasks.SelectSource();
		if (!allowExtra || source == SharedOnceTaskGroup.Source.None)
		{
			return (Source: source, BudgetClass: NetOnceBudgetClass.Normal);
		}
		NetOnceBudgetClass netOnceBudgetClass = ((source == SharedOnceTaskGroup.Source.Primary || Tasks.HasPrimaryWork) ? Query() : NetOnceBudgetClass.Empty);
		switch (netOnceBudgetClass)
		{
		case NetOnceBudgetClass.Failure:
			StopEntityPolicy();
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)37, "[OnceBuckets] 分类失败，停止高速加额", default(ReadOnlySpan<(string, object)>));
			return (Source: source, BudgetClass: NetOnceBudgetClass.Normal);
		case NetOnceBudgetClass.EntityLifecycle:
			return (Source: SharedOnceTaskGroup.Source.Primary, BudgetClass: netOnceBudgetClass);
		default:
			if (source == SharedOnceTaskGroup.Source.Secondary)
			{
				return (Source: source, BudgetClass: NetOnceBudgetClass.ClientEntityLifecycle);
			}
			if (netOnceBudgetClass != NetOnceBudgetClass.Empty)
			{
				return (Source: source, BudgetClass: netOnceBudgetClass);
			}
			return (Source: SharedOnceTaskGroup.Source.None, BudgetClass: netOnceBudgetClass);
		}
	}
}
