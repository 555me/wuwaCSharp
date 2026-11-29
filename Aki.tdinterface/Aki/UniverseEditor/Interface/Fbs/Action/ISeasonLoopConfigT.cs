namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISeasonLoopConfigT
{
	public float HoldTime { get; set; }

	public float SwitchTime { get; set; }

	public ISeasonLoopConfigT()
	{
		HoldTime = 0f;
		SwitchTime = 0f;
	}
}
