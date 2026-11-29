public class MechaPresetPlanData
{
	private int Id;

	private string Name = string.Empty;

	private string Icon = string.Empty;

	private int ModelId;

	private readonly MechaSuitData SuitData;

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
}
