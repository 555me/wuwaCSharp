using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefenseTipsContentInBattle
{
	string TitleTextId { get; set; }

	string PhantomTextId { get; set; }

	int Level { get; set; }

	string DescTextId { get; set; }

	List<string>? DescArgs { get; set; }
}
