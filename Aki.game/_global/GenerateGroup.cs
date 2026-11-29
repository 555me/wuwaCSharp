using System.Collections.Generic;

public class GenerateGroup
{
	public List<IGenerate> GenerateList = new List<IGenerate>();

	public int CurGenerateIndex;

	public float GroupStartDistance;

	public float GroupEndDistance;

	public int WaveGroupIndex;

	public int WaveGroupId;

	public int BossFightTime;

	public Dictionary<long, int> AliveEntityMap = new Dictionary<long, int>();

	public bool IsGenerateFinish()
	{
		return CurGenerateIndex >= GenerateList.Count;
	}

	public bool IsFinish()
	{
		if (IsGenerateFinish())
		{
			return AliveEntityMap.Count == 0;
		}
		return false;
	}

	public (EGenerateType, int, int) OnEntityRemove(long creatureId)
	{
		if (!AliveEntityMap.TryGetValue(creatureId, out var value))
		{
			return (EGenerateType.None, 0, 0);
		}
		AliveEntityMap.Remove(creatureId);
		IGenerate generate = GenerateList[value];
		if (generate == null)
		{
			return (EGenerateType.None, 0, 0);
		}
		return (generate.GenerateType, generate.RefreshId, generate.BuffGateBornGroup);
	}

	public float GetEndDistance()
	{
		float num = ((GenerateList.Count > 0) ? GenerateList[GenerateList.Count - 1] : null)?.BornDistance ?? 0f;
		return GroupStartDistance + num;
	}
}
