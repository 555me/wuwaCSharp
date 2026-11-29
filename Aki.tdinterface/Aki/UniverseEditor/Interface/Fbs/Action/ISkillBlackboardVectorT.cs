using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkillBlackboardVectorT
{
	public string Key { get; set; }

	public IVectorInfoT Value { get; set; }

	public ISkillBlackboardVectorT()
	{
		Key = null;
		Value = null;
	}
}
