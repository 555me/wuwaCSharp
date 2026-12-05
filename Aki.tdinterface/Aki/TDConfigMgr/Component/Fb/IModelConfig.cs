using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IModelConfig Instance;

	public virtual EModelType Type => (EModelType)Instance.Type;

	public static IModelConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IModelConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModelConfig
		{
			Instance = instance.Value
		};
	}
}
