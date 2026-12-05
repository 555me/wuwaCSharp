namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISaveNewT
{
	public ESaveConfig Type { get; set; }

	public ISaveNewT()
	{
		Type = ESaveConfig.SaveNew;
	}
}
