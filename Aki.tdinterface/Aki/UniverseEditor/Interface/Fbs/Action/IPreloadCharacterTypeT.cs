namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadCharacterTypeT
{
	public EPreloadObjectType Type { get; set; }

	public IPreloadCharacterTypeT()
	{
		Type = EPreloadObjectType.PreloadTrialCharacterForSkill;
	}
}
