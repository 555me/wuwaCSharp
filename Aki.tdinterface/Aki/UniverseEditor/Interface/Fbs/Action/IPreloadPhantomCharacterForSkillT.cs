namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadPhantomCharacterForSkillT
{
	public EPreloadObjectType Type { get; set; }

	public int Id { get; set; }

	public IPreloadPhantomCharacterForSkillT()
	{
		Type = EPreloadObjectType.PreloadTrialCharacterForSkill;
		Id = 0;
	}
}
