namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderTrajectoryConfigT
{
	public float Time { get; set; }

	public string Effect { get; set; }

	public IRenderTrajectoryConfigT()
	{
		Time = 0f;
		Effect = null;
	}
}
