using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICompleteMessageQuestCondition : IPhoneMessageProgressTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICompleteMessageQuestCondition Instance;

	public override EPhoneMessageProgressType Type => (EPhoneMessageProgressType)Instance.Type;

	public static ICompleteMessageQuestCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICompleteMessageQuestCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICompleteMessageQuestCondition
		{
			Instance = instance.Value
		};
	}
}
