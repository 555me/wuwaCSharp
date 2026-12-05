using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiEcologyGameplayAbp
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiEcologyGameplayAbp Instance;

	public virtual EGroupAiEcologyGameplayType GameplayType => (EGroupAiEcologyGameplayType)Instance.GameplayType;

	public static IGroupAiEcologyGameplayAbp Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiEcologyGameplayAbp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiEcologyGameplayAbp
		{
			Instance = instance.Value
		};
	}
}
