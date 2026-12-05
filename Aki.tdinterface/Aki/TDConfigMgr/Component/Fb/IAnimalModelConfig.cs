using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAnimalModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAnimalModelConfig Instance;

	public virtual EAnimalModelType Type => (EAnimalModelType)Instance.Type;

	public static IAnimalModelConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAnimalModelConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAnimalModelConfig
		{
			Instance = instance.Value
		};
	}
}
