using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IVisionSystemQuestBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestBase Instance;

	public virtual EVisionSystemQuestType Type => (EVisionSystemQuestType)Instance.Type;

	public static IVisionSystemQuestBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisionSystemQuestBase
		{
			Instance = instance.Value
		};
	}
}
