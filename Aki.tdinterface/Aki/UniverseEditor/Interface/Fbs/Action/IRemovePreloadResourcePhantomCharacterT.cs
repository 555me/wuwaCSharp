namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadResourcePhantomCharacterT
{
	public ERemovePreloadResourceObjectType Type { get; set; }

	public int Id { get; set; }

	public IDelayRemoveAfterSkillFinishT DelayReMove { get; set; }

	public IRemovePreloadResourcePhantomCharacterT()
	{
		Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
		Id = 0;
		DelayReMove = null;
	}
}
