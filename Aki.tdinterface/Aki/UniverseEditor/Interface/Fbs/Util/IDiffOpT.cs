namespace Aki.UniverseEditor.Interface.Fbs.Util;

public class IDiffOpT
{
	public EDiffOp Type { get; set; }

	public int Length { get; set; }

	public IDiffOpT PreOp { get; set; }

	public IDiffOpT()
	{
		Type = EDiffOp.Same;
		Length = 0;
		PreOp = null;
	}
}
