using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IWorldMapNavigateState
{
	int StateId { get; }

	int SortIndex { get; }

	List<IWorldMapNavigate> AreaNavigateList { get; }
}
