using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneTextGuideUiActionMappingIcon
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUiActionMappingIcon Instance;

	public virtual int Id => Instance.Id;

	public virtual string ActionName => Instance.ActionName;

	public static ISceneTextGuideUiActionMappingIcon Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUiActionMappingIcon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneTextGuideUiActionMappingIcon
		{
			Instance = instance.Value
		};
	}
}
