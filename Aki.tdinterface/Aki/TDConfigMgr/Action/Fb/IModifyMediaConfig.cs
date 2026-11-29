using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyMediaConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyMediaConfig Instance;

	public virtual EModifyActorMediaType Type => (EModifyActorMediaType)Instance.Type;

	public static IModifyMediaConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyMediaConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyMediaConfig
		{
			Instance = instance.Value
		};
	}
}
