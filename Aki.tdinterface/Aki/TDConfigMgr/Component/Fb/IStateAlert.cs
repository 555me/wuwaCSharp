using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateAlert
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateAlert Instance;

	public virtual string State => Instance.State;

	public virtual int Alert => Instance.Alert;

	public static IStateAlert Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateAlert? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateAlert
		{
			Instance = instance.Value
		};
	}
}
