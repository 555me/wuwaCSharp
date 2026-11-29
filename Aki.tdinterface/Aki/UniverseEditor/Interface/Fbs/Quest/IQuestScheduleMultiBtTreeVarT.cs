using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleMultiBtTreeVarT
{
	public EQuestScheduleType Type { get; set; }

	public List<TVarRefUnion> Vars { get; set; }

	public IWordArtConfigT ShowAsWordArt { get; set; }

	public IQuestScheduleMultiBtTreeVarT()
	{
		Type = EQuestScheduleType.None;
		Vars = null;
		ShowAsWordArt = null;
	}
}
