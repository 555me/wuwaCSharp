public class TrackMarkViewConfig_Common : TrackMarkViewConfig
{
	public readonly int? TaskMarkConfigId;

	public readonly bool IsCustomIcon;

	public string IconPath { get; set; } = string.Empty;

	public TrackMarkViewConfig_Common()
	{
	}

	public TrackMarkViewConfig_Common(int taskMarkConfigId, bool isCustomIcon)
	{
		TaskMarkConfigId = taskMarkConfigId;
		IsCustomIcon = isCustomIcon;
	}
}
