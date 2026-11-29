using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISpecialCustomLoadingOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISpecialCustomLoadingOption Instance;

	public virtual ESpecialCustomLoadingType Type => (ESpecialCustomLoadingType)Instance.Type;

	public static ISpecialCustomLoadingOption Create(Aki.UniverseEditor.Interface.Fbs.Action.ISpecialCustomLoadingOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecialCustomLoadingOption
		{
			Instance = instance.Value
		};
	}
}
