public interface IConflictInfo
{
	int RoleId { get; set; }

	bool WeaponConflict { get; set; }

	bool PhantomConflict { get; set; }
}
