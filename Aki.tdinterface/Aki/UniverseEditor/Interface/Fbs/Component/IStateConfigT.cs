namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateConfigT
{
	public string State { get; set; }

	public float Duration { get; set; }

	public IStateConfigT()
	{
		State = null;
		Duration = 0f;
	}
}
