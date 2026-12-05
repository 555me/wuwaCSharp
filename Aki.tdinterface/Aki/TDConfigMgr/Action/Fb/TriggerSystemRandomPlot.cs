using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TriggerSystemRandomPlot : ActionParams
{
	private ITriggerSystemRandomPlot Instance;

	public virtual int Id => Instance.Id;

	public static TriggerSystemRandomPlot Create(ITriggerSystemRandomPlot? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TriggerSystemRandomPlot
		{
			Instance = instance.Value
		};
	}
}
