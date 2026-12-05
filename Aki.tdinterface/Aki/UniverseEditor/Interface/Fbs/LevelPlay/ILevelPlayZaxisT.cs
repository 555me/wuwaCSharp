namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayZaxisT
{
	public int Up { get; set; }

	public int Down { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayZaxisT()
	{
		Up = 0;
		Down = 0;
		NullMask = 0;
	}
}
