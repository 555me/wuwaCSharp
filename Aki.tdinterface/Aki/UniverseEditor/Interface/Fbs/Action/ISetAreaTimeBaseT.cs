namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAreaTimeBaseT
{
	public ESetAreaTime Type { get; set; }

	public ISetAreaTimeBaseT()
	{
		Type = ESetAreaTime.Lock;
	}
}
