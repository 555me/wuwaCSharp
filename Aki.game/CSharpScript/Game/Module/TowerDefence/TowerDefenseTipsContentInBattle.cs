using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseTipsContentInBattle : ITowerDefenseTipsContentInBattle
{
	public string TitleTextId { get; set; }

	public string PhantomTextId { get; set; }

	public int Level { get; set; }

	public string DescTextId { get; set; }

	public List<string>? DescArgs { get; set; }
}
