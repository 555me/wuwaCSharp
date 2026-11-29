using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena;

public class PhantomArenaReportCardInfo(int cost)
{
	public List<int> CardIdList = new List<int>();

	public int Cost = cost;
}
