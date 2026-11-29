using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISheriffAnomalyProgressBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffAnomalyProgressBoardConfig Instance;

	public virtual int AnomalyId => Instance.AnomalyId;

	public static ISheriffAnomalyProgressBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffAnomalyProgressBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffAnomalyProgressBoardConfig
		{
			Instance = instance.Value
		};
	}
}
