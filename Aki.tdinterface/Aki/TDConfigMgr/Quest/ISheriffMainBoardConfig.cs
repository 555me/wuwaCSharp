using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISheriffMainBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ISheriffMainBoardConfig? FbInstance;

	public static ISheriffMainBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.ISheriffMainBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffMainBoardConfig
		{
			FbInstance = instance
		};
	}
}
