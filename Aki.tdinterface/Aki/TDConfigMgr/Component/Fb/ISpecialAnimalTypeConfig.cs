using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpecialAnimalTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpecialAnimalTypeConfig Instance;

	public virtual ESpecialAnimalType Type => (ESpecialAnimalType)Instance.Type;

	public static ISpecialAnimalTypeConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpecialAnimalTypeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecialAnimalTypeConfig
		{
			Instance = instance.Value
		};
	}
}
