namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAtomicProcessBaseT
{
	public EAtomicProcess Type { get; set; }

	public IAtomicProcessBaseT()
	{
		Type = EAtomicProcess.StoveCoreFall;
	}
}
