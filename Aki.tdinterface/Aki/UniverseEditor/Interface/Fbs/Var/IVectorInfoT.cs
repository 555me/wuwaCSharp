namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVectorInfoT
{
	public float X { get; set; }

	public float Y { get; set; }

	public float Z { get; set; }

	public byte NullMask { get; set; }

	public IVectorInfoT()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
		NullMask = 0;
	}
}
