namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IZaxisViewRangeT
{
	public int Up { get; set; }

	public int Down { get; set; }

	public byte NullMask { get; set; }

	public IZaxisViewRangeT()
	{
		Up = 0;
		Down = 0;
		NullMask = 0;
	}
}
