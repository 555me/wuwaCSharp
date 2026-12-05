using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILevelAIBehaviourBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILevelAIBehaviourBase Instance;

	public virtual ELevelAIBehaviourType Type => (ELevelAIBehaviourType)Instance.Type;

	public static ILevelAIBehaviourBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ILevelAIBehaviourBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelAIBehaviourBase
		{
			Instance = instance.Value
		};
	}
}
