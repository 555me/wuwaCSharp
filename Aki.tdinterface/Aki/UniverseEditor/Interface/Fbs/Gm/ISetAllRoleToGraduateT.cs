namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISetAllRoleToGraduateT
{
	public EGmCommand Type { get; set; }

	public ISetAllRoleToGraduateT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
