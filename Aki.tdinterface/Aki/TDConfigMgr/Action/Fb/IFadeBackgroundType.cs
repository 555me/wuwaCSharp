using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundType Instance;

	public virtual EFadeBackgroundType Type => (EFadeBackgroundType)Instance.Type;

	public static IFadeBackgroundType Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundType
		{
			Instance = instance.Value
		};
	}
}
