using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipMissionCompleteNew : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipMissionCompleteNew Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual EQuestCommonTipType QuestType => (EQuestCommonTipType)Instance.QuestType;

	public virtual string TipTextKey => Instance.TipTextKey;

	public static ICommonTipMissionCompleteNew Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipMissionCompleteNew? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipMissionCompleteNew
		{
			Instance = instance.Value
		};
	}
}
