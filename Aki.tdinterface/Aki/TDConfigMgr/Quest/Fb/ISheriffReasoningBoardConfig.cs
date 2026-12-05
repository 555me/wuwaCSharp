using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISheriffReasoningBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffReasoningBoardConfig Instance;

	public virtual int Id => Instance.Id;

	public static ISheriffReasoningBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISheriffReasoningBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffReasoningBoardConfig
		{
			Instance = instance.Value
		};
	}
}
