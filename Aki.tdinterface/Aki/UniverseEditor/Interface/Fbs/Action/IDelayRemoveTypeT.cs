namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDelayRemoveTypeT
{
	public EDelayRemoveType Type { get; set; }

	public IDelayRemoveTypeT()
	{
		Type = EDelayRemoveType.DelayRemoveAfterSkillFinish;
	}
}
