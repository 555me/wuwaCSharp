using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IArcadeGameplayTetrisBoardGame : IArcadeGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IArcadeGameplayTetrisBoardGame Instance;

	public override EArcadeGameplayType Type => (EArcadeGameplayType)Instance.Type;

	public virtual int LevelId => Instance.LevelId;

	public static IArcadeGameplayTetrisBoardGame Create(Aki.UniverseEditor.Interface.Fbs.Quest.IArcadeGameplayTetrisBoardGame? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IArcadeGameplayTetrisBoardGame
		{
			Instance = instance.Value
		};
	}
}
