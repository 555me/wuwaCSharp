using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISheriffClueDetailBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ISheriffClueDetailBoardConfig? FbInstance;

	public static ISheriffClueDetailBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.ISheriffClueDetailBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffClueDetailBoardConfig
		{
			FbInstance = instance
		};
	}
}
