using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFlipperConditionStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFlipperConditionStepBase Instance;

	public virtual EFlipperConditionStep Type => (EFlipperConditionStep)Instance.Type;

	public static IFlipperConditionStepBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFlipperConditionStepBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlipperConditionStepBase
		{
			Instance = instance.Value
		};
	}
}
