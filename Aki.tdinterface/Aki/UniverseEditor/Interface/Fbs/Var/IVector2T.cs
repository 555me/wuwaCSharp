namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVector2T
{
	public float X { get; set; }

	public float Y { get; set; }

	public byte NullMask { get; set; }

	public IVector2T()
	{
		X = 0f;
		Y = 0f;
		NullMask = 0;
	}
}
