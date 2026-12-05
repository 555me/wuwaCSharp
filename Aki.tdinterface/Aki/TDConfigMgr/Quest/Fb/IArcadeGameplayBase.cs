using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IArcadeGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IArcadeGameplayBase Instance;

	public virtual EArcadeGameplayType Type => (EArcadeGameplayType)Instance.Type;

	public static IArcadeGameplayBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IArcadeGameplayBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IArcadeGameplayBase
		{
			Instance = instance.Value
		};
	}
}
