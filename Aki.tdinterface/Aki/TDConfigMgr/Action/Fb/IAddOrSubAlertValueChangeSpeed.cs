using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAddOrSubAlertValueChangeSpeed : IAlertValueSpeedChangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAddOrSubAlertValueChangeSpeed Instance;

	public override EValueChangeType Type => (EValueChangeType)Instance.Type;

	public virtual float DeltaValue => Instance.DeltaValue;

	public static IAddOrSubAlertValueChangeSpeed Create(Aki.UniverseEditor.Interface.Fbs.Action.IAddOrSubAlertValueChangeSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddOrSubAlertValueChangeSpeed
		{
			Instance = instance.Value
		};
	}
}
