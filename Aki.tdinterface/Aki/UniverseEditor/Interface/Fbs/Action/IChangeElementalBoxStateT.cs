namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeElementalBoxStateT
{
	public TChangeElementalBoxStateTargetUnion Target { get; set; }

	public string State { get; set; }

	public IChangeElementalBoxStateT()
	{
		Target = null;
		State = null;
	}
}
