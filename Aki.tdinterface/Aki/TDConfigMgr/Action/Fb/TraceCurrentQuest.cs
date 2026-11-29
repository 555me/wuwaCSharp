using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TraceCurrentQuest : ActionParams
{
	private ITraceCurrentQuest Instance;

	public static TraceCurrentQuest Create(ITraceCurrentQuest? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TraceCurrentQuest
		{
			Instance = instance.Value
		};
	}
}
