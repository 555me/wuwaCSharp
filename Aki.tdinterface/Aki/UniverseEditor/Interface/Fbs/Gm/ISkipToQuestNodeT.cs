using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISkipToQuestNodeT
{
	public EGmCommand Type { get; set; }

	public IChildQuestConditionT Quest { get; set; }

	public bool IsTeleport { get; set; }

	public bool IsFastMode { get; set; }

	public ISkipToQuestNodeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Quest = null;
		IsTeleport = false;
		IsFastMode = false;
	}
}
