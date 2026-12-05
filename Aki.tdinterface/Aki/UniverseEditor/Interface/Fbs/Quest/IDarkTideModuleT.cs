namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDarkTideModuleT
{
	public EDarkTideModuleType Type { get; set; }

	public IDarkTideModuleT()
	{
		Type = EDarkTideModuleType.BossEvent;
	}
}
