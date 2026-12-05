namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IIntVector2T
{
	public int X { get; set; }

	public int Y { get; set; }

	public byte NullMask { get; set; }

	public IIntVector2T()
	{
		X = 0;
		Y = 0;
		NullMask = 0;
	}
}
