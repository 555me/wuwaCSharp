using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IVisionSystemQuestTargetLevel : IVisionSystemQuestBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestTargetLevel Instance;

	public override EVisionSystemQuestType Type => (EVisionSystemQuestType)Instance.Type;

	public virtual int TargetLevel => Instance.TargetLevel;

	public static IVisionSystemQuestTargetLevel Create(Aki.UniverseEditor.Interface.Fbs.Quest.IVisionSystemQuestTargetLevel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisionSystemQuestTargetLevel
		{
			Instance = instance.Value
		};
	}
}
