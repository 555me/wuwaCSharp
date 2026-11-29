using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestBuffActiveCenterRangeT
{
	public IVectorInfoT CheckPoint { get; set; }

	public int CheckEnterRange { get; set; }

	public int CheckLeaveRange { get; set; }

	public IQuestBuffActiveCenterRangeT()
	{
		CheckPoint = null;
		CheckEnterRange = 0;
		CheckLeaveRange = 0;
	}
}
