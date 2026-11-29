namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDarkTideSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public IDarkTideBossEventModuleT Module { get; set; }

	public IDarkTideSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Module = null;
	}
}
