namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographTargetRolesOnSceneT
{
	public EPhotographTargetType Type { get; set; }

	public IPhotographTargetRolesOnSceneT()
	{
		Type = EPhotographTargetType.Player;
	}
}
