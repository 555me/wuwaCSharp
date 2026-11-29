using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKurotatoConditionStepShopping : IKurotatoConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepShopping Instance;

	public override EKurotatoConditionStep Type => (EKurotatoConditionStep)Instance.Type;

	public static IKurotatoConditionStepShopping Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepShopping? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKurotatoConditionStepShopping
		{
			Instance = instance.Value
		};
	}
}
