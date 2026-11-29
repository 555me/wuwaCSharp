using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IProgressCalculateT
{
	public TProgressBarLeftTypeUnion VarLeft { get; set; }

	public TVarRefUnion VarRight { get; set; }

	public IProgressCalculateT()
	{
		VarLeft = null;
		VarRight = null;
	}
}
