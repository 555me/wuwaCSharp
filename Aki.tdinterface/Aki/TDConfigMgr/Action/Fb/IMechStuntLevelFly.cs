using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntLevelFly : IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntLevelFly Instance;

	public override EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntLevelFly Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntLevelFly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntLevelFly
		{
			Instance = instance.Value
		};
	}
}
