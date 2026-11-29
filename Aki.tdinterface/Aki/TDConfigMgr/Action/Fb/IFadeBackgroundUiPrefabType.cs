using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundUiPrefabType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundUiPrefabType Instance;

	public virtual EFadeBackgroundUiPrefabType Type => (EFadeBackgroundUiPrefabType)Instance.Type;

	public static IFadeBackgroundUiPrefabType Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundUiPrefabType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefabType
		{
			Instance = instance.Value
		};
	}
}
