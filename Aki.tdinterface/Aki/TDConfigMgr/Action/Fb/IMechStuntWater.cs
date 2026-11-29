using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntWater : IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntWater Instance;

	public override EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntWater Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntWater? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntWater
		{
			Instance = instance.Value
		};
	}
}
