using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IViewDistanceMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IViewDistanceMode Instance;

	public virtual EViewDistanceType Type => (EViewDistanceType)Instance.Type;

	public static IViewDistanceMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IViewDistanceMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IViewDistanceMode
		{
			Instance = instance.Value
		};
	}
}
