using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMaxAlertValue : ISetAlertValueType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMaxAlertValue Instance;

	public override EValueChangeType Type => (EValueChangeType)Instance.Type;

	public static IMaxAlertValue Create(Aki.UniverseEditor.Interface.Fbs.Action.IMaxAlertValue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMaxAlertValue
		{
			Instance = instance.Value
		};
	}
}
