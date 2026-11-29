namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDelayRemoveAfterSkillFinishT
{
	public EDelayRemoveType Type { get; set; }

	public IDelayRemoveAfterSkillFinishT()
	{
		Type = EDelayRemoveType.DelayRemoveAfterSkillFinish;
	}
}
