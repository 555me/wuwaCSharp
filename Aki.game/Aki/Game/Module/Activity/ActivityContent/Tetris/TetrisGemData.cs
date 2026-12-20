using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisGemData
{
	private readonly Dictionary<EGemType, int> CollectedGems = new Dictionary<EGemType, int>();

	private readonly Dictionary<EGemType, int> SpawnCounts = new Dictionary<EGemType, int>();

	public List<EGemType> CurrentGemBag { get; set; } = new List<EGemType>();

	public void Reset()
	{
		CollectedGems.Clear();
		SpawnCounts.Clear();
		CurrentGemBag.Clear();
	}

	public Dictionary<EGemType, int> GetCurrentGem()
	{
		return CollectedGems;
	}

	public int GetSpawnCount(EGemType type)
	{
		return SpawnCounts.GetValueOrDefault(type, 0);
	}

	public void SetSpawnCount(EGemType type, int count)
	{
		SpawnCounts[type] = count;
	}

	public void AddGem(EGemType type, int count)
	{
		int valueOrDefault = CollectedGems.GetValueOrDefault(type, 0);
		CollectedGems[type] = valueOrDefault + count;
	}

	public int GetGem(EGemType type)
	{
		return CollectedGems.GetValueOrDefault(type, 0);
	}

	public TetrisGemSnapshot CreateSnapshot()
	{
		return new TetrisGemSnapshot
		{
			CollectedGems = new Dictionary<EGemType, int>(CollectedGems),
			CurrentGemBag = NoLinq.ToList<EGemType>((IEnumerable<EGemType>)CurrentGemBag),
			SpawnCounts = new Dictionary<EGemType, int>(SpawnCounts)
		};
	}

	public void RestoreFromSnapshot(in TetrisGemSnapshot snapshot)
	{
		CollectedGems.Clear();
		foreach (KeyValuePair<EGemType, int> collectedGem in snapshot.CollectedGems)
		{
			CollectedGems.Add(collectedGem.Key, collectedGem.Value);
		}
		CurrentGemBag = NoLinq.ToList<EGemType>((IEnumerable<EGemType>)snapshot.CurrentGemBag);
		SpawnCounts.Clear();
		foreach (KeyValuePair<EGemType, int> spawnCount in snapshot.SpawnCounts)
		{
			SpawnCounts.Add(spawnCount.Key, spawnCount.Value);
		}
	}
}
