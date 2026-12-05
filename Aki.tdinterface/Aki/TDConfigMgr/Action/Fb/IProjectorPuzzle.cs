using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IProjectorPuzzle : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IProjectorPuzzle Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public static IProjectorPuzzle Create(Aki.UniverseEditor.Interface.Fbs.Action.IProjectorPuzzle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProjectorPuzzle
		{
			Instance = instance.Value
		};
	}
}
