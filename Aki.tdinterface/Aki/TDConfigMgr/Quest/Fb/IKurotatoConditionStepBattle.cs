using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKurotatoConditionStepBattle : IKurotatoConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepBattle Instance;

	public override EKurotatoConditionStep Type => (EKurotatoConditionStep)Instance.Type;

	public static IKurotatoConditionStepBattle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepBattle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKurotatoConditionStepBattle
		{
			Instance = instance.Value
		};
	}
}
