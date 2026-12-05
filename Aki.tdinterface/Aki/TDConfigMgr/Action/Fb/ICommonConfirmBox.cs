using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonConfirmBox : IInteractionConfirmBoxType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonConfirmBox Instance;

	public override EInteractionConfirmBoxType Type => (EInteractionConfirmBoxType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ICommonConfirmBox Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonConfirmBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonConfirmBox
		{
			Instance = instance.Value
		};
	}
}
