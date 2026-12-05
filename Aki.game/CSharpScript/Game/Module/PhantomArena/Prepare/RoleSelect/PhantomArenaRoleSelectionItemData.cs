namespace CSharpScript.Game.Module.PhantomArena.Prepare.RoleSelect;

public class PhantomArenaRoleSelectionItemData : IPhantomArenaRoleSelectionItemData
{
	public int CardRoleId { get; set; }

	public bool CanReceived { get; set; }

	public bool IsLocked { get; set; }

	public bool CanSelect { get; set; }
}
