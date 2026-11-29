using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateChangeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateChangeConfig Instance;

	public virtual string? RefreshState => Instance.RefreshState;

	public virtual string? SubDestroyState => Instance.SubDestroyState;

	public static IStateChangeConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateChangeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateChangeConfig
		{
			Instance = instance.Value
		};
	}
}
