using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractSectorRange
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractSectorRange Instance;

	public virtual float Begin => Instance.Begin;

	public virtual float End => Instance.End;

	public static IInteractSectorRange Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractSectorRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractSectorRange
		{
			Instance = instance.Value
		};
	}
}
