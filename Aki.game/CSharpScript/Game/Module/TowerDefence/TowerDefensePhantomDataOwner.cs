namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomDataOwner : ITowerDefensePhantomDataOwner
{
	public long PlayerId { get; set; }

	public bool IsSelf { get; set; }

	public int RoleCfgId { get; set; }

	public int RoleSkinId { get; set; }

	public int PhantomId { get; set; }
}
