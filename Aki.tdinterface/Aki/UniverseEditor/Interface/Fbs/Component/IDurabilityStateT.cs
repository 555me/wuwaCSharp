namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDurabilityStateT
{
	public int Durability { get; set; }

	public string State { get; set; }

	public IDurabilityStateT()
	{
		Durability = 0;
		State = null;
	}
}
