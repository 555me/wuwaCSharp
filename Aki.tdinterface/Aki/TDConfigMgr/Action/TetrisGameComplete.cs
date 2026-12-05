using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TetrisGameComplete : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TetrisGameComplete? FbInstance;

	public static TetrisGameComplete Create(Aki.TDConfigMgr.Action.Fb.TetrisGameComplete? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TetrisGameComplete
		{
			FbInstance = instance
		};
	}
}
