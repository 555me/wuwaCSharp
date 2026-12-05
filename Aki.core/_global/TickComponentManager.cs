using System.Collections.Generic;

public class TickComponentManager
{
	private float DeltaTotal;

	private int TickIntervalCount;

	private float DeltaTotalAfter;

	private int TickIntervalCountAfter;

	private bool NeedTickInternal;

	private bool NeedAfterTickInternal;

	private readonly List<TickComponentInfo> TickComponents = new List<TickComponentInfo>();

	private readonly List<TickComponentInfo> ForceTickComponents = new List<TickComponentInfo>();

	private readonly List<TickComponentInfo> AfterTickComponents = new List<TickComponentInfo>();

	private readonly List<TickComponentInfo> ForceAfterTickComponents = new List<TickComponentInfo>();

	private int ComponentCount;

	public bool NeedTick => NeedTickInternal;

	public bool NeedAfterTick => NeedAfterTickInternal;

	public int GetCurrentTickIntervalCount()
	{
		return TickIntervalCount;
	}

	private static int Compare(TickComponentInfo a, TickComponentInfo b)
	{
		if (a.Priority == b.Priority)
		{
			return a.Index - b.Index;
		}
		return b.Priority - a.Priority;
	}

	public void Clear()
	{
		DeltaTotal = 0f;
		TickIntervalCount = 0;
		DeltaTotalAfter = 0f;
		TickIntervalCountAfter = 0;
	}

	public void ClearDelta()
	{
		DeltaTotal = 0f;
	}

	public void Add(EntityComponent entityComponent, int? priority)
	{
		if (entityComponent.NeedTick || entityComponent.NeedForceTick || entityComponent.NeedAfterTick || entityComponent.NeedForceAfterTick)
		{
			TickComponentInfo item = new TickComponentInfo(entityComponent, ComponentCount, priority.GetValueOrDefault());
			if (entityComponent.NeedTick || entityComponent.NeedForceTick)
			{
				TickComponents.Add(item);
			}
			if (entityComponent.NeedForceTick)
			{
				ForceTickComponents.Add(item);
			}
			if (entityComponent.NeedAfterTick || entityComponent.NeedForceAfterTick)
			{
				AfterTickComponents.Add(item);
			}
			if (entityComponent.NeedForceAfterTick)
			{
				ForceAfterTickComponents.Add(item);
			}
			ComponentCount++;
		}
	}

	public void Sort()
	{
		NeedTickInternal = TickComponents.Count > 0 || ForceTickComponents.Count > 0;
		NeedAfterTickInternal = AfterTickComponents.Count > 0 || ForceAfterTickComponents.Count > 0;
		TickComponents.Sort(Compare);
		ForceTickComponents.Sort(Compare);
		AfterTickComponents.Sort(Compare);
		ForceAfterTickComponents.Sort(Compare);
	}

	public void ForceTick(float delta)
	{
		foreach (TickComponentInfo forceTickComponent in ForceTickComponents)
		{
			forceTickComponent.Component.ForceTick(delta);
		}
	}

	public void Tick(int intervalTime, float delta)
	{
		DeltaTotal += delta;
		TickIntervalCount++;
		if (!GameBudgetInterfaceController.IsOpen && TickIntervalCount < intervalTime)
		{
			return;
		}
		foreach (TickComponentInfo tickComponent in TickComponents)
		{
			if (tickComponent.Component.NeedTick)
			{
				tickComponent.Component.Tick(DeltaTotal);
			}
		}
		DeltaTotal = 0f;
		TickIntervalCount = 0;
	}

	public void ForceAfterTick(float delta)
	{
		foreach (TickComponentInfo forceAfterTickComponent in ForceAfterTickComponents)
		{
			forceAfterTickComponent.Component.ForceAfterTick(delta);
		}
	}

	public void AfterTick(int intervalTime, float delta)
	{
		DeltaTotalAfter += delta;
		TickIntervalCountAfter++;
		if (!GameBudgetInterfaceController.IsOpen && TickIntervalCountAfter < intervalTime)
		{
			return;
		}
		foreach (TickComponentInfo afterTickComponent in AfterTickComponents)
		{
			if (afterTickComponent.Component.NeedAfterTick)
			{
				afterTickComponent.Component.AfterTick(DeltaTotalAfter);
			}
		}
		DeltaTotalAfter = 0f;
		TickIntervalCountAfter = 0;
	}
}
