using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableAlertAreaQuestCondition : IDisableAlertAreaCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableAlertAreaQuestCondition Instance;

	public override EDisableAlertAreaCondition Type => (EDisableAlertAreaCondition)Instance.Type;

	public virtual int RelatedQuestId => Instance.RelatedQuestId;

	public static IDisableAlertAreaQuestCondition Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableAlertAreaQuestCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableAlertAreaQuestCondition
		{
			Instance = instance.Value
		};
	}
}
