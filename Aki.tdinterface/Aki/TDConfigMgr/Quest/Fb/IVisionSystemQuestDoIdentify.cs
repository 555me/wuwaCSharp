using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IVisionSystemQuestDoIdentify : IVisionSystemQuestBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestDoIdentify Instance;

	public override EVisionSystemQuestType Type => (EVisionSystemQuestType)Instance.Type;

	public static IVisionSystemQuestDoIdentify Create(Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestDoIdentify? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisionSystemQuestDoIdentify
		{
			Instance = instance.Value
		};
	}
}
