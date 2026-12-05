using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFlipperConditionStepFight : IFlipperConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFlipperConditionStepFight Instance;

	public override EFlipperConditionStep Type => (EFlipperConditionStep)Instance.Type;

	public static IFlipperConditionStepFight Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFlipperConditionStepFight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlipperConditionStepFight
		{
			Instance = instance.Value
		};
	}
}
