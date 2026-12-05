using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseVarT
{
	public EProgressBarLeftType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public IUseVarT()
	{
		Type = EProgressBarLeftType.UseCount;
		Var = null;
	}
}
