namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadResourceCharacterTypeT
{
	public ERemovePreloadResourceObjectType Type { get; set; }

	public IRemovePreloadResourceCharacterTypeT()
	{
		Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
	}
}
