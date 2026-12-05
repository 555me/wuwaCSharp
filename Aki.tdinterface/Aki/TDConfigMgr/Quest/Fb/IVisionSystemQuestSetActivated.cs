using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IVisionSystemQuestSetActivated : IVisionSystemQuestBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestSetActivated Instance;

	public override EVisionSystemQuestType Type => (EVisionSystemQuestType)Instance.Type;

	public virtual EVisionSetType SetType => (EVisionSetType)Instance.SetType;

	public static IVisionSystemQuestSetActivated Create(Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestSetActivated? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisionSystemQuestSetActivated
		{
			Instance = instance.Value
		};
	}
}
