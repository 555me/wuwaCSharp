namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhaledDestroySelfT
{
	public EInhaledPerResultType Type { get; set; }

	public IInhaledDestroySelfT()
	{
		Type = EInhaledPerResultType.DestroySelf;
	}
}
