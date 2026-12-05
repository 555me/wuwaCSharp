using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractEntityPartModelOptionPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartModelOptionPoint Instance;

	public virtual string UiStyle => Instance.UiStyle;

	public virtual string BindName => Instance.BindName;

	public static IInteractEntityPartModelOptionPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartModelOptionPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractEntityPartModelOptionPoint
		{
			Instance = instance.Value
		};
	}
}
