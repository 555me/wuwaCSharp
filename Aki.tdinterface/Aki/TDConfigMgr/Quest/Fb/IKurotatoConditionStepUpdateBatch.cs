using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKurotatoConditionStepUpdateBatch : IKurotatoConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepUpdateBatch Instance;

	public override EKurotatoConditionStep Type => (EKurotatoConditionStep)Instance.Type;

	public static IKurotatoConditionStepUpdateBatch Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoConditionStepUpdateBatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKurotatoConditionStepUpdateBatch
		{
			Instance = instance.Value
		};
	}
}
