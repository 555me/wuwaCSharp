using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISheriffClueDetailBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffClueDetailBoardConfig Instance;

	public static ISheriffClueDetailBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffClueDetailBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffClueDetailBoardConfig
		{
			Instance = instance.Value
		};
	}
}
