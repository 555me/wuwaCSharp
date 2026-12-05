using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISheriffMainBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffMainBoardConfig Instance;

	public static ISheriffMainBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffMainBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffMainBoardConfig
		{
			Instance = instance.Value
		};
	}
}
