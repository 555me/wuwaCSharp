namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEaseDataT
{
	public EEaseType Type { get; set; }

	public float Duration { get; set; }

	public IEaseDataT()
	{
		Type = EEaseType.Linear;
		Duration = 0f;
	}
}
