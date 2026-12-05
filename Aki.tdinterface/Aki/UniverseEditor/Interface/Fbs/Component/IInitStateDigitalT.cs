namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitStateDigitalT
{
	public EInitStateType Type { get; set; }

	public IInitStateDigitalT()
	{
		Type = EInitStateType.Birth;
	}
}
