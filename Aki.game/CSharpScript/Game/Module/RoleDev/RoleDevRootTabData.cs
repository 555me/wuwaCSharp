namespace CSharpScript.Game.Module.RoleDev;

public class RoleDevRootTabData : IRoleDevRootTabData
{
	public ERoleDevTabType TabIndex { get; set; }

	public string TabName { get; set; }

	public bool TabIsUpgrade { get; set; }

	public bool TabIsFinish { get; set; }
}
