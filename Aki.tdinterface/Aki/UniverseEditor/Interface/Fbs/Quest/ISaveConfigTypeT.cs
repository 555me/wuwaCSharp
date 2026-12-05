namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISaveConfigTypeT
{
	public ESaveConfig Type { get; set; }

	public ISaveConfigTypeT()
	{
		Type = ESaveConfig.SaveNew;
	}
}
