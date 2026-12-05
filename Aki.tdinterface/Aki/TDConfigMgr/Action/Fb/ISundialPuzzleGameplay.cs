using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISundialPuzzleGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISundialPuzzleGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public static ISundialPuzzleGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.ISundialPuzzleGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISundialPuzzleGameplay
		{
			Instance = instance.Value
		};
	}
}
