using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcModelConfig Instance;

	public virtual ENpcModelType Type => (ENpcModelType)Instance.Type;

	public static INpcModelConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcModelConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcModelConfig
		{
			Instance = instance.Value
		};
	}
}
