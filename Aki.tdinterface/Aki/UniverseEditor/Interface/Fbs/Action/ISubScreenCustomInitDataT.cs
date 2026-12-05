namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenCustomInitDataT
{
	public ESubScreenInitDataType Type { get; set; }

	public string SubScreenKey { get; set; }

	public ISubScreenConfigT InitConfig { get; set; }

	public ISubScreenCustomInitDataT()
	{
		Type = ESubScreenInitDataType.Preset;
		SubScreenKey = null;
		InitConfig = null;
	}
}
