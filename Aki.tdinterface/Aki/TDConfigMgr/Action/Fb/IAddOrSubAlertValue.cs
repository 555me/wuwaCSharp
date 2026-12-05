using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAddOrSubAlertValue : ISetAlertValueType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAddOrSubAlertValue Instance;

	public override EValueChangeType Type => (EValueChangeType)Instance.Type;

	public virtual float DeltaValue => Instance.DeltaValue;

	public static IAddOrSubAlertValue Create(Aki.UniverseEditor.Interface.Fbs.Action.IAddOrSubAlertValue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddOrSubAlertValue
		{
			Instance = instance.Value
		};
	}
}
