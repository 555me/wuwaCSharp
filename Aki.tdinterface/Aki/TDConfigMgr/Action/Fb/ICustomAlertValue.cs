using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomAlertValue : ISetAlertValueType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomAlertValue Instance;

	public override EValueChangeType Type => (EValueChangeType)Instance.Type;

	public virtual float CustomValue => Instance.CustomValue;

	public static ICustomAlertValue Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomAlertValue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomAlertValue
		{
			Instance = instance.Value
		};
	}
}
