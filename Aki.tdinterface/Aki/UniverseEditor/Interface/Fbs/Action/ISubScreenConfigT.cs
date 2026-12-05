using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenConfigT
{
	public IVector2T Anchor { get; set; }

	public IVector2T Size { get; set; }

	public bool IsSeamlessScreen { get; set; }

	public byte NullMask { get; set; }

	public ISubScreenConfigT()
	{
		Anchor = null;
		Size = null;
		IsSeamlessScreen = false;
		NullMask = 0;
	}
}
