using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomAlertValueChangeSpeed : IAlertValueSpeedChangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomAlertValueChangeSpeed Instance;

	public override EValueChangeType Type => (EValueChangeType)Instance.Type;

	public virtual float CustomValue => Instance.CustomValue;

	public static ICustomAlertValueChangeSpeed Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomAlertValueChangeSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomAlertValueChangeSpeed
		{
			Instance = instance.Value
		};
	}
}
