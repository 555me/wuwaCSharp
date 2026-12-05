using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAkEventMapType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAkEventMapType Instance;

	public virtual EAkEventMap Type => (EAkEventMap)Instance.Type;

	public static IAkEventMapType Create(Aki.UniverseEditor.Interface.Fbs.Action.IAkEventMapType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAkEventMapType
		{
			Instance = instance.Value
		};
	}
}
