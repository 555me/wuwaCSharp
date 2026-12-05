namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollGrabMachineClawDirection : IClear
{
	public float X { get; set; }

	public float Y { get; set; }

	public DollGrabMachineClawDirection(float x = 0f, float y = 0f)
	{
		X = x;
		Y = y;
	}

	public bool ClearObject()
	{
		return true;
	}
}
