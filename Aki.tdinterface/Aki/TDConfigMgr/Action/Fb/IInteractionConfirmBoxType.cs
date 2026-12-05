using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractionConfirmBoxType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractionConfirmBoxType Instance;

	public virtual EInteractionConfirmBoxType Type => (EInteractionConfirmBoxType)Instance.Type;

	public static IInteractionConfirmBoxType Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractionConfirmBoxType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractionConfirmBoxType
		{
			Instance = instance.Value
		};
	}
}
