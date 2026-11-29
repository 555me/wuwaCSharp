namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDrinksRollRoleRequirementT
{
	public int RoleId { get; set; }

	public int RequirementId { get; set; }

	public byte NullMask { get; set; }

	public IDrinksRollRoleRequirementT()
	{
		RoleId = 0;
		RequirementId = 0;
		NullMask = 0;
	}
}
