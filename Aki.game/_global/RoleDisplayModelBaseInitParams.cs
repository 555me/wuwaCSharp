public class RoleDisplayModelBaseInitParams
{
	public int Id { get; set; }

	public string Name { get; set; }

	public int SkinId { get; set; }

	public int ElementId { get; set; }

	public int Level { get; set; }

	public bool IsInTeam { get; set; }

	public bool IsTrial { get; set; }

	public bool IsNew { get; set; }

	public ERoleTypeTag TypeTag { get; set; }
}
