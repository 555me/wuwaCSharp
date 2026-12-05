namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IColorT
{
	public float R { get; set; }

	public float G { get; set; }

	public float B { get; set; }

	public float A { get; set; }

	public byte NullMask { get; set; }

	public IColorT()
	{
		R = 0f;
		G = 0f;
		B = 0f;
		A = 0f;
		NullMask = 0;
	}
}
