using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IReadMailConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int MailId { get; set; }

	public IReadMailConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		MailId = 0;
	}
}
