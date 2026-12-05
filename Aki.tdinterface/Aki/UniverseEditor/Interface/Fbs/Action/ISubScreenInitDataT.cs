namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenInitDataT
{
	public ESubScreenInitDataType Type { get; set; }

	public string SubScreenKey { get; set; }

	public ISubScreenInitDataT()
	{
		Type = ESubScreenInitDataType.Preset;
		SubScreenKey = null;
	}
}
