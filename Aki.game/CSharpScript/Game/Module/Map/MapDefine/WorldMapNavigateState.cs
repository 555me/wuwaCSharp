using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class WorldMapNavigateState : IWorldMapNavigateState
{
	public int StateId { get; set; }

	public int SortIndex { get; set; }

	public List<IWorldMapNavigate> AreaNavigateList { get; set; } = new List<IWorldMapNavigate>();
}
