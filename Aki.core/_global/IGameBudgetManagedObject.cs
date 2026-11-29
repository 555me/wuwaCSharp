using System;
using System.Runtime.InteropServices;

public interface IGameBudgetManagedObject
{
	bool HasScheduledAfterTick { get; }

	bool HasOnEnabledChange { get; }

	bool HasOnWasRecentlyRenderedOnScreenChange { get; }

	bool HasLocationProxyFunction => false;

	void ScheduledTick(float deltaSeconds, int deltaFrames, float distance);

	void ScheduledAfterTick(float deltaSeconds, int deltaFrames, float distance)
	{
	}

	void OnEnabledChange(bool enable, float distance)
	{
	}

	void OnWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
	}

	Nullable LocationProxyFunction()
	{
		return null;
	}

	GCHandle GetGCHandle();
}
