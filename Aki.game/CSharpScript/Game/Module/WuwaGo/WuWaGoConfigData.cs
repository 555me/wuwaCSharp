using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoConfigData : IWuWaGoLevelData
{
	public required List<int> LevelEntityIds { get; set; }
}
