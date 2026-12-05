namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IScanTraceEffectT
{
	public string Effect { get; set; }

	public int Target { get; set; }

	public IScanTraceEffectT()
	{
		Effect = null;
		Target = 0;
	}
}
