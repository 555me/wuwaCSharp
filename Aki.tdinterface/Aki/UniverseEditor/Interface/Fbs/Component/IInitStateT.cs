namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitStateT
{
	public EInitStateType Type { get; set; }

	public IInitStateT()
	{
		Type = EInitStateType.Birth;
	}
}
