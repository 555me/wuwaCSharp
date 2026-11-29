namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchSubLevelsT
{
	public ESwitchSubLevelsType Type { get; set; }

	public ISwitchSubLevelsT()
	{
		Type = ESwitchSubLevelsType.Directly;
	}
}
