using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPreShowInfoT
{
	public IAccessQuestConditionT PreShowCondition { get; set; }

	public string TidPreShowDesc { get; set; }

	public IPreShowInfoT()
	{
		PreShowCondition = null;
		TidPreShowDesc = null;
	}
}
