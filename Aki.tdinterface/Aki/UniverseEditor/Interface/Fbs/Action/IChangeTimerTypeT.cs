namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeTimerTypeT
{
	public EChangeTimerType Type { get; set; }

	public IChangeTimerTypeT()
	{
		Type = EChangeTimerType.Add;
	}
}
