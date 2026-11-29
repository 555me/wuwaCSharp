using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractEntityPartPrefabOptionPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartPrefabOptionPoint Instance;

	public virtual string UiStyle => Instance.UiStyle;

	public virtual string BindName => Instance.BindName;

	public static IInteractEntityPartPrefabOptionPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartPrefabOptionPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractEntityPartPrefabOptionPoint
		{
			Instance = instance.Value
		};
	}
}
