using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INewspaperFloatingTextConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INewspaperFloatingTextConfig Instance;

	public virtual string TextKey => Instance.TextKey;

	public virtual string UiPrefabId => Instance.UiPrefabId;

	public static INewspaperFloatingTextConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.INewspaperFloatingTextConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewspaperFloatingTextConfig
		{
			Instance = instance.Value
		};
	}
}
