using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAttachTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAttachTarget Instance;

	public virtual EAttachType Type => (EAttachType)Instance.Type;

	public static IAttachTarget Create(Aki.UniverseEditor.Interface.Fbs.Component.IAttachTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAttachTarget
		{
			Instance = instance.Value
		};
	}
}
