using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffQuestState : ISheriffQuestState
{
	public List<int> UnFinishList { get; set; } = new List<int>();

	public List<int> TotalList { get; set; } = new List<int>();
}
