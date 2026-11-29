using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoHintStepInteract : IWuWaGoHintStepBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoHintStepInteract Instance;

	public override EWuWaGoHintStepType Type => (EWuWaGoHintStepType)Instance.Type;

	public static IWuWaGoHintStepInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoHintStepInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoHintStepInteract
		{
			Instance = instance.Value
		};
	}
}
