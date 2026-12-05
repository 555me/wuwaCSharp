using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITraceTracingMaxStepRewardRuleItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITraceTracingMaxStepRewardRuleItem Instance;

	public virtual int RestartCount => Instance.RestartCount;

	public virtual int AddStep => Instance.AddStep;

	public static ITraceTracingMaxStepRewardRuleItem Create(Aki.UniverseEditor.Interface.Fbs.Action.ITraceTracingMaxStepRewardRuleItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITraceTracingMaxStepRewardRuleItem
		{
			Instance = instance.Value
		};
	}
}
