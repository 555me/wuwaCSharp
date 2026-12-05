namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IPosAT
{
	public float X { get; set; }

	public float Y { get; set; }

	public float Z { get; set; }

	public float A { get; set; }

	public byte NullMask { get; set; }

	public IPosAT()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
		A = 0f;
		NullMask = 0;
	}
}
