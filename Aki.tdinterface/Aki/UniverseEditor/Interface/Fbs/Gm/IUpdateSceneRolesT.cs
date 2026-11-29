namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IUpdateSceneRolesT
{
	public EGmCommand Type { get; set; }

	public string Group { get; set; }

	public IUpdateSceneRolesT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Group = null;
	}
}
