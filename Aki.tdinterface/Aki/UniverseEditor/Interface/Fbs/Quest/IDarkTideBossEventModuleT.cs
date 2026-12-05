namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDarkTideBossEventModuleT
{
	public EDarkTideModuleType Type { get; set; }

	public TDarkTideBossEventUnion EventType { get; set; }

	public IDarkTideBossEventModuleT()
	{
		Type = EDarkTideModuleType.BossEvent;
		EventType = null;
	}
}
