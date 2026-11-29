using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TetrisGameComplete : ActionParams
{
	private ITetrisGameComplete Instance;

	public static TetrisGameComplete Create(ITetrisGameComplete? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TetrisGameComplete
		{
			Instance = instance.Value
		};
	}
}
