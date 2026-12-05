using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntDive : IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntDive Instance;

	public override EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntDive Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntDive? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntDive
		{
			Instance = instance.Value
		};
	}
}
