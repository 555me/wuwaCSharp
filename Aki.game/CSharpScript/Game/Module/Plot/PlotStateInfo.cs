using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

public class PlotStateInfo
{
	public Dictionary<int, PlayFlow> StateMap;

	public PlotStateInfo()
	{
		StateMap = new Dictionary<int, PlayFlow>();
	}

	public void Reset()
	{
		StateMap.Clear();
	}
}
