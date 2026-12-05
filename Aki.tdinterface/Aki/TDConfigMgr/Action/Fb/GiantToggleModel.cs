using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class GiantToggleModel : ActionParams
{
	private IGiantToggleModel Instance;

	public virtual bool IsEnabled => Instance.IsEnabled;

	public static GiantToggleModel Create(IGiantToggleModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GiantToggleModel
		{
			Instance = instance.Value
		};
	}
}
