using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDartInteractTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDartInteractTypeBase Instance;

	public virtual EDartInteractType Type => (EDartInteractType)Instance.Type;

	public static IDartInteractTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IDartInteractTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDartInteractTypeBase
		{
			Instance = instance.Value
		};
	}
}
