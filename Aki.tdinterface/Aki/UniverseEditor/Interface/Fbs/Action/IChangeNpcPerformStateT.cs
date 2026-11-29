namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeNpcPerformStateT
{
	public int EntityId { get; set; }

	public string State { get; set; }

	public IChangeNpcPerformStateT()
	{
		EntityId = 0;
		State = null;
	}
}
