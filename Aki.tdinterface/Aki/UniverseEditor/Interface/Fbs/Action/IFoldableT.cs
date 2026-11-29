namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFoldableT
{
	public bool _Folded { get; set; }

	public byte NullMask { get; set; }

	public IFoldableT()
	{
		_Folded = false;
		NullMask = 0;
	}
}
