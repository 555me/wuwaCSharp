using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IWorldMapNavigateCountry
{
	Dictionary<int, IWorldMapNavigateState>? StateMap { get; set; }

	List<IWorldMapNavigate> AreaNavigateList { get; set; }
}
