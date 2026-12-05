namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardPosGroupT
{
	public bool Pos0 { get; set; }

	public bool Pos1 { get; set; }

	public bool Pos2 { get; set; }

	public bool Pos3 { get; set; }

	public bool Pos4 { get; set; }

	public bool Pos5 { get; set; }

	public byte NullMask { get; set; }

	public IBvbCardPosGroupT()
	{
		Pos0 = false;
		Pos1 = false;
		Pos2 = false;
		Pos3 = false;
		Pos4 = false;
		Pos5 = false;
		NullMask = 0;
	}
}
