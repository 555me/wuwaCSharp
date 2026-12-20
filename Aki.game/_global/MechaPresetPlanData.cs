using System.Collections.Generic;

public class MechaPresetPlanData
{
	private int Id;

	private string Name = string.Empty;

	private string Icon = string.Empty;

	private int ModelId;

	private readonly MechaSuitData SuitData;

	private Dictionary<int, MechaPresetPartRow>? PartRowMap;

	public bool HasPartRows => PartRowMap != null;

	public MechaPresetPlanData(int id, int modelId)
		: this(id, modelId, new MechaSuitData(modelId))
	{
	}

	public MechaPresetPlanData(int id, int modelId, MechaSuitData suitData)
	{
		Id = id;
		ModelId = modelId;
		SuitData = suitData;
	}

	public int GetId()
	{
		return Id;
	}

	public string GetName()
	{
		return Name;
	}

	public void SetName(string name)
	{
		Name = name;
	}

	public string GetIcon()
	{
		return Icon;
	}

	public void SetIcon(string icon)
	{
		Icon = icon;
	}

	public int GetModelId()
	{
		return ModelId;
	}

	public MechaSuitData GetSuitData()
	{
		return SuitData;
	}

	public void SetPartRowMap(Dictionary<int, MechaPresetPartRow> partRowMap)
	{
		PartRowMap = partRowMap;
	}

	public bool TryGetPartRow(int partTypeId, out MechaPresetPartRow row)
	{
		row = default;
		return PartRowMap?.TryGetValue(partTypeId, out row) ?? false;
	}
}
