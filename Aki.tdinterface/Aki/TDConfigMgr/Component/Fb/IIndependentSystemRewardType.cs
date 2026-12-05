using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IIndependentSystemRewardType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IIndependentSystemRewardType Instance;

	public virtual EIndependentSystemRewardType Type => (EIndependentSystemRewardType)Instance.Type;

	public static IIndependentSystemRewardType Create(Aki.UniverseEditor.Interface.Fbs.Component.IIndependentSystemRewardType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IIndependentSystemRewardType
		{
			Instance = instance.Value
		};
	}
}
