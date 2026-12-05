using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IArcadeGameplayDropCatch : IArcadeGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IArcadeGameplayDropCatch Instance;

	public override EArcadeGameplayType Type => (EArcadeGameplayType)Instance.Type;

	public virtual int LevelId => Instance.LevelId;

	public static IArcadeGameplayDropCatch Create(Aki.UniverseEditor.Interface.Fbs.Quest.IArcadeGameplayDropCatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IArcadeGameplayDropCatch
		{
			Instance = instance.Value
		};
	}
}
