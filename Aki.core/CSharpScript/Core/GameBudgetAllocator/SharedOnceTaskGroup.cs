using System;

namespace CSharpScript.Core.GameBudgetAllocator;

internal sealed class SharedOnceTaskGroup(Func<int> getPrimaryPendingCount, Action consumePrimary, int primaryStepsPerSecondary, int maxConsecutiveSecondaryBorrows)
{
	internal enum Source
	{
		None,
		Primary,
		Secondary,
		SecondaryBorrow
	}

	private Func<int>? GetSecondaryPendingCount;

	private Action? ConsumeSecondary;

	private int PrimaryStepsSinceSecondary;

	private int ConsecutiveSecondaryBorrows;

	private Source SelectedSource;

	internal int PendingCount => getPrimaryPendingCount() + SecondaryPendingCount;

	internal bool HasPrimaryWork => getPrimaryPendingCount() > 0;

	private int SecondaryPendingCount => GetSecondaryPendingCount?.Invoke() ?? 0;

	private bool HasSecondaryWork => SecondaryPendingCount > 0;

	internal bool CanBorrowSecondary
	{
		get
		{
			if (ConsecutiveSecondaryBorrows < maxConsecutiveSecondaryBorrows)
			{
				return HasSecondaryWork;
			}
			return false;
		}
	}

	internal void SetSecondarySource(Func<int>? getPendingCount, Action? consume)
	{
		GetSecondaryPendingCount = getPendingCount;
		ConsumeSecondary = consume;
		PrimaryStepsSinceSecondary = 0;
		ConsecutiveSecondaryBorrows = 0;
		SelectedSource = Source.None;
	}

	internal Source SelectSource()
	{
		bool hasPrimaryWork = HasPrimaryWork;
		if (hasPrimaryWork && PrimaryStepsSinceSecondary < primaryStepsPerSecondary)
		{
			return Source.Primary;
		}
		if (HasSecondaryWork)
		{
			return Source.Secondary;
		}
		if (!hasPrimaryWork)
		{
			return Source.None;
		}
		return Source.Primary;
	}

	internal bool IsEmpty()
	{
		SelectedSource = SelectSource();
		return SelectedSource == Source.None;
	}

	internal void Consume()
	{
		Source selectedSource = SelectedSource;
		SelectedSource = Source.None;
		Consume(selectedSource);
	}

	internal void Consume(Source source)
	{
		switch (source)
		{
		default:
			return;
		case Source.Primary:
			PrimaryStepsSinceSecondary = Math.Min(PrimaryStepsSinceSecondary + 1, primaryStepsPerSecondary);
			ConsecutiveSecondaryBorrows = 0;
			consumePrimary();
			return;
		case Source.SecondaryBorrow:
			ConsecutiveSecondaryBorrows++;
			break;
		case Source.Secondary:
			break;
		}
		PrimaryStepsSinceSecondary = 0;
		ConsumeSecondary?.Invoke();
	}
}
