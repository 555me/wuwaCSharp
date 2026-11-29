using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRogueRandomEvent : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRogueRandomEvent Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public static IRogueRandomEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRogueRandomEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRogueRandomEvent
		{
			Instance = instance.Value
		};
	}
}
