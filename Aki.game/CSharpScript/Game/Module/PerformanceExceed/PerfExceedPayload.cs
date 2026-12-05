using System.Collections.Generic;

namespace CSharpScript.Game.Module.PerformanceExceed;

public class PerfExceedPayload
{
	public string EventName = "";

	public Dictionary<string, object> Fields = new Dictionary<string, object>();
}
