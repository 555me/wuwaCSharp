using System.Collections.Generic;

public class MechaDiyData
{
	private int ModelEquipped;

	private readonly HashSet<int> ModelOwned = new HashSet<int>();

	private readonly HashSet<int> PartOwned = new HashSet<int>();

	private readonly HashSet<int> DyeColorOwned = new HashSet<int>();

	private readonly HashSet<int> ChromaOwned = new HashSet<int>();

	private readonly HashSet<int> SceneUnlocked = new HashSet<int>();

	private readonly Dictionary<int, MechaPresetPlanData> PresetPlanMap = new Dictionary<int, MechaPresetPlanData>();

	public int GetModelEquipped()
	{
		return ModelEquipped;
	}

	public void SetModelEquipped(int modelId)
	{
		ModelEquipped = modelId;
	}

	public Dictionary<int, MechaPresetPlanData> GetPresetPlanMap()
	{
		return PresetPlanMap;
	}

	public IReadOnlyCollection<MechaPresetPlanData> GetPresetPlans()
	{
		return PresetPlanMap.Values;
	}

	public MechaPresetPlanData? GetPresetPlan(int planId)
	{
		if (!PresetPlanMap.TryGetValue(planId, out MechaPresetPlanData value))
		{
			return null;
		}
		return value;
	}

	public MechaPresetPlanData GetOrCreatePresetPlan(int planId, int modelId)
	{
		if (!PresetPlanMap.TryGetValue(planId, out MechaPresetPlanData value))
		{
			value = new MechaPresetPlanData(planId, modelId);
			PresetPlanMap[planId] = value;
		}
		return value;
	}

	public void ClearPresetPlans()
	{
		PresetPlanMap.Clear();
	}

	public bool IsModelOwned(int modelId)
	{
		return ModelOwned.Contains(modelId);
	}

	public List<int> GetModelOwned()
	{
		List<int> list = new List<int>(ModelOwned);
		list.Sort();
		return list;
	}

	public bool IsPartOwned(int partId)
	{
		return PartOwned.Contains(partId);
	}

	public bool IsDyeColorOwned(int dyeColorId)
	{
		return DyeColorOwned.Contains(dyeColorId);
	}

	public bool IsChromaOwned(int chromaId)
	{
		return ChromaOwned.Contains(chromaId);
	}

	public void RefreshOwned(IEnumerable<int>? modelOwned, IEnumerable<int>? partOwned, IEnumerable<int>? dyeColorOwned, IEnumerable<int>? chromaOwned)
	{
		ModelOwned.Clear();
		PartOwned.Clear();
		DyeColorOwned.Clear();
		ChromaOwned.Clear();
		AddOwned(modelOwned, partOwned, dyeColorOwned, chromaOwned);
	}

	public void AddOwned(IEnumerable<int>? modelAdded, IEnumerable<int>? partAdded, IEnumerable<int>? dyeColorAdded, IEnumerable<int>? chromaAdded)
	{
		if (modelAdded != null)
		{
			ModelOwned.UnionWith(modelAdded);
		}
		if (partAdded != null)
		{
			PartOwned.UnionWith(partAdded);
		}
		if (dyeColorAdded != null)
		{
			DyeColorOwned.UnionWith(dyeColorAdded);
		}
		if (chromaAdded != null)
		{
			ChromaOwned.UnionWith(chromaAdded);
		}
	}

	public bool IsSceneUnlocked(int sceneId)
	{
		return SceneUnlocked.Contains(sceneId);
	}

	public IReadOnlyCollection<int> GetSceneUnlocked()
	{
		return SceneUnlocked;
	}

	public void RefreshSceneUnlocked(IEnumerable<int>? sceneUnlocked)
	{
		SceneUnlocked.Clear();
		AddSceneUnlocked(sceneUnlocked);
	}

	public void AddSceneUnlocked(IEnumerable<int>? sceneAdded)
	{
		if (sceneAdded != null)
		{
			SceneUnlocked.UnionWith(sceneAdded);
		}
	}

	public void Clear()
	{
		ModelEquipped = 0;
		ModelOwned.Clear();
		PartOwned.Clear();
		DyeColorOwned.Clear();
		ChromaOwned.Clear();
		SceneUnlocked.Clear();
		PresetPlanMap.Clear();
	}
}
