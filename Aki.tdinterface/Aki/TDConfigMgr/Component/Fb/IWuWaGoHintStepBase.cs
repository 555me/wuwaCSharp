using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoHintStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoHintStepBase Instance;

	public virtual EWuWaGoHintStepType Type => (EWuWaGoHintStepType)Instance.Type;

	public static IWuWaGoHintStepBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoHintStepBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoHintStepBase
		{
			Instance = instance.Value
		};
	}
}
