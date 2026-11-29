namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenPresetInitDataT
{
	public ESubScreenInitDataType Type { get; set; }

	public string SubScreenKey { get; set; }

	public ESubScreenInitPreset AnchorType { get; set; }

	public ISubScreenPresetInitDataT()
	{
		Type = ESubScreenInitDataType.Preset;
		SubScreenKey = null;
		AnchorType = ESubScreenInitPreset.Left;
	}
}
