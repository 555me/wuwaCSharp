namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPosAndRotT
{
	public float X { get; set; }

	public float Y { get; set; }

	public float Z { get; set; }

	public float A { get; set; }

	public float Roll { get; set; }

	public float Pitch { get; set; }

	public byte NullMask { get; set; }

	public IPosAndRotT()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
		A = 0f;
		Roll = 0f;
		Pitch = 0f;
		NullMask = 0;
	}
}
