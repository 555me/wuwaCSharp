using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntClimbFly : IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntClimbFly Instance;

	public override EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntClimbFly Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntClimbFly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntClimbFly
		{
			Instance = instance.Value
		};
	}
}
