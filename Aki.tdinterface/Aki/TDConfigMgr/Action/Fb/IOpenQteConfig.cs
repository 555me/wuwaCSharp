using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenQteConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenQteConfig Instance;

	public virtual EOpenQteType Type => (EOpenQteType)Instance.Type;

	public static IOpenQteConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenQteConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenQteConfig
		{
			Instance = instance.Value
		};
	}
}
