using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskUiContext : IMowingRiskContextDisposable
{
	public readonly MowingRiskModel AttachedModel;

	public EMowingBuffViewUsage CurrentBuffViewUsage;

	public EMowingBuffTabViewType CurrentBuffViewType;

	public int? CurrentChosenOverviewBuffId;

	public int? CurrentChosenProgressIndex;

	public readonly List<int> NewBuffToShowCache = new List<int>();

	public MowingRiskUiContext(MowingRiskModel attachedModel)
	{
		AttachedModel = attachedModel;
	}

	public void Dispose()
	{
	}

	public void SyncNewBuff(IEnumerable<int> addBuffIds)
	{
		foreach (int addBuffId in addBuffIds)
		{
			if (!NewBuffToShowCache.Contains(addBuffId))
			{
				NewBuffToShowCache.Add(addBuffId);
			}
		}
	}

	public void ResetCacheInBattle()
	{
		NewBuffToShowCache.Clear();
	}
}
