using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public interface ISheriffQuestState
{
	List<int> UnFinishList { get; set; }

	List<int> TotalList { get; set; }
}
