namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhaledChangeSelfStateT
{
	public EInhaledPerResultType Type { get; set; }

	public string ChangeSelfState { get; set; }

	public IInhaledChangeSelfStateT()
	{
		Type = EInhaledPerResultType.DestroySelf;
		ChangeSelfState = null;
	}
}
