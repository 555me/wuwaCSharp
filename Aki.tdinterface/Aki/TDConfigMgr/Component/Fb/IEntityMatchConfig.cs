using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityMatchConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchConfig Instance;

	public virtual EEntityMatchType Type => (EEntityMatchType)Instance.Type;

	public static IEntityMatchConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityMatchConfig
		{
			Instance = instance.Value
		};
	}
}
