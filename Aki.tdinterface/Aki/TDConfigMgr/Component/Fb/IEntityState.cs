using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityState Instance;

	public virtual string Type => Instance.Type;

	public virtual string State => Instance.State;

	public static IEntityState Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityState
		{
			Instance = instance.Value
		};
	}
}
