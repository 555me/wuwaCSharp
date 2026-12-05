namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomDataOwner
{
	long PlayerId { get; set; }

	bool IsSelf { get; set; }

	int RoleCfgId { get; set; }

	int RoleSkinId { get; set; }

	int PhantomId { get; set; }
}
