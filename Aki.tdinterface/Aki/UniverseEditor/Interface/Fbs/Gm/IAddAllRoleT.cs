namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IAddAllRoleT
{
	public EGmCommand Type { get; set; }

	public IAddAllRoleT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
