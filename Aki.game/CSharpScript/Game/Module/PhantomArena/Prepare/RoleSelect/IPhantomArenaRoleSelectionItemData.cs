namespace CSharpScript.Game.Module.PhantomArena.Prepare.RoleSelect;

public interface IPhantomArenaRoleSelectionItemData
{
	int CardRoleId { get; set; }

	bool CanReceived { get; set; }

	bool IsLocked { get; set; }

	bool CanSelect { get; set; }
}
