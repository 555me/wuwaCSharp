using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleBtTreeVarT
{
	public EQuestScheduleType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public IWordArtConfigT ShowAsWordArt { get; set; }

	public IQuestScheduleBtTreeVarT()
	{
		Type = EQuestScheduleType.None;
		Var = null;
		ShowAsWordArt = null;
	}
}
