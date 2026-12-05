namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhaledPerResultTypeT
{
	public EInhaledPerResultType Type { get; set; }

	public IInhaledPerResultTypeT()
	{
		Type = EInhaledPerResultType.DestroySelf;
	}
}
