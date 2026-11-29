using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILifePointMaxStepRewardRuleItem
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILifePointMaxStepRewardRuleItem Instance;

	public virtual int PaintCount => Instance.PaintCount;

	public virtual int AddStep => Instance.AddStep;

	public static ILifePointMaxStepRewardRuleItem Create(Aki.UniverseEditor.Interface.Fbs.Action.ILifePointMaxStepRewardRuleItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILifePointMaxStepRewardRuleItem
		{
			Instance = instance.Value
		};
	}
}
